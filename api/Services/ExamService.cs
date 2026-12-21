using Microsoft.EntityFrameworkCore;
using Tilde.Api.Contracts;
using Tilde.Api.Data;
using Tilde.Api.Domain;

namespace Tilde.Api.Services;

/// <summary>Gestión de exámenes de unidad y de colocación sobre EF Core con validación en servidor.</summary>
public sealed class ExamService(
    TildeDbContext db,
    ICurrentUser currentUser,
    ContentGenerator contentGenerator,
    GamificationService gamification,
    IClock clock)
{
    public async Task<ExamStartDto> StartUnitExamAsync(string languageCode, int unitNumber, CancellationToken ct = default)
    {
        var userId = currentUser.RequiredUserId;
        var lang = await QueryHelpers.FindLanguageOrThrowAsync(db, languageCode, ct);
        var course = await QueryHelpers.FindCourseWithUnitsOrThrowAsync(db, lang.Code, ct);

        var enrollment = await db.Enrollments
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == course.Id, ct)
            ?? throw ApiException.Conflict($"Debes empezar primero el curso de {lang.Name}.");

        var unit = course.Units.FirstOrDefault(u => u.Number == unitNumber)
            ?? throw ApiException.NotFound($"La unidad {unitNumber} no existe en el curso de {lang.Name}.");

        if (unitNumber > enrollment.CurrentUnitNumber)
            throw ApiException.Conflict($"La unidad {unitNumber} todavía está bloqueada.");

        var regularLessons = unit.Lessons.Where(l => !l.IsMilestone).ToList();
        var regularIds = regularLessons.Select(l => l.Id).ToList();
        var completedIds = (await db.LessonProgresses
            .AsNoTracking()
            .Where(lp => lp.UserId == userId && regularIds.Contains(lp.LessonId) && lp.Completed)
            .Select(lp => lp.LessonId)
            .ToListAsync(ct))
            .ToHashSet();

        var pending = regularLessons.Where(l => !completedIds.Contains(l.Id)).Select(l => l.Title).ToList();
        if (pending.Count > 0)
        {
            throw ApiException.Conflict(
                $"Completa todas las lecciones antes de hacer el examen de unidad (pendientes: {string.Join(", ", pending)}).");
        }

        var unitCardIds = unit.Lessons.SelectMany(l => l.CardIds).ToHashSet();
        var langPool = await db.Cards.AsNoTracking().Where(c => c.LanguageCode == lang.Code).ToListAsync(ct);
        var unitCards = langPool.Where(c => unitCardIds.Contains(c.Id)).ToList();
        var questions = contentGenerator.GenerateExamQuestions(unitCards, langPool);

        if (questions.Count == 0)
            throw ApiException.Conflict("No hay tarjetas suficientes para generar el examen.");

        var now = clock.UtcNow;
        var attempt = new ExamAttempt
        {
            Id = $"exam-{Guid.NewGuid():N}",
            UserId = userId,
            CourseId = course.Id,
            LanguageCode = lang.Code,
            UnitNumber = unitNumber,
            TimeLimitSeconds = unit.ExamTimeLimitSeconds,
            PassPercent = unit.ExamPassPercent,
            Questions = questions,
            StartedAt = now,
            ExpiresAt = now.AddSeconds(unit.ExamTimeLimitSeconds)
        };
        db.ExamAttempts.Add(attempt);
        await db.SaveChangesAsync(ct);

        return new ExamStartDto(
            attempt.Id,
            attempt.CourseId,
            attempt.LanguageCode,
            attempt.UnitNumber,
            attempt.TimeLimitSeconds,
            attempt.PassPercent,
            lang.Direction.ToString().ToLowerInvariant(),
            attempt.StartedAt,
            attempt.ExpiresAt,
            attempt.Questions.Select(q => new ExamQuestionDto(q.Id, q.Prompt, q.AuxiliaryReading, q.Options)).ToList());
    }

    public async Task<ExamResultDto> SubmitExamAsync(string attemptId, SubmitExamRequest request, CancellationToken ct = default)
    {
        var userId = currentUser.RequiredUserId;
        var attempt = await db.ExamAttempts.FirstOrDefaultAsync(a => a.Id == attemptId && a.UserId == userId, ct)
            ?? throw ApiException.NotFound($"Intento de examen desconocido: {attemptId}");

        if (attempt.Outcome != ExamOutcome.EnCurso)
            throw ApiException.Conflict("Este intento de examen ya fue enviado.");

        var now = clock.UtcNow;
        var expired = now > attempt.ExpiresAt;
        var answerMap = request.Answers.ToDictionary(a => a.QuestionId, a => a.SelectedOptionIndex);

        var correct = 0;
        var weakCardIds = new List<string>();
        foreach (var q in attempt.Questions)
        {
            if (answerMap.TryGetValue(q.Id, out var selected) && selected == q.CorrectOptionIndex)
                correct++;
            else
                weakCardIds.Add(q.CardId);
        }

        var total = attempt.Questions.Count;
        var scorePercent = total > 0 ? (int)Math.Round(100.0 * correct / total) : 0;
        var passed = !expired && scorePercent >= attempt.PassPercent;

        attempt.SubmittedAt = now;
        attempt.CorrectCount = correct;
        attempt.ScorePercent = scorePercent;
        attempt.WeakCardIds = weakCardIds;
        attempt.Outcome = expired
            ? ExamOutcome.Expirado
            : passed
                ? ExamOutcome.Aprobado
                : ExamOutcome.Suspendido;

        var user = await db.Users.FirstAsync(u => u.Id == userId, ct);
        var stats = await db.UserStats.FirstAsync(st => st.UserId == userId, ct);
        var course = await db.Courses
            .AsNoTracking()
            .Include(c => c.Units.OrderBy(u => u.Number))
            .ThenInclude(u => u.Lessons.OrderBy(l => l.Order))
            .AsSplitQuery()
            .FirstAsync(c => c.Id == attempt.CourseId, ct);
        var unit = course.Units.First(u => u.Number == attempt.UnitNumber);
        var enrollment = await db.Enrollments.FirstAsync(e => e.UserId == userId && e.CourseId == course.Id, ct);

        var unitUnlocked = false;
        int? unlockedUnitNumber = null;
        var xpAwarded = Xp.Zero;
        var creditsAwarded = Credits.Zero;
        List<BadgeDto> unlockedBadges;

        if (passed)
        {
            xpAwarded = new Xp(scorePercent == 100 ? 60 : 45);
            creditsAwarded = new Credits(scorePercent == 100 ? 50 : 30);

            var milestone = unit.Lessons.FirstOrDefault(l => l.IsMilestone);
            if (milestone is not null)
            {
                var lp = await db.LessonProgresses.FirstOrDefaultAsync(p => p.UserId == userId && p.LessonId == milestone.Id, ct);
                if (lp is null)
                {
                    lp = new LessonProgress { UserId = userId, LessonId = milestone.Id };
                    db.LessonProgresses.Add(lp);
                }
                if (!lp.Completed)
                {
                    lp.Completed = true;
                    lp.CompletedAt = now;
                }
                lp.BestScorePercent = Math.Max(lp.BestScorePercent, scorePercent);
            }

            var nextUnit = course.Units.FirstOrDefault(u => u.Number == attempt.UnitNumber + 1);
            if (nextUnit is not null && enrollment.CurrentUnitNumber < nextUnit.Number)
            {
                enrollment.CurrentUnitNumber = nextUnit.Number;
                unitUnlocked = true;
                unlockedUnitNumber = nextUnit.Number;
            }
            else if (nextUnit is null)
            {
                enrollment.Status = EnrollmentStatus.Completado;
                enrollment.CompletedAt ??= now;
            }

            unlockedBadges = await gamification.ApplyRewardAsync(
                user, stats, xpAwarded, creditsAwarded,
                DomainEventType.ExamenAprobado, attempt.LanguageCode, attempt.Id,
                $"Examen aprobado en Unidad {attempt.UnitNumber}: {scorePercent}%",
                countsAsDailyActivity: true,
                perfectExamAchieved: scorePercent == 100,
                ct: ct);
        }
        else
        {
            unlockedBadges = await gamification.ApplyRewardAsync(
                user, stats, Xp.Zero, Credits.Zero,
                DomainEventType.ExamenSuspendido, attempt.LanguageCode, attempt.Id,
                expired
                    ? $"Examen expirado en Unidad {attempt.UnitNumber}"
                    : $"Examen suspendido en Unidad {attempt.UnitNumber}: {scorePercent}%",
                countsAsDailyActivity: false,
                ct: ct);
        }

        attempt.AwardedXp = xpAwarded;
        await db.SaveChangesAsync(ct);

        var weakPoints = await LoadWeakPointsAsync(weakCardIds, ct);

        return new ExamResultDto(
            attempt.Id,
            attempt.Outcome.ToString(),
            attempt.ScorePercent,
            attempt.CorrectCount,
            total,
            attempt.PassPercent,
            unitUnlocked,
            unlockedUnitNumber,
            xpAwarded.Value,
            creditsAwarded.Value,
            weakPoints,
            unlockedBadges);
    }

    public async Task<ExamResultDto> GetAttemptAsync(string attemptId, CancellationToken ct = default)
    {
        var userId = currentUser.RequiredUserId;
        var attempt = await db.ExamAttempts
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == attemptId && a.UserId == userId, ct)
            ?? throw ApiException.NotFound($"Intento de examen desconocido: {attemptId}");

        var weakPoints = await LoadWeakPointsAsync(attempt.WeakCardIds, ct);

        return new ExamResultDto(
            attempt.Id,
            attempt.Outcome.ToString(),
            attempt.ScorePercent,
            attempt.CorrectCount,
            attempt.Questions.Count,
            attempt.PassPercent,
            UnitUnlocked: false,
            UnlockedUnitNumber: null,
            attempt.AwardedXp.Value,
            AwardedCredits: 0,
            weakPoints,
            UnlockedBadges: []);
    }

    public async Task<PlacementStartDto> StartPlacementExamAsync(string languageCode, CancellationToken ct = default)
    {
        var userId = currentUser.RequiredUserId;
        var lang = await QueryHelpers.FindLanguageOrThrowAsync(db, languageCode, ct);
        var course = await QueryHelpers.FindCourseWithUnitsOrThrowAsync(db, lang.Code, ct);

        var langPool = await db.Cards.AsNoTracking().Where(c => c.LanguageCode == lang.Code).ToListAsync(ct);
        var questions = contentGenerator.GeneratePlacementQuestions(course, langPool, langPool);
        if (questions.Count == 0)
            throw ApiException.Conflict("No hay preguntas suficientes para el examen inicial.");

        var attempt = new PlacementAttempt
        {
            Id = $"place-{Guid.NewGuid():N}",
            UserId = userId,
            CourseId = course.Id,
            LanguageCode = lang.Code,
            Questions = questions,
            StartedAt = clock.UtcNow
        };
        db.PlacementAttempts.Add(attempt);
        await db.SaveChangesAsync(ct);

        return new PlacementStartDto(
            attempt.Id,
            course.Id,
            lang.Code,
            course.Title,
            lang.Direction.ToString().ToLowerInvariant(),
            questions.Select(q => new PlacementQuestionDto(
                q.Id, q.UnitNumber, q.Prompt, q.AuxiliaryReading, q.Options)).ToList());
    }

    public async Task<PlacementResultDto> SubmitPlacementExamAsync(
        string attemptId,
        SubmitPlacementRequest request,
        CancellationToken ct = default)
    {
        var userId = currentUser.RequiredUserId;
        var attempt = await db.PlacementAttempts.FirstOrDefaultAsync(a => a.Id == attemptId && a.UserId == userId, ct)
            ?? throw ApiException.NotFound($"Intento de examen inicial desconocido: {attemptId}");

        if (attempt.SubmittedAt is not null)
            throw ApiException.Conflict("Este examen inicial ya fue corregido.");

        var course = await db.Courses
            .AsNoTracking()
            .Include(c => c.Units.OrderBy(u => u.Number))
            .ThenInclude(u => u.Lessons.OrderBy(l => l.Order))
            .AsSplitQuery()
            .FirstAsync(c => c.Id == attempt.CourseId, ct);

        var answerMap = request.Answers.ToDictionary(a => a.QuestionId, a => a.SelectedOptionIndex);
        var correctTotal = 0;
        var breakdown = new List<PlacementUnitBreakdownDto>();
        var highestMasteredUnit = 0;

        foreach (var unit in course.Units.OrderBy(u => u.Number))
        {
            var unitQs = attempt.Questions.Where(q => q.UnitNumber == unit.Number).ToList();
            if (unitQs.Count == 0) continue;

            var unitCorrect = unitQs.Count(q =>
                answerMap.TryGetValue(q.Id, out var idx) && idx == q.CorrectOptionIndex);
            correctTotal += unitCorrect;

            breakdown.Add(new PlacementUnitBreakdownDto(unit.Number, unit.Title, unitCorrect, unitQs.Count));
            if (unitCorrect == unitQs.Count && highestMasteredUnit == unit.Number - 1)
                highestMasteredUnit = unit.Number;
        }

        var now = clock.UtcNow;
        var recommendedUnit = Math.Clamp(highestMasteredUnit + 1, 1, course.Units.Count);
        var recUnitObj = course.Units.First(u => u.Number == recommendedUnit);
        var scorePercent = attempt.Questions.Count > 0
            ? (int)Math.Round(100.0 * correctTotal / attempt.Questions.Count)
            : 0;

        var recommendedLevel = recommendedUnit switch
        {
            1 => "Principiante",
            2 => "Básico",
            3 => "Intermedio",
            _ => "Avanzado"
        };

        attempt.SubmittedAt = now;
        attempt.ScorePercent = scorePercent;
        attempt.RecommendedUnitNumber = recommendedUnit;
        attempt.RecommendedLevel = recommendedLevel;

        var applied = false;
        var awardedXp = Xp.Zero;

        if (request.ApplyPlacement)
        {
            var enrollment = await db.Enrollments.FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == course.Id, ct);
            if (enrollment is null)
            {
                db.Enrollments.Add(new Enrollment
                {
                    UserId = userId,
                    CourseId = course.Id,
                    LanguageCode = course.LanguageCode,
                    Status = EnrollmentStatus.EnCurso,
                    CurrentUnitNumber = recommendedUnit,
                    StartedAt = now
                });
            }
            else
            {
                enrollment.CurrentUnitNumber = Math.Max(enrollment.CurrentUnitNumber, recommendedUnit);
                enrollment.Status = EnrollmentStatus.EnCurso;
            }

            var priorLessonIds = course.Units
                .Where(u => u.Number < recommendedUnit)
                .SelectMany(u => u.Lessons)
                .Select(l => l.Id)
                .ToList();

            if (priorLessonIds.Count > 0)
            {
                var existing = await db.LessonProgresses
                    .Where(p => p.UserId == userId && priorLessonIds.Contains(p.LessonId))
                    .ToDictionaryAsync(p => p.LessonId, ct);

                foreach (var lessonId in priorLessonIds)
                {
                    if (existing.TryGetValue(lessonId, out var lp))
                    {
                        lp.Completed = true;
                    }
                    else
                    {
                        db.LessonProgresses.Add(new LessonProgress
                        {
                            UserId = userId,
                            LessonId = lessonId,
                            Completed = true,
                            BestScorePercent = 85,
                            CompletedAt = now
                        });
                    }
                }
            }

            applied = true;
            awardedXp = new Xp(25);
            var user = await db.Users.FirstAsync(u => u.Id == userId, ct);
            var stats = await db.UserStats.FirstAsync(st => st.UserId == userId, ct);
            await gamification.ApplyRewardAsync(
                user, stats, awardedXp, new Credits(20),
                DomainEventType.ExamenAprobado, course.LanguageCode, attempt.Id,
                $"Examen inicial completado ({recommendedLevel}, Unidad {recommendedUnit})",
                countsAsDailyActivity: true,
                ct: ct);
        }

        await db.SaveChangesAsync(ct);

        return new PlacementResultDto(
            attempt.Id,
            scorePercent,
            correctTotal,
            attempt.Questions.Count,
            recommendedUnit,
            recUnitObj.Title,
            recommendedLevel,
            applied,
            awardedXp.Value,
            breakdown);
    }

    private async Task<List<WeakPointDto>> LoadWeakPointsAsync(IReadOnlyCollection<string> weakCardIds, CancellationToken ct)
    {
        var distinct = weakCardIds.Distinct().ToList();
        if (distinct.Count == 0) return [];

        return await db.Cards
            .AsNoTracking()
            .Where(c => distinct.Contains(c.Id))
            .Select(c => new WeakPointDto(c.Id, c.Front, c.Back, c.AuxiliaryReading))
            .ToListAsync(ct);
    }
}