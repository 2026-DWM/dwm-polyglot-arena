using Microsoft.EntityFrameworkCore;
using Tilde.Api.Contracts;
using Tilde.Api.Data;
using Tilde.Api.Domain;

namespace Tilde.Api.Services;

/// <summary>Idiomas, catálogo de cursos, unidades, detalle de lecciones y mazos.</summary>
public sealed class CourseService(
    TildeDbContext db,
    ICurrentUser currentUser,
    IClock clock)
{
    public async Task<IReadOnlyList<LanguageDto>> GetLanguagesAsync(CancellationToken ct = default)
    {
        var languages = await db.Languages.AsNoTracking().ToListAsync(ct);
        return languages.Select(QueryHelpers.MapLanguage).ToList();
    }

    public async Task<IReadOnlyList<CourseSummaryDto>> GetCoursesAsync(CancellationToken ct = default)
    {
        var languages = await db.Languages.AsNoTracking().ToDictionaryAsync(l => l.Code, ct);
        var courses = await db.Courses
            .AsNoTracking()
            .Include(c => c.Units.OrderBy(u => u.Number))
            .ThenInclude(u => u.Lessons.OrderBy(l => l.Order))
            .AsSplitQuery()
            .Where(c => c.Status == CourseStatus.Publicado)
            .ToListAsync(ct);

        Dictionary<string, Enrollment> enrollments = [];
        HashSet<string> completedLessonIds = [];

        if (currentUser.UserId is string userId)
        {
            enrollments = await db.Enrollments
                .AsNoTracking()
                .Where(e => e.UserId == userId && e.Status != EnrollmentStatus.Abandonado)
                .ToDictionaryAsync(e => e.CourseId, ct);

            completedLessonIds = (await db.LessonProgresses
                .AsNoTracking()
                .Where(p => p.UserId == userId && p.Completed)
                .Select(p => p.LessonId)
                .ToListAsync(ct))
                .ToHashSet();
        }

        return courses
            .Select(c => QueryHelpers.MapCourseSummary(
                languages[c.LanguageCode],
                c,
                enrollments.GetValueOrDefault(c.Id),
                completedLessonIds))
            .ToList();
    }

    public async Task<CourseSummaryDto> StartCourseAsync(string languageCode, CancellationToken ct = default)
    {
        var userId = currentUser.RequiredUserId;
        var lang = await QueryHelpers.FindLanguageOrThrowAsync(db, languageCode, ct);
        var course = await QueryHelpers.FindCourseWithUnitsOrThrowAsync(db, lang.Code, ct);

        var enrollment = await db.Enrollments.FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == course.Id, ct);
        if (enrollment is null)
        {
            enrollment = new Enrollment
            {
                UserId = userId,
                CourseId = course.Id,
                LanguageCode = lang.Code,
                Status = EnrollmentStatus.EnCurso,
                CurrentUnitNumber = 1,
                StartedAt = clock.UtcNow
            };
            db.Enrollments.Add(enrollment);

            db.DomainEvents.Add(new DomainEvent(
                Id: $"evt-{Guid.NewGuid():N}",
                UserId: userId,
                Type: DomainEventType.CursoIniciado,
                LanguageCode: lang.Code,
                ReferenceId: course.Id,
                XpDelta: Xp.Zero,
                CreditsDelta: Credits.Zero,
                OccurredAt: clock.UtcNow,
                Description: $"Curso iniciado: {course.Title}"));

            await db.SaveChangesAsync(ct);
        }
        else if (enrollment.Status == EnrollmentStatus.Abandonado)
        {
            enrollment.Status = EnrollmentStatus.EnCurso;
            await db.SaveChangesAsync(ct);
        }

        var completedLessonIds = (await db.LessonProgresses
            .AsNoTracking()
            .Where(p => p.UserId == userId && p.Completed)
            .Select(p => p.LessonId)
            .ToListAsync(ct))
            .ToHashSet();

        return QueryHelpers.MapCourseSummary(lang, course, enrollment, completedLessonIds);
    }

    public async Task<UnitDto> GetCurrentUnitAsync(string languageCode, CancellationToken ct = default)
    {
        var userId = currentUser.RequiredUserId;
        var lang = await QueryHelpers.FindLanguageOrThrowAsync(db, languageCode, ct);
        var course = await QueryHelpers.FindCourseWithUnitsOrThrowAsync(db, lang.Code, ct);
        var enrollment = await db.Enrollments
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == course.Id, ct);

        var unitNumber = enrollment?.CurrentUnitNumber ?? 1;
        var unit = course.Units.FirstOrDefault(u => u.Number == unitNumber) ?? course.Units.First();
        var unitLessonIds = unit.Lessons.Select(l => l.Id).ToList();
        var progressByLesson = await db.LessonProgresses
            .AsNoTracking()
            .Where(p => p.UserId == userId && unitLessonIds.Contains(p.LessonId))
            .ToDictionaryAsync(p => p.LessonId, ct);

        return QueryHelpers.MapUnit(unit, enrollment, progressByLesson);
    }

    public async Task<IReadOnlyList<UnitDto>> GetUnitsAsync(string languageCode, CancellationToken ct = default)
    {
        var userId = currentUser.RequiredUserId;
        var lang = await QueryHelpers.FindLanguageOrThrowAsync(db, languageCode, ct);
        var course = await QueryHelpers.FindCourseWithUnitsOrThrowAsync(db, lang.Code, ct);
        var enrollment = await db.Enrollments
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == course.Id, ct);

        var allLessonIds = course.Units.SelectMany(u => u.Lessons).Select(l => l.Id).ToList();
        Dictionary<string, LessonProgress> progressByLesson = allLessonIds.Count == 0
            ? []
            : await db.LessonProgresses
                .AsNoTracking()
                .Where(p => p.UserId == userId && allLessonIds.Contains(p.LessonId))
                .ToDictionaryAsync(p => p.LessonId, ct);

        return course.Units
            .OrderBy(u => u.Number)
            .Select(u => QueryHelpers.MapUnit(u, enrollment, progressByLesson))
            .ToList();
    }

    public async Task<LessonDetailDto> GetLessonDetailAsync(string languageCode, string lessonId, CancellationToken ct = default)
    {
        var lang = await QueryHelpers.FindLanguageOrThrowAsync(db, languageCode, ct);
        var course = await QueryHelpers.FindCourseWithUnitsOrThrowAsync(db, lang.Code, ct);
        var (unit, lesson) = QueryHelpers.FindLessonInCourseOrThrow(course, lessonId);

        Enrollment? enrollment = null;
        Dictionary<string, LessonProgress> progressByLesson = [];
        var dueCount = lesson.CardIds.Count;

        if (currentUser.UserId is string userId)
        {
            enrollment = await db.Enrollments
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == course.Id, ct);

            var unitLessonIds = unit.Lessons.Select(l => l.Id).ToList();
            progressByLesson = await db.LessonProgresses
                .AsNoTracking()
                .Where(p => p.UserId == userId && unitLessonIds.Contains(p.LessonId))
                .ToDictionaryAsync(p => p.LessonId, ct);

            if (lesson.CardIds.Count > 0)
            {
                var now = clock.UtcNow;
                var notDueCount = await db.CardProgresses
                    .AsNoTracking()
                    .CountAsync(p => p.UserId == userId && lesson.CardIds.Contains(p.CardId) && p.DueAt > now, ct);
                dueCount = lesson.CardIds.Count - notDueCount;
            }
        }

        var unitDto = QueryHelpers.MapUnit(unit, enrollment, progressByLesson);
        var node = unitDto.Nodes.First(n => n.Id == lesson.Id);
        progressByLesson.TryGetValue(lesson.Id, out var lp);

        return new LessonDetailDto(
            lesson.Id,
            unit.Id,
            unit.Number,
            unit.Title,
            lang.Code,
            lang.Direction.ToString().ToLowerInvariant(),
            lesson.Title,
            lesson.TopicLower,
            lesson.EstimatedMinutes,
            lesson.IsMilestone,
            node.State,
            lp?.BestScorePercent ?? 0,
            lp?.ActivitiesCompleted ?? 0,
            lesson.CardIds.Count,
            dueCount,
            lang.ApplicableActivities.Select(a => a.ToString()).ToList());
    }

    public async Task<IReadOnlyList<DeckSummaryDto>> GetDecksByLanguageAsync(string languageCode, CancellationToken ct = default)
    {
        var lang = await QueryHelpers.FindLanguageOrThrowAsync(db, languageCode, ct);
        var userId = currentUser.UserId;

        var decks = await db.Decks
            .AsNoTracking()
            .Where(d => d.LanguageCode == lang.Code &&
                        (d.Visibility == DeckVisibility.Publico || (userId != null && d.AuthorUserId == userId)))
            .ToListAsync(ct);

        if (decks.Count == 0) return [];

        var deckIds = decks.Select(d => d.Id).ToList();
        var counts = await db.Cards
            .AsNoTracking()
            .Where(c => deckIds.Contains(c.DeckId))
            .GroupBy(c => c.DeckId)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count, ct);

        return decks
            .Select(d => new DeckSummaryDto(
                d.Id,
                d.LanguageCode,
                d.Title,
                d.Description,
                d.Origin.ToString(),
                d.Visibility.ToString(),
                d.ClonedFromDeckId,
                counts.GetValueOrDefault(d.Id),
                d.Tags))
            .ToList();
    }

    public async Task<DeckSummaryDto> CloneDeckAsync(string deckId, CancellationToken ct = default)
    {
        var userId = currentUser.RequiredUserId;
        var original = await db.Decks
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == deckId && d.Visibility == DeckVisibility.Publico, ct)
            ?? throw ApiException.NotFound($"Mazo público desconocido: {deckId}");

        var now = clock.UtcNow;
        var cloneId = $"deck-clone-{Guid.NewGuid():N}";
        var clone = new Deck
        {
            Id = cloneId,
            LanguageCode = original.LanguageCode,
            Title = $"{original.Title} (copia)",
            Description = original.Description,
            AuthorUserId = userId,
            Visibility = DeckVisibility.Privado,
            Origin = ContentOrigin.Comunidad,
            ClonedFromDeckId = original.Id,
            Tags = [.. original.Tags],
            CreatedAt = now
        };
        db.Decks.Add(clone);

        var originalCards = await db.Cards.AsNoTracking().Where(c => c.DeckId == original.Id).ToListAsync(ct);
        foreach (var c in originalCards)
        {
            db.Cards.Add(new Card
            {
                Id = $"card-{Guid.NewGuid():N}",
                DeckId = cloneId,
                LanguageCode = c.LanguageCode,
                Front = c.Front,
                Back = c.Back,
                AuxiliaryReading = c.AuxiliaryReading,
                ExampleSentence = c.ExampleSentence,
                ExampleTranslation = c.ExampleTranslation,
                Notes = c.Notes,
                Type = c.Type,
                Tags = [.. c.Tags],
                StrokeHints = [.. c.StrokeHints]
            });
        }

        db.DomainEvents.Add(new DomainEvent(
            Id: $"evt-{Guid.NewGuid():N}",
            UserId: userId,
            Type: DomainEventType.MazoClonado,
            LanguageCode: original.LanguageCode,
            ReferenceId: cloneId,
            XpDelta: Xp.Zero,
            CreditsDelta: Credits.Zero,
            OccurredAt: now,
            Description: $"Mazo clonado desde {original.Id}"));

        await db.SaveChangesAsync(ct);

        return new DeckSummaryDto(
            clone.Id,
            clone.LanguageCode,
            clone.Title,
            clone.Description,
            clone.Origin.ToString(),
            clone.Visibility.ToString(),
            clone.ClonedFromDeckId,
            originalCards.Count,
            clone.Tags);
    }
}