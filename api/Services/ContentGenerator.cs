using Tilde.Api.Contracts;
using Tilde.Api.Domain;

namespace Tilde.Api.Services;

/// <summary>
/// Generación automática por reglas a partir de tarjetas del repositorio estático
/// (D-04, CON-R01..CON-R04, ACT-R01, EXA-R01).
/// Alimenta los 10 juegos/actividades y los exámenes de unidad e inicial.
/// </summary>
public sealed class ContentGenerator
{
    public MatchingActivityDto GenerateMatching(Lesson lesson, Language language, IReadOnlyList<Card> lessonCards)
    {
        var left = lessonCards
            .Select(c => new MatchingPairItemDto(c.Id, c.Front, c.AuxiliaryReading))
            .ToList();

        var right = lessonCards
            .OrderBy(c => HashCode.Combine(c.Id, lesson.Id))
            .Select(c => new MatchingPairItemDto(c.Id, c.Back, null))
            .ToList();

        return new MatchingActivityDto(
            lesson.Id,
            language.Code,
            language.Direction.ToString().ToLowerInvariant(),
            left,
            right);
    }

    public SentenceBuilderActivityDto GenerateSentenceBuilder(Lesson lesson, Language language, IReadOnlyList<Card> lessonCards)
    {
        var exercises = new List<SentencePromptDto>();

        foreach (var card in lessonCards)
        {
            var sentence = !string.IsNullOrWhiteSpace(card.ExampleSentence) ? card.ExampleSentence! : card.Front;
            var translation = !string.IsNullOrWhiteSpace(card.ExampleTranslation) ? card.ExampleTranslation! : card.Back;

            var tokens = SplitSentenceTokens(sentence, language.Code);
            if (tokens.Count < 2)
                continue;

            var shuffled = RotateTokens(tokens);
            exercises.Add(new SentencePromptDto(
                card.Id,
                translation,
                card.AuxiliaryReading,
                shuffled,
                tokens));
        }

        return new SentenceBuilderActivityDto(
            lesson.Id,
            language.Code,
            language.Direction.ToString().ToLowerInvariant(),
            exercises);
    }

    public TracingActivityDto GenerateTracing(Lesson lesson, Language language, IReadOnlyList<Card> lessonCards)
    {
        if (!language.SupportsHandwriting || !language.ApplicableActivities.Contains(ActivityType.Trazo))
        {
            return new TracingActivityDto(
                lesson.Id,
                language.Code,
                language.Direction.ToString().ToLowerInvariant(),
                Applicable: false,
                Message: $"El idioma {language.Name} no requiere lienzo de trazos (IDI-R02).",
                Items: []);
        }

        var items = lessonCards
            .Select(c => new TracingItemDto(
                c.Id,
                c.Front,
                c.AuxiliaryReading,
                c.Back,
                c.StrokeHints.Count > 0 ? c.StrokeHints : ["Sigue la forma de referencia paso a paso."]))
            .ToList();

        return new TracingActivityDto(
            lesson.Id,
            language.Code,
            language.Direction.ToString().ToLowerInvariant(),
            Applicable: true,
            Message: null,
            Items: items);
    }

    public QuizActivityDto GenerateQuiz(
        Lesson lesson,
        Language language,
        IReadOnlyList<Card> lessonCards,
        IReadOnlyList<Card> languagePool)
    {
        var items = new List<QuizItemDto>();
        for (var i = 0; i < lessonCards.Count; i++)
        {
            var card = lessonCards[i];
            var (options, correctIndex) = BuildOptions(card, languagePool, i, c => c.Back);
            items.Add(new QuizItemDto(card.Id, card.Front, card.AuxiliaryReading, options, correctIndex));
        }

        return new QuizActivityDto(
            lesson.Id,
            language.Code,
            language.Direction.ToString().ToLowerInvariant(),
            items);
    }

