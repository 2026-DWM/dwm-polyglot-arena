using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Tilde.Api.Contracts;
using Tilde.Api.Data;

namespace Tilde.Api.Services;

/// <summary>
/// Traductor híbrido: prioriza tarjetas del curso en SQL Server para pares con español,
/// usa Google Translate público (gtx), respalda con MyMemory y cae al diccionario local si falla la red.
/// </summary>
public sealed class TranslationService(HttpClient httpClient, TildeDbContext db)
{
    private static readonly Dictionary<string, string> ExternalCodeMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["zh"] = "zh-CN", ["ja"] = "ja", ["ko"] = "ko", ["ar"] = "ar",
        ["es"] = "es", ["en"] = "en", ["fr"] = "fr", ["de"] = "de",
        ["it"] = "it", ["pt"] = "pt", ["ru"] = "ru"
    };

    private static readonly char[] EdgePunctuation =
        ['\u00A1', '!', '\u00BF', '?', '.', ',', ';', ':', '"', '\'', '\u201C', '\u201D', '(', ')', '[', ']'];

    private static readonly char[] MeaningSeparators = ['/', ';'];

    public async Task<TranslateResponseDto> TranslateAsync(
        TranslateRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Text))
            throw ApiException.BadRequest("Introduce un texto para traducir.");

        var query = request.Text.Trim();
        var source = request.SourceLang.Trim().ToLowerInvariant();
        var target = request.TargetLang.Trim().ToLowerInvariant();

        if (source == target)
        {
            return new TranslateResponseDto(query, source, target, query, null, null, null, Source: "mismo-idioma");
        }

        var normalizedQuery = Normalize(query);
        var isFromSpanish = source == "es";
        var isToSpanish = target == "es";
        List<CardLookup> cardPool = [];

        if (isFromSpanish || isToSpanish)
        {
            cardPool = await db.Cards
                .AsNoTracking()
                .Where(c =>
                    (isFromSpanish && c.LanguageCode == target) ||
                    (isToSpanish && c.LanguageCode == source))
                .Select(c => new CardLookup(
                    c.LanguageCode,
                    c.Front,
                    c.Back,
                    c.AuxiliaryReading,
                    c.ExampleSentence,
                    c.ExampleTranslation))
                .ToListAsync(ct);

            var card = cardPool.FirstOrDefault(c =>
                    (isFromSpanish && c.LanguageCode == target && Normalize(c.Back) == normalizedQuery) ||
                    (isToSpanish && c.LanguageCode == source && Normalize(c.Front) == normalizedQuery))
                ?? cardPool.FirstOrDefault(c =>
                    (isFromSpanish && c.LanguageCode == target && MatchesCardText(c.Back, normalizedQuery)) ||
                    (isToSpanish && c.LanguageCode == source && MatchesCardText(c.Front, normalizedQuery)));

            if (card is not null)
            {
                var translation = isFromSpanish ? card.Front : card.Back;
                if (Normalize(translation) != normalizedQuery)
                {
                    return new TranslateResponseDto(
                        query, source, target,
                        translation,
                        isFromSpanish ? card.AuxiliaryReading : null,
                        card.ExampleSentence,
                        card.ExampleTranslation,
                        Source: "diccionario-curso");
                }
            }
        }

        var extSource = ExternalCodeMap.TryGetValue(source, out var ms) ? ms : source;
        var extTarget = ExternalCodeMap.TryGetValue(target, out var mt) ? mt : target;

        var googleTranslation = await TryTranslateWithGoogleAsync(query, extSource, extTarget, ct);
        if (!string.IsNullOrWhiteSpace(googleTranslation))
        {
            return new TranslateResponseDto(query, source, target, googleTranslation, null, null, null, Source: "google-gtx");
        }

        var myMemoryTranslation = await TryTranslateWithMyMemoryAsync(query, normalizedQuery, extSource, extTarget, ct);
        if (!string.IsNullOrWhiteSpace(myMemoryTranslation))
        {
            return new TranslateResponseDto(query, source, target, myMemoryTranslation, null, null, null, Source: "mymemory-api");
        }

        if (cardPool.Count > 0)
        {
            var fallback = cardPool.FirstOrDefault(c =>
                (c.LanguageCode == target && c.Back.Contains(query, StringComparison.OrdinalIgnoreCase)) ||
                (c.LanguageCode == source && c.Front.Contains(query, StringComparison.OrdinalIgnoreCase)));

            if (fallback is not null)
            {
                var tr = fallback.LanguageCode == target ? fallback.Front : fallback.Back;
                return new TranslateResponseDto(
                    query, source, target, tr,
                    fallback.AuxiliaryReading,
                    fallback.ExampleSentence,
                    fallback.ExampleTranslation,
                    Source: "repositorio-estatico");
            }
        }

        return new TranslateResponseDto(query, source, target, null, null, null, null, Source: "sin-conexion-externa");
    }

    private async Task<string?> TryTranslateWithGoogleAsync(string query, string extSource, string extTarget, CancellationToken ct)
    {
        var url = $"https://translate.googleapis.com/translate_a/single?client=gtx&sl={Uri.EscapeDataString(extSource)}&tl={Uri.EscapeDataString(extTarget)}&dt=t&q={Uri.EscapeDataString(query)}";
        try
        {
            using var response = await httpClient.GetAsync(url, ct);
            if (!response.IsSuccessStatusCode) return null;

            await using var stream = await response.Content.ReadAsStreamAsync(ct);
            using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Array || root.GetArrayLength() == 0) return null;

            var segments = root[0];
            if (segments.ValueKind != JsonValueKind.Array) return null;

            var sb = new StringBuilder();
            foreach (var seg in segments.EnumerateArray())
            {
                if (seg.ValueKind == JsonValueKind.Array && seg.GetArrayLength() > 0 && seg[0].ValueKind == JsonValueKind.String)
                    sb.Append(seg[0].GetString());
            }

            var translated = sb.ToString().Trim();
            return string.IsNullOrWhiteSpace(translated) ? null : translated;
        }
        catch (Exception ex) when ((ex is HttpRequestException or JsonException) || (ex is TaskCanceledException && !ct.IsCancellationRequested))
        {
            return null;
        }
    }

    private async Task<string?> TryTranslateWithMyMemoryAsync(string query, string normalizedQuery, string extSource, string extTarget, CancellationToken ct)
    {
        var url = $"https://api.mymemory.translated.net/get?q={Uri.EscapeDataString(query)}&langpair={Uri.EscapeDataString($"{extSource}|{extTarget}")}";
        try
        {
            using var response = await httpClient.GetAsync(url, ct);
            if (!response.IsSuccessStatusCode) return null;

            await using var stream = await response.Content.ReadAsStreamAsync(ct);
            using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);
            var root = doc.RootElement;

            var quotaFinished = root.TryGetProperty("quotaFinished", out var qf) && qf.ValueKind == JsonValueKind.True;
            var statusOk = root.TryGetProperty("responseStatus", out var st) &&
                ((st.ValueKind == JsonValueKind.Number && st.TryGetInt32(out var code) && code == 200) ||
                 (st.ValueKind == JsonValueKind.String && st.GetString() == "200"));

            if (quotaFinished || !statusOk) return null;

            string? mtCandidate = null;
            string? bestCommunity = null;
            double bestScore = -1;

            if (root.TryGetProperty("matches", out var matches) && matches.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in matches.EnumerateArray())
                {
                    if (!item.TryGetProperty("segment", out var segEl) || segEl.ValueKind != JsonValueKind.String) continue;
                    if (!item.TryGetProperty("translation", out var trEl) || trEl.ValueKind != JsonValueKind.String) continue;

                    var seg = WebUtility.HtmlDecode(segEl.GetString() ?? string.Empty);
                    var tr = WebUtility.HtmlDecode(trEl.GetString() ?? string.Empty).Trim();

                    if (string.IsNullOrWhiteSpace(tr) || Normalize(seg) != normalizedQuery) continue;

                    var createdBy = item.TryGetProperty("created-by", out var cb) && cb.ValueKind == JsonValueKind.String ? cb.GetString() : null;
                    var id = item.TryGetProperty("id", out var idEl) ? idEl.ToString() : null;

                    if ((string.Equals(createdBy, "MT!", StringComparison.OrdinalIgnoreCase) || id == "0") && Normalize(tr) != normalizedQuery)
                    {
                        mtCandidate = tr;
                        break;
                    }

                    if (Normalize(tr) == normalizedQuery) continue;
                    var quality = ReadDouble(item, "quality");
                    if (quality == 0) continue;

                    var matchScore = ReadDouble(item, "match");
                    var score = (matchScore > 0 ? matchScore : 0) * 100.0 + (quality > 0 ? quality : 0);
                    if (score > bestScore)
                    {
                        bestScore = score;
                        bestCommunity = tr;
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(mtCandidate)) return mtCandidate;

            if (root.TryGetProperty("responseData", out var data) &&
                data.TryGetProperty("translatedText", out var textEl) &&
                textEl.ValueKind == JsonValueKind.String)
            {
                var direct = WebUtility.HtmlDecode(textEl.GetString()?.Trim() ?? string.Empty);
                if (!string.IsNullOrWhiteSpace(direct) && Normalize(direct) != normalizedQuery)
                    return direct;
            }

            return bestCommunity;
        }
        catch (Exception ex) when ((ex is HttpRequestException or JsonException) || (ex is TaskCanceledException && !ct.IsCancellationRequested))
        {
            return null;
        }
    }

    private static string Normalize(string value)
    {
        var collapsed = string.Join(' ', value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        return collapsed.Trim().Trim(EdgePunctuation).Trim().ToLowerInvariant();
    }

    private static bool MatchesCardText(string cardText, string normalizedQuery)
    {
        if (string.IsNullOrEmpty(normalizedQuery)) return false;
        if (Normalize(cardText) == normalizedQuery) return true;

        foreach (var part in cardText.Split(MeaningSeparators, StringSplitOptions.RemoveEmptyEntries))
        {
            if (Normalize(part) == normalizedQuery) return true;
        }
        return false;
    }

    private static double ReadDouble(JsonElement item, string propertyName)
    {
        if (!item.TryGetProperty(propertyName, out var el)) return -1;
        if (el.ValueKind == JsonValueKind.Number && el.TryGetDouble(out var d)) return d;
        if (el.ValueKind == JsonValueKind.String &&
            double.TryParse(el.GetString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var parsed))
            return parsed;
        return -1;
    }

    private sealed record CardLookup(
        string LanguageCode,
        string Front,
        string Back,
        string? AuxiliaryReading,
        string? ExampleSentence,
        string? ExampleTranslation);
}