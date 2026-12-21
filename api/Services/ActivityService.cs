using Microsoft.EntityFrameworkCore;
using Tilde.Api.Contracts;
using Tilde.Api.Data;
using Tilde.Api.Domain;

namespace Tilde.Api.Services;

/// <summary>Actividades interactivas por lección y Problema del día.</summary>
public sealed class ActivityService(
    TildeDbContext db,
    ICurrentUser currentUser,
    ContentGenerator contentGenerator,
    GamificationService gamification,
    IClock clock)
{
    public async Task<MatchingActivityDto> GetMatchingActivityAsync(string lessonId, CancellationToken ct = default)
    {
        var (lesson, lang, cards, _) = await LoadLessonAndCardsAsync(lessonId, false, ct);
        return contentGenerator.GenerateMatching(lesson, lang, cards);
    }

    public async Task<SentenceBuilderActivityDto> GetSentenceBuilderActivityAsync(string lessonId, CancellationToken ct = default)
    {
        var (lesson, lang, cards, _) = await LoadLessonAndCardsAsync(lessonId, false, ct);
        return contentGenerator.GenerateSentenceBuilder(lesson, lang, cards);
    }

    public async Task<TracingActivityDto> GetTracingActivityAsync(string lessonId, CancellationToken ct = default)
    {
        var (lesson, lang, cards, _) = await LoadLessonAndCardsAsync(lessonId, false, ct);
        return contentGenerator.GenerateTracing(lesson, lang, cards);
    }

    public async Task<QuizActivityDto> GetQuizActivityAsync(string lessonId, CancellationToken ct = default)
    {
        var (lesson, lang, cards, pool) = await LoadLessonAndCardsAsync(lessonId, true, ct);
        return contentGenerator.GenerateQuiz(lesson, lang, cards, pool);
    }

    public async Task<ClozeActivityDto> GetClozeActivityAsync(string lessonId, CancellationToken ct = default)
    {
        var (lesson, lang, cards, pool) = await LoadLessonAndCardsAsync(lessonId, true, ct);
        return contentGenerator.GenerateCloze(lesson, lang, cards, pool);
    }

    public async Task<DictationActivityDto> GetDictationActivityAsync(string lessonId, CancellationToken ct = default)
    {
        var (lesson, lang, cards, pool) = await LoadLessonAndCardsAsync(lessonId, true, ct);
        return contentGenerator.GenerateDictation(lesson, lang, cards, pool);
    }

    public async Task<TrueFalseActivityDto> GetTrueFalseActivityAsync(string lessonId, CancellationToken ct = default)
    {
        var (lesson, lang, cards, pool) = await LoadLessonAndCardsAsync(lessonId, true, ct);
        return contentGenerator.GenerateTrueFalse(lesson, lang, cards, pool);
    }

    public async Task<MemoryActivityDto> GetMemoryActivityAsync(string lessonId, CancellationToken ct = default)
    {
        var (lesson, lang, cards, _) = await LoadLessonAndCardsAsync(lessonId, false, ct);
        return contentGenerator.GenerateMemory(lesson, lang, cards);
    }

    public async Task<AnagramActivityDto> GetAnagramActivityAsync(string lessonId, CancellationToken ct = default)
    {
        var (lesson, lang, cards, _) = await LoadLessonAndCardsAsync(lessonId, false, ct);
        return contentGenerator.GenerateAnagram(lesson, lang, cards);
    }

    public async Task<ActivityAttemptResultDto> SubmitActivityAttemptAsync(SubmitActivityAttemptRequest request, CancellationToken ct = default)
    {
        if (!Enum.TryParse<ActivityType>(request.ActivityType, ignoreCase: true, out var activityType))
            throw ApiException.BadRequest($"Tipo de actividad no válido: {request.ActivityType}.");

        if (request.CorrectCount < 0 || request.ErrorCount < 0 || request.DurationSeconds < 0)
            throw ApiException.BadRequest("Los contadores de la actividad no pueden ser negativos.");

        var userId = currentUser.RequiredUserId;
        var user = await db.Users.FirstAsync(u => u.Id == userId, ct);
        var stats = await db.UserStats.FirstAsync(st => st.UserId == userId, ct);
        var lang = await QueryHelpers.FindLanguageOrThrowAsync(db, request.LanguageCode, ct);

        if (!lang.ApplicableActivities.Contains(activityType))
            throw ApiException.Conflict($"La actividad {activityType} no aplica al idioma {lang.Name}.");

        var now = clock.UtcNow;
        var total = request.CorrectCount + request.ErrorCount;
        var score = total > 0 ? (int)Math.Round(100.0 * request.CorrectCount / total) : 100;
        var xpAwarded = request.CorrectCount > 0 ? new Xp(Math.Min(25, 5 + request.CorrectCount * 2)) : Xp.Zero;

        var attempt = new ActivityAttempt(
            Id: $"act-{Guid.NewGuid():N}",
            UserId: userId,
            LanguageCode: lang.Code,
            LessonId: request.LessonId,
            ActivityType: activityType,
            CorrectCount: request.CorrectCount,
            ErrorCount: request.ErrorCount,
            DurationSeconds: request.DurationSeconds,
            ScorePercent: score,
            AwardedXp: xpAwarded,
            CompletedAt: now);
        db.ActivityAttempts.Add(attempt);

        var markedWeak = new List<string>();
        var failedIds = request.FailedCardIds?.Distinct().ToList() ?? [];
        if (failedIds.Count > 0)
        {
            var existingProgress = await db.CardProgresses
                .Where(p => p.UserId == userId && failedIds.Contains(p.CardId))
                .ToDictionaryAsync(p => p.CardId, ct);

            foreach (var cardId in failedIds)
            {
                if (!existingProgress.TryGetValue(cardId, out var cp))
                {
                    cp = new CardProgress { UserId = userId, CardId = cardId, DueAt = now };
                    db.CardProgresses.Add(cp);
                }

                cp.WeakActivityErrors += 1;
                if (cp.WeakActivityErrors >= 2)
                {
                    cp.State = SrsState.EnAprendizaje;
                    cp.DueAt = now;
                    markedWeak.Add(cardId);
                }
            }
        }

        if (!string.IsNullOrWhiteSpace(request.LessonId))
        {
            var lp = await db.LessonProgresses.FirstOrDefaultAsync(p => p.UserId == userId && p.LessonId == request.LessonId, ct);
            if (lp is null)
            {
                lp = new LessonProgress { UserId = userId, LessonId = request.LessonId };
                db.LessonProgresses.Add(lp);
            }
            lp.ActivitiesCompleted += 1;
            lp.BestScorePercent = Math.Max(lp.BestScorePercent, score);
        }

        stats.TotalMinutesStudied += Math.Max(1, request.DurationSeconds / 60);

        var unlockedBadges = await gamification.ApplyRewardAsync(
            user, stats, xpAwarded, Credits.Zero,
            DomainEventType.ActividadCompletada, lang.Code, attempt.Id,
            $"Actividad completada ({activityType}): {score}%",
            countsAsDailyActivity: true,
            ct: ct);

        await db.SaveChangesAsync(ct);

        return new ActivityAttemptResultDto(
            attempt.Id,
            score,
            xpAwarded.Value,
            stats.TodayXp.Value,
            stats.StreakDays,
            markedWeak,
            unlockedBadges);
    }

    private static readonly Dictionary<string, (string Title, string Prompt, string[] Expected, string Translation)[]> DailyChallengePools =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["en"] =
            [
                ("Ordena la frase correcta", "Ordena las palabras para decir «Necesitamos mover el plazo al viernes».", ["We", "need", "to", "move", "the", "deadline", "to", "Friday"], "Necesitamos mover el plazo al viernes"),
                ("Ordena la frase correcta", "Ordena las palabras para decir «¿Podemos tener la cuenta ahora?».", ["Can", "we", "have", "the", "bill", "now"], "¿Podemos tener la cuenta ahora?"),
                ("Ordena la frase correcta", "Ordena las palabras para decir «Muchas gracias por tu ayuda».", ["Thank", "you", "so", "much", "for", "your", "help"], "Muchas gracias por tu ayuda"),
            ],
            ["es"] =
            [
                ("Ordena la frase correcta", "Ordena las palabras para decir «La fecha límite es el viernes».", ["La", "fecha", "límite", "es", "el", "viernes"], "La fecha límite es el viernes"),
                ("Ordena la frase correcta", "Ordena las palabras para decir «¿Dónde está la estación?».", ["¿Dónde", "está", "la", "estación?"], "¿Dónde está la estación?"),
                ("Ordena la frase correcta", "Ordena las palabras para decir «Muchas gracias por tu ayuda».", ["Muchas", "gracias", "por", "tu", "ayuda"], "Muchas gracias por tu ayuda"),
            ],
            ["fr"] =
            [
                ("Ordena la frase correcta", "Ordena las palabras para decir «Muchas gracias por tu ayuda».", ["Merci", "beaucoup", "pour", "votre", "aide"], "Muchas gracias por tu ayuda"),
                ("Ordena la frase correcta", "Ordena las palabras para decir «Un café, por favor».", ["Un", "café,", "s'il", "vous", "plaît"], "Un café, por favor"),
                ("Ordena la frase correcta", "Ordena las palabras para decir «¿Dónde está la estación?».", ["Où", "est", "la", "gare", "?"], "¿Dónde está la estación?"),
            ],
            ["it"] =
            [
                ("Ordena la frase correcta", "Ordena las palabras para decir «¿Podemos tener la cuenta ahora?».", ["Possiamo", "avere", "il", "conto", "ora"], "¿Podemos tener la cuenta ahora?"),
                ("Ordena la frase correcta", "Ordena las palabras para decir «Muchas gracias por tu ayuda».", ["Grazie", "mille", "per", "il", "tuo", "aiuto"], "Muchas gracias por tu ayuda"),
                ("Ordena la frase correcta", "Ordena las palabras para decir «Buenos días».", ["Buongiorno", "a", "tutti"], "Buenos días"),
            ],
            ["ja"] =
            [
                ("Ordena la frase correcta", "Ordena las piezas para pedir agua en japonés.", ["みず", "を", "ください"], "Agua, por favor"),
                ("Ordena la frase correcta", "Ordena las piezas para decir «Buenos días».", ["おはよう", "ござい", "ます"], "Buenos días"),
                ("Ordena la frase correcta", "Ordena las piezas para decir «Muchas gracias».", ["ありがとう", "ござい", "ます"], "Muchas gracias"),
            ],
            ["zh"] =
            [
                ("Ordena la frase correcta", "Ordena las piezas para decir «Quiero beber agua».", ["我", "想", "喝", "水"], "Quiero beber agua"),
                ("Ordena la frase correcta", "Ordena las piezas para decir «Buenos días».", ["早上", "好"], "Buenos días"),
                ("Ordena la frase correcta", "Ordena las piezas para decir «Muchas gracias».", ["非常", "感谢"], "Muchas gracias"),
            ],
            ["ru"] =
            [
                ("Ordena la frase correcta", "Ordena las palabras para decir «Muchas gracias por la ayuda».", ["Большое", "спасибо", "за", "помощь"], "Muchas gracias por la ayuda"),
                ("Ordena la frase correcta", "Ordena las palabras para decir «¿Cómo estás?».", ["Как", "дела?"], "¿Cómo estás?"),
                ("Ordena la frase correcta", "Ordena las palabras para decir «Buenos días».", ["Доброе", "утро"], "Buenos días"),
            ],
            ["ar"] =
            [
                ("Ordena la frase correcta", "Ordena las palabras para decir «Un vaso de agua, por favor».", ["كوب", "ماء", "من", "فضلك"], "Un vaso de agua, por favor"),
                ("Ordena la frase correcta", "Ordena las palabras para decir «Muchas gracias».", ["شكراً", "جزيلاً"], "Muchas gracias"),
                ("Ordena la frase correcta", "Ordena las palabras para decir «Buenos días».", ["صباح", "الخير"], "Buenos días"),
            ],
        };

    private async Task<(Language Lang, DailyChallengeRecord Challenge)> GetOrCreateDailyChallengeAsync(
        string languageCode,
        bool trackChanges,
        CancellationToken ct)
    {
        var lang = await QueryHelpers.FindLanguageOrThrowAsync(db, languageCode, ct);
        var today = SystemClock.LocalDate(clock.UtcNow, "Europe/Madrid");

        var query = db.DailyChallenges.Where(c => c.LanguageCode == lang.Code && c.Date == today);
        if (!trackChanges)
            query = query.AsNoTracking();

        var existing = await query.FirstOrDefaultAsync(ct);
        if (existing is not null)
            return (lang, existing);

        var pool = DailyChallengePools.TryGetValue(lang.Code, out var entries) && entries.Length > 0
            ? entries
            : DailyChallengePools["en"];
        var pick = pool[Math.Abs(today.DayNumber) % pool.Length];

        var rng = new Random(HashCode.Combine(lang.Code, today.DayNumber));
        var shuffled = pick.Expected.OrderBy(_ => rng.Next()).ToList();
        if (shuffled.SequenceEqual(pick.Expected) && shuffled.Count > 1)
            (shuffled[0], shuffled[^1]) = (shuffled[^1], shuffled[0]);

        var record = new DailyChallengeRecord
        {
            Id = $"dc-{lang.Code}-{today:yyyyMMdd}",
            LanguageCode = lang.Code,
            Date = today,
            Title = pick.Title,
            Minutes = 3,
            RewardXp = new Xp(15),
            Prompt = pick.Prompt,
            Tokens = shuffled,
            ExpectedOrder = [.. pick.Expected],
            Translation = pick.Translation,
        };

        db.DailyChallenges.Add(record);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            db.Entry(record).State = EntityState.Detached;
            var raced = await db.DailyChallenges
                .Where(c => c.LanguageCode == lang.Code && c.Date == today)
                .FirstOrDefaultAsync(ct);
            if (raced is not null)
                return (lang, raced);
            throw;
        }

        return (lang, record);
    }

    public async Task<DailyChallengeDto> GetDailyChallengeAsync(string languageCode, CancellationToken ct = default)
    {
        var userId = currentUser.RequiredUserId;
        var (lang, challenge) = await GetOrCreateDailyChallengeAsync(languageCode, trackChanges: false, ct);

        return new DailyChallengeDto(
            challenge.Id,
            lang.Code,
            challenge.Title,
            challenge.Minutes,
            challenge.RewardXp.Value,
            challenge.Prompt,
            lang.Direction.ToString().ToLowerInvariant(),
            challenge.Tokens,
            challenge.Translation,
            challenge.CompletedByUserIds.Contains(userId));
    }

    public async Task<DailyChallengeResultDto> SubmitDailyChallengeAsync(
        string languageCode,
        SubmitDailyChallengeRequest request,
        CancellationToken ct = default)
    {
        var userId = currentUser.RequiredUserId;
        var user = await db.Users.FirstAsync(u => u.Id == userId, ct);
        var stats = await db.UserStats.FirstAsync(st => st.UserId == userId, ct);
        var (lang, challenge) = await GetOrCreateDailyChallengeAsync(languageCode, trackChanges: true, ct);

        var alreadyDone = challenge.CompletedByUserIds.Contains(userId);
        var isCorrect = request.AnswerTokens.Count == challenge.ExpectedOrder.Count &&
                        request.AnswerTokens.Zip(challenge.ExpectedOrder)
                            .All(pair => string.Equals(pair.First.Trim(), pair.Second.Trim(), StringComparison.OrdinalIgnoreCase));

        var xpAwarded = Xp.Zero;
        var creditsAwarded = Credits.Zero;
        List<BadgeDto> unlockedBadges = [];

        if (isCorrect && !alreadyDone)
        {
            challenge.CompletedByUserIds.Add(userId);
            db.Entry(challenge).Property(c => c.CompletedByUserIds).IsModified = true;
            xpAwarded = challenge.RewardXp;
            creditsAwarded = new Credits(10);

            unlockedBadges = await gamification.ApplyRewardAsync(
                user, stats, xpAwarded, creditsAwarded,
                DomainEventType.ProblemaDelDiaCompletado, lang.Code, challenge.Id,
                $"Problema del día resuelto ({lang.Name})",
                countsAsDailyActivity: true,
                ct: ct);

            await db.SaveChangesAsync(ct);
        }

        var explanation = isCorrect
            ? $"Correcto: «{string.Join(' ', challenge.ExpectedOrder)}» ({challenge.Translation})."
            : $"Revisa el orden esperado para «{challenge.Translation}».";

        return new DailyChallengeResultDto(
            isCorrect,
            alreadyDone,
            xpAwarded.Value,
            creditsAwarded.Value,
            challenge.ExpectedOrder,
            explanation,
            stats.TodayXp.Value,
            stats.StreakDays,
            unlockedBadges);
    }

    private async Task<(Lesson Lesson, Language Language, List<Card> Cards, List<Card> Pool)> LoadLessonAndCardsAsync(
        string lessonId,
        bool includePool,
        CancellationToken ct)
    {
        var (_, _, lesson, lang) = await QueryHelpers.FindLessonGlobalOrThrowAsync(db, lessonId, ct);

        if (includePool)
        {
            var pool = await db.Cards.AsNoTracking().Where(c => c.LanguageCode == lang.Code).ToListAsync(ct);
            var idSet = lesson.CardIds.ToHashSet();
            var cards = pool.Where(c => idSet.Contains(c.Id)).ToList();
            return (lesson, lang, cards, pool);
        }

        List<Card> lessonCards = lesson.CardIds.Count == 0
            ? []
            : await db.Cards.AsNoTracking().Where(c => lesson.CardIds.Contains(c.Id)).ToListAsync(ct);

        return (lesson, lang, lessonCards, []);
    }
}