using Microsoft.EntityFrameworkCore;
using Tilde.Api.Contracts;
using Tilde.Api.Data;
using Tilde.Api.Domain;

namespace Tilde.Api.Services;

/// <summary>
/// Motor de gamificación sobre EF Core: XP, créditos, rachas por zona horaria, meta diaria y medallas.
/// </summary>
public sealed class GamificationService(IClock clock, TildeDbContext db)
{
    public void EnsureDailyReset(User user, UserStats stats)
    {
        var todayLocal = SystemClock.LocalDate(clock.UtcNow, user.Preferences.TimeZoneId);
        if (stats.LastDailyXpResetDate != todayLocal)
        {
            stats.TodayXp = Xp.Zero;
            stats.LastDailyXpResetDate = todayLocal;
        }
    }

    /// <summary>
    /// Prepara en el DbContext la actualización de racha, XP, créditos, evento y medallas (el llamante ejecuta SaveChangesAsync).
    /// </summary>
    public async Task<List<BadgeDto>> ApplyRewardAsync(
        User user,
        UserStats stats,
        Xp xpDelta,
        Credits creditsDelta,
        DomainEventType eventType,
        string? languageCode,
        string? referenceId,
        string description,
        bool countsAsDailyActivity = true,
        bool perfectExamAchieved = false,
        CancellationToken ct = default)
    {
        var now = clock.UtcNow;
        var todayLocal = SystemClock.LocalDate(now, user.Preferences.TimeZoneId);
        EnsureDailyReset(user, stats);

        if (countsAsDailyActivity)
            UpdateStreak(stats, todayLocal);

        if (xpDelta.Value > 0)
        {
            stats.TotalXp += xpDelta;
            stats.WeeklyXp += xpDelta;
            stats.TodayXp += xpDelta;
        }

        if (creditsDelta.Value > 0)
            stats.Credits += creditsDelta;

        db.DomainEvents.Add(new DomainEvent(
            Id: $"evt-{Guid.NewGuid():N}",
            UserId: user.Id,
            Type: eventType,
            LanguageCode: languageCode,
            ReferenceId: referenceId,
            XpDelta: xpDelta,
            CreditsDelta: creditsDelta,
            OccurredAt: now,
            Description: description));

        return await EvaluateBadgesAsync(user, stats, perfectExamAchieved, now, ct);
    }

    public static Xp ApplyDiminishingReturns(int baseXp, int eventsTodayForAction)
    {
        var factor = eventsTodayForAction switch
        {
            < 25 => 1.0,
            < 50 => 0.5,
            _ => 0.25
        };
        return new Xp(Math.Max(1, (int)Math.Round(baseXp * factor)));
    }

    private static void UpdateStreak(UserStats stats, DateOnly todayLocal)
    {
        if (stats.LastActivityLocalDate is null)
        {
            stats.StreakDays = 1;
            stats.BestStreakDays = Math.Max(stats.BestStreakDays, stats.StreakDays);
            stats.LastActivityLocalDate = todayLocal;
            return;
        }

        var gap = todayLocal.DayNumber - stats.LastActivityLocalDate.Value.DayNumber;
        if (gap <= 0) return;

        if (gap == 1)
        {
            stats.StreakDays += 1;
        }
        else if (gap == 2 && stats.StreakFreezes > 0)
        {
            stats.StreakFreezes -= 1;
            stats.StreakDays += 1;
        }
        else
        {
            stats.StreakDays = 1;
        }

        stats.BestStreakDays = Math.Max(stats.BestStreakDays, stats.StreakDays);
        stats.LastActivityLocalDate = todayLocal;
    }

    private async Task<List<BadgeDto>> EvaluateBadgesAsync(
        User user,
        UserStats stats,
        bool perfectExamAchieved,
        DateTimeOffset now,
        CancellationToken ct)
    {
        var unlockedNow = new List<BadgeDto>();
        var alreadyOwned = (await db.UserBadges
            .AsNoTracking()
            .Where(ub => ub.UserId == user.Id)
            .Select(ub => ub.BadgeId)
            .ToListAsync(ct))
            .ToHashSet();

        var allBadges = await db.Badges.AsNoTracking().ToListAsync(ct);

        foreach (var badge in allBadges)
        {
            if (alreadyOwned.Contains(badge.Id)) continue;

            var meets = badge.ConditionKey switch
            {
                "lessons_completed" => stats.TotalLessonsCompleted >= badge.Threshold,
                "streak_days" => stats.StreakDays >= badge.Threshold,
                "total_reviews" => stats.TotalReviews >= badge.Threshold,
                "perfect_exam" => perfectExamAchieved,
                _ => false
            };

            if (!meets) continue;

            db.UserBadges.Add(new UserBadge(user.Id, badge.Id, now));
            if (badge.RewardCredits.Value > 0)
                stats.Credits += badge.RewardCredits;

            db.DomainEvents.Add(new DomainEvent(
                Id: $"evt-{Guid.NewGuid():N}",
                UserId: user.Id,
                Type: DomainEventType.MedallaObtenida,
                LanguageCode: null,
                ReferenceId: badge.Id,
                XpDelta: Xp.Zero,
                CreditsDelta: badge.RewardCredits,
                OccurredAt: now,
                Description: $"Medalla desbloqueada: {badge.Name}"));

            unlockedNow.Add(new BadgeDto(
                badge.Id,
                badge.Name,
                badge.Description,
                badge.Icon,
                badge.RewardCredits.Value,
                Unlocked: true,
                AwardedAt: now));
        }

        return unlockedNow;
    }

    public async Task<List<BadgeDto>> MapBadgesAsync(string userId, CancellationToken ct = default)
    {
        var owned = await db.UserBadges
            .AsNoTracking()
            .Where(ub => ub.UserId == userId)
            .ToDictionaryAsync(ub => ub.BadgeId, ub => ub.AwardedAt, ct);

        var badges = await db.Badges.AsNoTracking().ToListAsync(ct);

        return badges
            .Select(b => new BadgeDto(
                b.Id,
                b.Name,
                b.Description,
                b.Icon,
                b.RewardCredits.Value,
                Unlocked: owned.ContainsKey(b.Id),
                AwardedAt: owned.TryGetValue(b.Id, out var awardedAt) ? awardedAt : null))
            .ToList();
    }

    public async Task<List<RankingEntryDto>> BuildRankingAsync(string currentUserId, CancellationToken ct = default)
    {
        var rows = await (
            from u in db.Users.AsNoTracking()
            join st in db.UserStats.AsNoTracking() on u.Id equals st.UserId
            where u.Id != SeedData.SystemUserId && (u.Preferences.ShowInRanking || u.Id == currentUserId)
            orderby st.WeeklyXp descending, st.StreakDays descending
            select new { u.Id, u.Alias, st.WeeklyXp, st.StreakDays }
        ).ToListAsync(ct);

        return rows
            .Select((x, idx) => new RankingEntryDto(
                Position: idx + 1,
                Alias: x.Alias,
                WeeklyXp: x.WeeklyXp.Value,
                StreakDays: x.StreakDays,
                IsCurrentUser: x.Id == currentUserId))
            .ToList();
    }
}