    public ClozeActivityDto GenerateCloze(
        Lesson lesson,
        Language language,
        IReadOnlyList<Card> lessonCards,
        IReadOnlyList<Card> languagePool)
    {
        var items = new List<ClozeItemDto>();

        for (var i = 0; i < lessonCards.Count; i++)
        {
            var card = lessonCards[i];
            var sentence = !string.IsNullOrWhiteSpace(card.ExampleSentence) ? card.ExampleSentence! : card.Front;
            var translation = !string.IsNullOrWhiteSpace(card.ExampleTranslation) ? card.ExampleTranslation! : card.Back;
            var tokens = SplitSentenceTokens(sentence, language.Code);
            if (tokens.Count < 2)
                continue;

            // Elige la palabra más representativa (la más larga) para crear el hueco.
            var targetIdx = 0;
            for (var t = 1; t < tokens.Count; t++)
            {
                if (tokens[t].Length > tokens[targetIdx].Length)
                    targetIdx = t;
            }

            var missingWord = tokens[targetIdx];
            var masked = tokens
                .Select((tok, idx) => idx == targetIdx ? "_____" : tok)
                .ToList();
            var maskedSentence = language.Code is "zh" or "ja" && !sentence.Contains(' ')
                ? string.Concat(masked)
                : string.Join(' ', masked);

            var distractorTokens = languagePool
                .SelectMany(c => SplitSentenceTokens(c.ExampleSentence ?? c.Front, language.Code))
                .Where(w => w.Length >= 1 && !string.Equals(w, missingWord, StringComparison.OrdinalIgnoreCase))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(w => HashCode.Combine(w, card.Id))
                .Take(3)
                .ToList();

            var options = new List<string> { missingWord };
            options.AddRange(distractorTokens);
            var insertAt = options.Count > 1 ? i % options.Count : 0;
            if (insertAt != 0)
            {
                (options[0], options[insertAt]) = (options[insertAt], options[0]);
            }

            items.Add(new ClozeItemDto(
                card.Id,
                maskedSentence,
                missingWord,
                translation,
                card.AuxiliaryReading,
                options));
        }

        return new ClozeActivityDto(
            lesson.Id,
            language.Code,
            language.Direction.ToString().ToLowerInvariant(),
            items);
    }

    public DictationActivityDto GenerateDictation(
        Lesson lesson,
        Language language,
        IReadOnlyList<Card> lessonCards,
        IReadOnlyList<Card> languagePool)
    {
        var items = new List<DictationItemDto>();
        for (var i = 0; i < lessonCards.Count; i++)
        {
            var card = lessonCards[i];
            var (options, _) = BuildOptions(card, languagePool, i, c => c.Front);
            items.Add(new DictationItemDto(
                card.Id,
                card.Front,
                card.Back,
                card.AuxiliaryReading,
                language.SpeechLangTag,
                options));
        }

        return new DictationActivityDto(
            lesson.Id,
            language.Code,
            language.Direction.ToString().ToLowerInvariant(),
            items);
    }

    public TrueFalseActivityDto GenerateTrueFalse(
        Lesson lesson,
        Language language,
        IReadOnlyList<Card> lessonCards,
        IReadOnlyList<Card> languagePool)
    {
        var items = new List<TrueFalseItemDto>();
        for (var i = 0; i < lessonCards.Count; i++)
        {
            var card = lessonCards[i];
            var isTrue = i % 2 == 0;
            string shownTranslation = card.Back;

            if (!isTrue)
            {
                var wrong = languagePool.FirstOrDefault(c =>
                    c.Id != card.Id && !string.Equals(c.Back, card.Back, StringComparison.OrdinalIgnoreCase));
                if (wrong is not null)
                    shownTranslation = wrong.Back;
                else
                    isTrue = true;
            }

            items.Add(new TrueFalseItemDto(
                card.Id,
                card.Front,
                card.AuxiliaryReading,
                shownTranslation,
                isTrue,
                card.Back));
        }

        return new TrueFalseActivityDto(
            lesson.Id,
            language.Code,
            language.Direction.ToString().ToLowerInvariant(),
            items);
    }

    public MemoryActivityDto GenerateMemory(Lesson lesson, Language language, IReadOnlyList<Card> lessonCards)
    {
        var pairCards = lessonCards.Take(6).ToList();
        var tiles = new List<MemoryCardDto>(pairCards.Count * 2);

        foreach (var card in pairCards)
        {
            tiles.Add(new MemoryCardDto($"f-{card.Id}", card.Id, card.Front, card.AuxiliaryReading, "front"));
            tiles.Add(new MemoryCardDto($"b-{card.Id}", card.Id, card.Back, null, "back"));
        }

        var shuffled = tiles
            .OrderBy(t => HashCode.Combine(t.TileId, lesson.Id))
            .ToList();

        return new MemoryActivityDto(
            lesson.Id,
            language.Code,
            language.Direction.ToString().ToLowerInvariant(),
            shuffled);
    }

    public AnagramActivityDto GenerateAnagram(Lesson lesson, Language language, IReadOnlyList<Card> lessonCards)
    {
        var items = new List<AnagramItemDto>();
        foreach (var card in lessonCards)
        {
            var rawWord = card.Front.Split([' ', ',', '?', '¿', '!'], StringSplitOptions.RemoveEmptyEntries)
                .OrderByDescending(w => w.Length)
                .FirstOrDefault() ?? card.Front.Trim();

            var chars = rawWord.EnumerateRunes().Select(r => r.ToString()).ToList();
            if (chars.Count < 2 || chars.Count > 12)
                continue;

            var scrambled = RotateTokens(chars);
            items.Add(new AnagramItemDto(
                card.Id,
                card.Back,
                card.AuxiliaryReading,
                rawWord,
                scrambled));
        }

        return new AnagramActivityDto(
            lesson.Id,
            language.Code,
            language.Direction.ToString().ToLowerInvariant(),
            items);
    }

