using Microsoft.EntityFrameworkCore;
using Tilde.Api.Contracts;
using Tilde.Api.Data;
using Tilde.Api.Domain;

namespace Tilde.Api.Services;

internal static class QueryHelpers
{
    public static (DateTimeOffset StartUtc, DateTimeOffset EndUtc) LocalDayBoundsUtc(DateTimeOffset utcNow, string timeZoneId)
    {
        TimeZoneInfo tz;
        try
        {
            tz = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        }
        catch (Exception ex) when (ex is TimeZoneNotFoundException or InvalidTimeZoneException)
        {
            tz = TimeZoneInfo.Utc;
        }

        var localNow = TimeZoneInfo.ConvertTime(utcNow, tz);
        var startLocal = DateTime.SpecifyKind(localNow.Date, DateTimeKind.Unspecified);
        if (tz.IsInvalidTime(startLocal)) startLocal = startLocal.AddHours(1);

        var endLocal = startLocal.AddDays(1);
        if (tz.IsInvalidTime(endLocal)) endLocal = endLocal.AddHours(1);

        return (
            new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(startLocal, tz)),
            new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(endLocal, tz)));
    }

    public static LanguageDto MapLanguage(Language l) => new(
        l.Code,
        l.Name,
        l.Badge,
        l.ScriptName,
        l.Direction.ToString().ToLowerInvariant(),
        l.SupportsHandwriting,
        l.AuxiliaryReadingLabel,
        l.SpeechLangTag,
        l.ApplicableActivities.Select(a => a.ToString()).ToList());

    public static CourseSummaryDto MapCourseSummary(
        Language lang,
        Course course,
        Enrollment? enrollment,
        IReadOnlySet<string> completedLessonIds)
    {
        int? progress = null;
        if (enrollment is not null)
        {
            var allLessonIds = course.Units.SelectMany(u => u.Lessons).Select(l => l.Id).ToList();
            var done = allLessonIds.Count(completedLessonIds.Contains);
            progress = allLessonIds.Count > 0 ? (int)Math.Round(100.0 * done / allLessonIds.Count) : 0;
        }

        return new CourseSummaryDto(
            lang.Code,
            lang.Name,
            lang.Badge,
            course.Title,
            course.Description,
            lang.ScriptName,
            lang.Direction.ToString().ToLowerInvariant(),
            lang.SupportsHandwriting,
            Started: enrollment is not null,
            Level: enrollment is not null ? course.DescriptiveLevel : null,
            ProgressPercent: progress,
            CurrentUnitNumber: enrollment?.CurrentUnitNumber,
            TotalUnits: course.Units.Count);
    }

    public static UnitDto MapUnit(
        Unit unit,
        Enrollment? enrollment,
        IReadOnlyDictionary<string, LessonProgress> progressByLessonId)
    {
        var unlocked = enrollment is not null
            ? unit.Number <= enrollment.CurrentUnitNumber
            : unit.Number == 1;

        var orderedLessons = unit.Lessons.OrderBy(l => l.Order).ToList();
        var activeAssigned = false;
        var nodes = new List<LessonNodeDto>(orderedLessons.Count);

        foreach (var lesson in orderedLessons)
        {
            progressByLessonId.TryGetValue(lesson.Id, out var lp);
            var isDone = lp?.Completed == true;

            LessonNodeState state;
            if (lesson.IsMilestone)
            {
                state = isDone ? LessonNodeState.Done : LessonNodeState.Milestone;
            }
            else if (isDone)
            {
                state = LessonNodeState.Done;
            }
            else if (unlocked && !activeAssigned)
            {
                state = LessonNodeState.Active;
                activeAssigned = true;
            }
            else
            {
                state = LessonNodeState.Locked;
            }

            nodes.Add(new LessonNodeDto(
                lesson.Id,
                lesson.Title,
                state.ToString().ToLowerInvariant(),
                lesson.IsMilestone,
                lesson.EstimatedMinutes,
                lp?.BestScorePercent ?? 0));
        }

        var milestone = orderedLessons.FirstOrDefault(l => l.IsMilestone);
        var examPassed = milestone is not null &&
                         progressByLessonId.TryGetValue(milestone.Id, out var mp) &&
                         mp.Completed;
        var doneCount = orderedLessons.Count(l =>
            progressByLessonId.TryGetValue(l.Id, out var lp) && lp.Completed);

        var nextLesson = orderedLessons.FirstOrDefault(l =>
                             !l.IsMilestone &&
                             !(progressByLessonId.TryGetValue(l.Id, out var lp) && lp.Completed))
                         ?? orderedLessons.LastOrDefault();

        return new UnitDto(
            unit.Id,
            unit.Number,
            unit.Title,
            unit.Description,
            doneCount,
            orderedLessons.Count,
            nextLesson?.TopicLower ?? unit.Title.ToLowerInvariant(),
            nextLesson?.EstimatedMinutes ?? 5,
            unlocked,
            examPassed,
            nodes);
    }

    public static StudyCardDto MapStudyCard(Card card, Language lang, CardProgress? cp, DateTimeOffset now) => new(
        card.Id,
        card.Front,
        card.Back,
        card.AuxiliaryReading,
        card.ExampleSentence,
        card.ExampleTranslation,
        card.Notes,
        card.Type.ToString(),
        lang.Direction.ToString().ToLowerInvariant(),
        lang.SupportsHandwriting,
        (cp?.State ?? SrsState.Nueva).ToString(),
        cp?.EaseFactor ?? 2.5,
        cp?.IntervalDays ?? 0,
        cp?.Repetitions ?? 0,
        cp?.IsWeak ?? false,
        cp?.DueAt ?? now);

    public static async Task<Language> FindLanguageOrThrowAsync(TildeDbContext db, string code, CancellationToken ct)
    {
        var normalized = code.Trim().ToLowerInvariant();
        return await db.Languages.AsNoTracking().FirstOrDefaultAsync(l => l.Code == normalized, ct)
               ?? throw ApiException.NotFound($"Idioma desconocido: {code}");
    }

    public static async Task<Course> FindCourseWithUnitsOrThrowAsync(TildeDbContext db, string code, CancellationToken ct)
    {
        var normalized = code.Trim().ToLowerInvariant();
        return await db.Courses
                   .AsNoTracking()
                   .Include(c => c.Units.OrderBy(u => u.Number))
                   .ThenInclude(u => u.Lessons.OrderBy(l => l.Order))
                   .AsSplitQuery()
                   .FirstOrDefaultAsync(c => c.LanguageCode == normalized && c.Status == CourseStatus.Publicado, ct)
               ?? throw ApiException.NotFound($"Curso no disponible para el idioma: {code}");
    }

    public static (Unit Unit, Lesson Lesson) FindLessonInCourseOrThrow(Course course, string lessonId)
    {
        foreach (var unit in course.Units)
        {
            var lesson = unit.Lessons.FirstOrDefault(l => l.Id == lessonId);
            if (lesson is not null)
                return (unit, lesson);
        }
        throw ApiException.NotFound($"Lección desconocida: {lessonId}");
    }

    public static async Task<(Course Course, Unit Unit, Lesson Lesson, Language Language)> FindLessonGlobalOrThrowAsync(
        TildeDbContext db,
        string lessonId,
        CancellationToken ct)
    {
        var found = await (
            from l in db.Lessons.AsNoTracking()
            join u in db.Units.AsNoTracking() on l.UnitId equals u.Id
            join c in db.Courses.AsNoTracking() on u.CourseId equals c.Id
            join lang in db.Languages.AsNoTracking() on c.LanguageCode equals lang.Code
            where l.Id == lessonId
            select new { Course = c, Unit = u, Lesson = l, Language = lang }
        ).FirstOrDefaultAsync(ct);

        return found is null
            ? throw ApiException.NotFound($"Lección desconocida: {lessonId}")
            : (found.Course, found.Unit, found.Lesson, found.Language);
    }
}