using Microsoft.EntityFrameworkCore;
using Tilde.Api.Contracts;
using Tilde.Api.Data;
using Tilde.Api.Domain;

namespace Tilde.Api.Services;

/// <summary>Cola de estudio SRS (SM-2), registro de repasos y finalización de lecciones.</summary>
public sealed class StudyService(
    TildeDbContext db,
    ICurrentUser currentUser,
    ISrsScheduler srsScheduler,
    GamificationService gamification,
    IClock clock)
{
    public async Task<StudyQueueDto> GetStudyQueueAsync(string lessonId, CancellationToken ct = default)
    {
        var userId = currentUser.RequiredUserId;
        var user = await db.Users.AsNoTracking().FirstAsync(u => u.Id == userId, ct);
        var (_, _, lesson, lang) = await QueryHelpers.FindLessonGlobalOrThrowAsync(db, lessonId, ct);

        var now = clock.UtcNow;
        var (dayStartUtc, dayEndUtc) = QueryHelpers.LocalDayBoundsUtc(now, user.Preferences.TimeZoneId);

        var newReviewedToday = await db.ReviewLogs
            .AsNoTracking()
            .CountAsync(r =>
                r.UserId == userId &&
                r.PreviousIntervalDays == 0 &&
                r.ReviewedAt >= dayStartUtc &&
                r.ReviewedAt < dayEndUtc, ct);

        var remainingNew = Math.Max(0, user.Preferences.DailyNewCardsLimit - newReviewedToday);
        List<Card> cards = lesson.CardIds.Count == 0
            ? []
            : await db.Cards.AsNoTracking().Where(c => lesson.CardIds.Contains(c.Id)).ToListAsync(ct);

        Dictionary<string, CardProgress> progresses = lesson.CardIds.Count == 0
            ? []
            : await db.CardProgresses
                .AsNoTracking()
                .Where(p => p.UserId == userId && lesson.CardIds.Contains(p.CardId))
                .ToDictionaryAsync(p => p.CardId, ct);

        var due = new List<StudyCardDto>();
        var news = new List<StudyCardDto>();
        var upcoming = new List<StudyCardDto>();

        foreach (var card in cards)
        {
            progresses.TryGetValue(card.Id, out var cp);
            var dto = QueryHelpers.MapStudyCard(card, lang, cp, now);
            if (cp is null || cp.State == SrsState.Nueva) news.Add(dto);
            else if (cp.DueAt <= now) due.Add(dto);
            else upcoming.Add(dto);
        }

        var ordered = due
            .OrderBy(c => c.DueAt)
            .Concat(news.Take(remainingNew))
            .ToList();

        if (ordered.Count == 0 && upcoming.Count > 0)
            ordered = upcoming.OrderBy(c => c.DueAt).ToList();

        return new StudyQueueDto(
            lesson.Id,
            lang.Code,
            lang.Direction.ToString().ToLowerInvariant(),
            user.Preferences.DailyNewCardsLimit,
            remainingNew,
            due.Count,
            ordered);
    }

    public async Task<ReviewResultDto> SubmitReviewAsync(string lessonId, SubmitReviewRequest request, CancellationToken ct = default)
    {
        if (!Enum.TryParse<ReviewRating>(request.Rating, ignoreCase: true, out var rating))
            throw ApiException.BadRequest($"Valoración no válida: {request.Rating}. Usa OtraVez, Dificil, Bien o Facil.");

        var userId = currentUser.RequiredUserId;
        var user = await db.Users.FirstAsync(u => u.Id == userId, ct);
        var stats = await db.UserStats.FirstAsync(st => st.UserId == userId, ct);
        var (_, _, lesson, lang) = await QueryHelpers.FindLessonGlobalOrThrowAsync(db, lessonId, ct);

        if (!lesson.CardIds.Contains(request.CardId))
            throw ApiException.BadRequest($"La tarjeta {request.CardId} no pertenece a la lección {lessonId}.");

        var card = await db.Cards.AsNoTracking().FirstOrDefaultAsync(c => c.Id == request.CardId, ct)
            ?? throw ApiException.NotFound($"Tarjeta desconocida: {request.CardId}");

        var now = clock.UtcNow;
        var progress = await db.CardProgresses.FirstOrDefaultAsync(p => p.UserId == userId && p.CardId == card.Id, ct);
        if (progress is null)
        {
            progress = new CardProgress
            {
                UserId = userId,
                CardId = card.Id,
                DueAt = now
            };
            db.CardProgresses.Add(progress);
        }

        var result = srsScheduler.Schedule(progress, rating, now);

        progress.State = result.NewState;
        progress.EaseFactor = result.NewEaseFactor;
        progress.IntervalDays = result.NewIntervalDays;
        progress.Repetitions = result.NewRepetitions;
        progress.Lapses = result.NewLapses;
        progress.DueAt = result.NextDueAt;
        progress.LastReviewedAt = now;
        if (result.WasCorrect && progress.WeakActivityErrors > 0)
            progress.WeakActivityErrors -= 1;

        var (dayStartUtc, dayEndUtc) = QueryHelpers.LocalDayBoundsUtc(now, user.Preferences.TimeZoneId);
        var priorReviewsToday = await db.ReviewLogs
            .AsNoTracking()
            .CountAsync(r => r.UserId == userId && r.ReviewedAt >= dayStartUtc && r.ReviewedAt < dayEndUtc, ct);

        db.ReviewLogs.Add(new ReviewLog(
            Id: $"rev-{Guid.NewGuid():N}",
            UserId: userId,
            CardId: card.Id,
            LessonId: lesson.Id,
            Rating: rating,
            WasCorrect: result.WasCorrect,
            ResponseTimeMs: Math.Max(0, request.ResponseTimeMs),
            PreviousIntervalDays: result.PreviousIntervalDays,
            NewIntervalDays: result.NewIntervalDays,
            ReviewedAt: now));

        stats.TotalReviews += 1;
        if (result.WasCorrect) stats.CorrectReviews += 1;

        var xpAwarded = result.WasCorrect
            ? GamificationService.ApplyDiminishingReturns(baseXp: 5, priorReviewsToday)
            : Xp.Zero;

        var unlockedBadges = await gamification.ApplyRewardAsync(
            user, stats, xpAwarded, Credits.Zero,
            DomainEventType.TarjetaRepasada, lang.Code, card.Id,
            $"Tarjeta repasada ({rating}): {card.Front}",
            countsAsDailyActivity: true,
            ct: ct);

        await db.SaveChangesAsync(ct);

        return new ReviewResultDto(
            card.Id,
            progress.State.ToString(),
            progress.EaseFactor,
            progress.IntervalDays,
            progress.DueAt,
            xpAwarded.Value,
            stats.TodayXp.Value,
            user.Preferences.DailyGoalXp,
            stats.StreakDays,
            unlockedBadges);
    }

    public async Task<CompleteLessonResultDto> CompleteLessonAsync(string lessonId, CancellationToken ct = default)
    {
        var userId = currentUser.RequiredUserId;
        var user = await db.Users.FirstAsync(u => u.Id == userId, ct);
        var stats = await db.UserStats.FirstAsync(st => st.UserId == userId, ct);
        var (course, unitRef, lesson, lang) = await QueryHelpers.FindLessonGlobalOrThrowAsync(db, lessonId, ct);

        if (lesson.IsMilestone)
            throw ApiException.Conflict("El nodo hito se completa superando el examen de unidad.");

        var unit = await db.Units
            .AsNoTracking()
            .Include(u => u.Lessons.OrderBy(l => l.Order))
            .FirstAsync(u => u.Id == unitRef.Id, ct);

        var lp = await db.LessonProgresses.FirstOrDefaultAsync(p => p.UserId == userId && p.LessonId == lesson.Id, ct);
        var alreadyDone = lp?.Completed == true;
        if (lp is null)
        {
            lp = new LessonProgress { UserId = userId, LessonId = lesson.Id };
            db.LessonProgresses.Add(lp);
        }

        var awardedXp = Xp.Zero;
        var awardedCredits = Credits.Zero;
        List<BadgeDto> unlockedBadges = [];

        if (!alreadyDone)
        {
            lp.Completed = true;
            lp.CompletedAt = clock.UtcNow;
            lp.BestScorePercent = Math.Max(lp.BestScorePercent, 85);
            stats.TotalLessonsCompleted += 1;
            stats.TotalMinutesStudied += lesson.EstimatedMinutes;
            awardedXp = new Xp(20);
            awardedCredits = new Credits(15);

            unlockedBadges = await gamification.ApplyRewardAsync(
                user, stats, awardedXp, awardedCredits,
                DomainEventType.LeccionCompletada, lang.Code, lesson.Id,
                $"Lección completada: {lesson.Title}",
                countsAsDailyActivity: true,
                ct: ct);
        }

        await db.SaveChangesAsync(ct);

        var enrollment = await db.Enrollments
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == course.Id, ct);

        var unitLessonIds = unit.Lessons.Select(l => l.Id).ToList();
        var progressByLesson = await db.LessonProgresses
            .AsNoTracking()
            .Where(p => p.UserId == userId && unitLessonIds.Contains(p.LessonId))
            .ToDictionaryAsync(p => p.LessonId, ct);

        var unitDto = QueryHelpers.MapUnit(unit, enrollment, progressByLesson);
        var nextActive = unitDto.Nodes.FirstOrDefault(n => n.State == "active");
        var milestoneUnlocked = unit.Lessons
            .Where(l => !l.IsMilestone)
            .All(l => progressByLesson.TryGetValue(l.Id, out var p) && p.Completed);

        return new CompleteLessonResultDto(
            lesson.Id,
            Completed: true,
            awardedXp.Value,
            awardedCredits.Value,
            unitDto.Completed,
            unitDto.Total,
            nextActive?.Id,
            milestoneUnlocked,
            unlockedBadges);
    }
}