    public List<ExamQuestion> GenerateExamQuestions(
        IReadOnlyList<Card> unitCards,
        IReadOnlyList<Card> languagePool,
        int maxQuestions = 6)
    {
        var pool = unitCards.Count > 0 ? unitCards : languagePool;
        var selected = pool
            .OrderBy(_ => Random.Shared.Next())
            .Take(maxQuestions)
            .ToList();
        var questions = new List<ExamQuestion>(selected.Count);

        for (var i = 0; i < selected.Count; i++)
        {
            var target = selected[i];
            var mode = (i + Random.Shared.Next(4)) % 4;

            string prompt;
            string? auxReading = target.AuxiliaryReading;
            List<string> options;
            int correctIndex;

            if (mode == 2 && !string.IsNullOrWhiteSpace(target.ExampleSentence) && target.ExampleSentence.Contains(target.Front, StringComparison.OrdinalIgnoreCase))
            {
                var blanked = target.ExampleSentence.Replace(target.Front, "_____", StringComparison.OrdinalIgnoreCase);
                prompt = $"Completa el hueco: «{blanked}»";
                auxReading = string.IsNullOrWhiteSpace(target.ExampleTranslation) ? null : $"Pista: {target.ExampleTranslation}";
                (options, correctIndex) = BuildRandomOptions(target, languagePool, c => c.Front);
            }
            else if (mode == 1)
            {
                prompt = $"¿Cómo se dice «{target.Back}»?";
                auxReading = null;
                (options, correctIndex) = BuildRandomOptions(target, languagePool, c => c.Front);
            }
            else if (mode == 3)
            {
                var isTrue = Random.Shared.Next(2) == 0;
                var shownMeaning = target.Back;
                if (!isTrue)
                {
                    var fake = languagePool
                        .Where(c => c.Id != target.Id && !string.Equals(c.Back, target.Back, StringComparison.OrdinalIgnoreCase))
                        .OrderBy(_ => Random.Shared.Next())
                        .FirstOrDefault();
                    if (fake is not null)
                        shownMeaning = fake.Back;
                    else
                        isTrue = true;
                }

                prompt = $"¿«{target.Front}» significa «{shownMeaning}»?";
                options = ["Verdadero", "Falso"];
                correctIndex = isTrue ? 0 : 1;
            }
            else
            {
                prompt = $"¿Qué significa «{target.Front}»?";
                (options, correctIndex) = BuildRandomOptions(target, languagePool, c => c.Back);
            }

            questions.Add(new ExamQuestion
            {
                Id = $"q-{i + 1}-{target.Id}",
                CardId = target.Id,
                Prompt = prompt,
                AuxiliaryReading = auxReading,
                Options = options,
                CorrectOptionIndex = correctIndex
            });
        }

        return questions;
    }

