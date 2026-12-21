using Microsoft.EntityFrameworkCore;
using Tilde.Api.Contracts;
using Tilde.Api.Data;
using Tilde.Api.Domain;

namespace Tilde.Api.Services;

/// <summary>Perfil, ajustes, meta diaria, dashboard, medallas y ranking del usuario.</summary>
public sealed class UserService(
    TildeDbContext db,
    ICurrentUser currentUser,
    GamificationService gamification,
    IClock clock)
{
    public async Task<UserSummaryDto> GetCurrentUserAsync(CancellationToken ct = default)
    {
        var userId = currentUser.RequiredUserId;
        var user = await db.Users.AsNoTracking().FirstAsync(u => u.Id == userId, ct);
        var stats = await db.UserStats.AsNoTracking().FirstAsync(st => st.UserId == userId, ct);
        gamification.EnsureDailyReset(user, stats);

        return new UserSummaryDto(user.Name, user.Alias, user.Role.ToString(), stats.StreakDays, stats.Credits.Value);
    }

    public async Task<UserSettingsDto> GetSettingsAsync(CancellationToken ct = default)
    {
        var userId = currentUser.RequiredUserId;
        var user = await db.Users.AsNoTracking().FirstAsync(u => u.Id == userId, ct);
        return MapSettings(user.Preferences);
    }

    public async Task<UserSettingsDto> UpdateSettingsAsync(UpdateUserSettingsRequest request, CancellationToken ct = default)
    {
        var userId = currentUser.RequiredUserId;
        var user = await db.Users.FirstAsync(u => u.Id == userId, ct);
        var p = user.Preferences;

        if (!string.IsNullOrWhiteSpace(request.InterfaceLanguage))
            p.InterfaceLanguage = request.InterfaceLanguage.Trim().ToLowerInvariant();

        if (!string.IsNullOrWhiteSpace(request.Theme))
        {
            if (!Enum.TryParse<ThemeMode>(request.Theme, ignoreCase: true, out var theme))
                throw ApiException.BadRequest($"Tema no válido: {request.Theme}. Usa Sistema, Claro u Oscuro.");
            p.Theme = theme;
        }

        if (request.DailyGoalXp is int goalXp)
        {
            if (goalXp < 10 || goalXp > 500)
                throw ApiException.BadRequest("La meta diaria de XP debe estar entre 10 y 500.");
            p.DailyGoalXp = goalXp;
        }

        if (!string.IsNullOrWhiteSpace(request.TimeZoneId))
            p.TimeZoneId = request.TimeZoneId.Trim();

        if (request.DailyReminder is bool reminder) p.DailyReminder = reminder;
        if (request.SoundEffects is bool sound) p.SoundEffects = sound;
        if (request.FocusMode is bool focus) p.FocusMode = focus;
        if (request.ShowInRanking is bool showRanking) p.ShowInRanking = showRanking;

        if (request.DailyNewCardsLimit is int limit)
        {
            if (limit < 1 || limit > 100)
                throw ApiException.BadRequest("El límite diario de tarjetas nuevas debe estar entre 1 y 100.");
            p.DailyNewCardsLimit = limit;
        }

        await db.SaveChangesAsync(ct);
        return MapSettings(p);
    }

    public async Task<DailyGoalDto> GetDailyGoalAsync(CancellationToken ct = default)
    {
        var userId = currentUser.RequiredUserId;
        var user = await db.Users.AsNoTracking().FirstAsync(u => u.Id == userId, ct);
        var stats = await db.UserStats.AsNoTracking().FirstAsync(st => st.UserId == userId, ct);
        gamification.EnsureDailyReset(user, stats);
        return new DailyGoalDto(stats.TodayXp.Value, user.Preferences.DailyGoalXp);
    }

    public async Task<ProfileDto> GetProfileAsync(CancellationToken ct = default)
    {
        var userId = currentUser.RequiredUserId;
        var user = await db.Users.AsNoTracking().FirstAsync(u => u.Id == userId, ct);
        var stats = await db.UserStats.AsNoTracking().FirstAsync(st => st.UserId == userId, ct);
        gamification.EnsureDailyReset(user, stats);

        var accuracy = stats.TotalReviews > 0
            ? (int)Math.Round(100.0 * stats.CorrectReviews / stats.TotalReviews)
            : 0;

        var myCourses = await LoadEnrolledCoursesAsync(userId, ct);
        var badges = await gamification.MapBadgesAsync(userId, ct);

        return new ProfileDto(
            new UserSummaryDto(user.Name, user.Alias, user.Role.ToString(), stats.StreakDays, stats.Credits.Value),
            new ProfileSummaryCardsDto(stats.StreakDays, stats.Credits.Value, stats.TotalLessonsCompleted, accuracy),
            stats.TotalXp.Value,
            stats.BestStreakDays,
            stats.StreakFreezes,
            myCourses,
            badges);
    }

    public async Task<DashboardDto> GetDashboardAsync(CancellationToken ct = default)
    {
        var userId = currentUser.RequiredUserId;
        var user = await db.Users.AsNoTracking().FirstAsync(u => u.Id == userId, ct);
        var stats = await db.UserStats.AsNoTracking().FirstAsync(st => st.UserId == userId, ct);
        gamification.EnsureDailyReset(user, stats);
        var now = clock.UtcNow;

        var userCards = await db.CardProgresses.AsNoTracking().Where(p => p.UserId == userId).ToListAsync(ct);
        var mastered = userCards.Count(p => p.State == SrsState.Dominada);
        var learning = userCards.Count(p => p.State is SrsState.EnAprendizaje or SrsState.EnRepaso);
        var dueCount = userCards.Count(p => p.State != SrsState.Nueva && p.DueAt <= now);

        var weakIds = userCards.Where(p => p.IsWeak).Select(p => p.CardId).Distinct().ToList();
        List<WeakPointDto> weakPoints = weakIds.Count == 0
            ? []
            : await db.Cards
                .AsNoTracking()
                .Where(c => weakIds.Contains(c.Id))
                .Select(c => new WeakPointDto(c.Id, c.Front, c.Back, c.AuxiliaryReading))
                .ToListAsync(ct);

        var accuracy = stats.TotalReviews > 0
            ? (int)Math.Round(100.0 * stats.CorrectReviews / stats.TotalReviews)
            : 0;

        var courses = await LoadEnrolledCoursesAsync(userId, ct);

        return new DashboardDto(
            stats.TotalXp.Value,
            stats.WeeklyXp.Value,
            stats.TodayXp.Value,
            user.Preferences.DailyGoalXp,
            stats.StreakDays,
            stats.BestStreakDays,
            stats.Credits.Value,
            accuracy,
            stats.TotalMinutesStudied,
            mastered,
            learning,
            dueCount,
            stats.TotalReviews,
            weakPoints,
            courses);
    }

    public Task<List<BadgeDto>> GetBadgesAsync(CancellationToken ct = default) =>
        gamification.MapBadgesAsync(currentUser.RequiredUserId, ct);

    public async Task<IReadOnlyList<RankingEntryDto>> GetRankingAsync(string languageCode, CancellationToken ct = default)
    {
        var userId = currentUser.RequiredUserId;
        await QueryHelpers.FindLanguageOrThrowAsync(db, languageCode, ct);
        return await gamification.BuildRankingAsync(userId, ct);
    }

    private async Task<List<CourseSummaryDto>> LoadEnrolledCoursesAsync(string userId, CancellationToken ct)
    {
        var enrollments = await db.Enrollments
            .AsNoTracking()
            .Where(e => e.UserId == userId && e.Status != EnrollmentStatus.Abandonado)
            .ToDictionaryAsync(e => e.CourseId, ct);

        if (enrollments.Count == 0) return [];

        var courseIds = enrollments.Keys.ToList();
        var courses = await db.Courses
            .AsNoTracking()
            .Include(c => c.Units.OrderBy(u => u.Number))
            .ThenInclude(u => u.Lessons.OrderBy(l => l.Order))
            .AsSplitQuery()
            .Where(c => courseIds.Contains(c.Id))
            .ToListAsync(ct);

        var langCodes = courses.Select(c => c.LanguageCode).Distinct().ToList();
        var languages = await db.Languages
            .AsNoTracking()
            .Where(l => langCodes.Contains(l.Code))
            .ToDictionaryAsync(l => l.Code, ct);

        var completedLessonIds = (await db.LessonProgresses
            .AsNoTracking()
            .Where(p => p.UserId == userId && p.Completed)
            .Select(p => p.LessonId)
            .ToListAsync(ct))
            .ToHashSet();

        return courses
            .Select(c => QueryHelpers.MapCourseSummary(languages[c.LanguageCode], c, enrollments[c.Id], completedLessonIds))
            .ToList();
    }

    private static UserSettingsDto MapSettings(UserPreferences p) => new(
        p.InterfaceLanguage,
        p.Theme.ToString(),
        p.DailyGoalXp,
        p.TimeZoneId,
        p.DailyReminder,
        p.SoundEffects,
        p.FocusMode,
        p.ShowInRanking,
        p.DailyNewCardsLimit);
}