    /// <summary>
    /// Genera el examen inicial de colocación tomando muestras de todas las unidades del curso.
    /// </summary>
    public List<PlacementQuestion> GeneratePlacementQuestions(
        Course course,
        IReadOnlyList<Card> allCards,
        IReadOnlyList<Card> languagePool)
    {
        var cardMap = allCards.ToDictionary(c => c.Id);
        var questions = new List<PlacementQuestion>();
        var qNum = 1;

        foreach (var unit in course.Units.OrderBy(u => u.Number))
        {
            var unitCards = unit.Lessons
                .SelectMany(l => l.CardIds)
                .Distinct()
                .Where(cardMap.ContainsKey)
                .Select(id => cardMap[id])
                .OrderBy(_ => Random.Shared.Next())
                .Take(3)
                .ToList();

            var localIdx = 0;
            foreach (var card in unitCards)
            {
                // Alterna entre 4 formatos distintos de pregunta y los mezcla aleatoriamente
                var mode = (qNum + localIdx + Random.Shared.Next(4)) % 4;
                localIdx++;

                string prompt;
                string? auxReading = card.AuxiliaryReading;
                List<string> options;
                int correctIndex;

                if (mode == 2 && !string.IsNullOrWhiteSpace(card.ExampleSentence) && card.ExampleSentence.Contains(card.Front, StringComparison.OrdinalIgnoreCase))
                {
                    // Hueco en frase real
                    var blanked = card.ExampleSentence.Replace(card.Front, "_____", StringComparison.OrdinalIgnoreCase);
                    prompt = $"Completa el hueco: «{blanked}»";
                    auxReading = string.IsNullOrWhiteSpace(card.ExampleTranslation) ? null : $"Pista: {card.ExampleTranslation}";
                    (options, correctIndex) = BuildRandomOptions(card, languagePool, c => c.Front);
                }
                else if (mode == 1)
                {
                    // Traducción inversa (español -> idioma destino)
                    prompt = $"¿Cómo se dice «{card.Back}»?";
                    auxReading = null;
                    (options, correctIndex) = BuildRandomOptions(card, languagePool, c => c.Front);
                }
                else if (mode == 3)
                {
                    // Verdadero o Falso
                    var isTrue = Random.Shared.Next(2) == 0;
                    var shownMeaning = card.Back;
                    if (!isTrue)
                    {
                        var fake = languagePool
                            .Where(c => c.Id != card.Id && !string.Equals(c.Back, card.Back, StringComparison.OrdinalIgnoreCase))
                            .OrderBy(_ => Random.Shared.Next())
                            .FirstOrDefault();
                        if (fake is not null)
                            shownMeaning = fake.Back;
                        else
                            isTrue = true;
                    }

                    prompt = $"¿«{card.Front}» significa «{shownMeaning}»?";
                    options = ["Verdadero", "Falso"];
                    correctIndex = isTrue ? 0 : 1;
                }
                else
                {
                    // Traducción directa (idioma destino -> español)
                    prompt = $"¿Qué significa «{card.Front}»?";
                    (options, correctIndex) = BuildRandomOptions(card, languagePool, c => c.Back);
                }

                questions.Add(new PlacementQuestion
                {
                    Id = $"pq-{qNum}-{card.Id}",
                    CardId = card.Id,
                    UnitNumber = unit.Number,
                    Prompt = prompt,
                    AuxiliaryReading = auxReading,
                    Options = options,
                    CorrectOptionIndex = correctIndex
                });
                qNum++;
            }
        }

        // Mezcla el orden final de las preguntas manteniendo su UnitNumber para el desglose
        return questions.OrderBy(_ => Random.Shared.Next()).ToList();
    }

    private static (List<string> Options, int CorrectIndex) BuildRandomOptions(
        Card target,
        IReadOnlyList<Card> languagePool,
        Func<Card, string> selector)
    {
        var correctText = selector(target);
        var distractors = languagePool
            .Where(c => c.Id != target.Id && !string.Equals(selector(c), correctText, StringComparison.OrdinalIgnoreCase))
            .Select(selector)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(_ => Random.Shared.Next())
            .Take(3)
            .ToList();

        var options = new List<string> { correctText };
        options.AddRange(distractors);

        for (var i = options.Count - 1; i > 0; i--)
        {
            var j = Random.Shared.Next(i + 1);
            (options[i], options[j]) = (options[j], options[i]);
        }

        var correctIndex = options.IndexOf(correctText);
        return (options, correctIndex);
    }
    private static (List<string> Options, int CorrectIndex) BuildOptions(
        Card target,
        IReadOnlyList<Card> languagePool,
        int seedIndex,
        Func<Card, string> selector)
    {
        var correctText = selector(target);
        var distractors = languagePool
            .Where(c => c.Id != target.Id && !string.Equals(selector(c), correctText, StringComparison.OrdinalIgnoreCase))
            .Select(selector)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(text => HashCode.Combine(text, target.Id))
            .Take(3)
            .ToList();

        var options = new List<string> { correctText };
        options.AddRange(distractors);

        var insertAt = options.Count > 1 ? seedIndex % options.Count : 0;
        if (insertAt != 0)
        {
            (options[0], options[insertAt]) = (options[insertAt], options[0]);
        }

        return (options, insertAt);
    }

    private static List<string> SplitSentenceTokens(string sentence, string languageCode)
    {
        var cleaned = sentence.Trim().TrimEnd('.', '。');
        if (cleaned.Contains(' '))
        {
            return cleaned
                .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();
        }

        if (languageCode is "zh" or "ja")
        {
            return cleaned
                .Where(ch => !char.IsWhiteSpace(ch) && ch != '、' && ch != '，')
                .Select(ch => ch.ToString())
                .ToList();
        }

        return [cleaned];
    }

    private static List<string> RotateTokens(IReadOnlyList<string> tokens)
    {
        if (tokens.Count <= 1)
            return [.. tokens];

        var result = tokens.Skip(1).Reverse().Append(tokens[0]).ToList();
        if (result.SequenceEqual(tokens))
        {
            (result[0], result[1]) = (result[1], result[0]);
        }
        return result;
    }
}
