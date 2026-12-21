using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Tilde.Api.Domain;
using Tilde.Api.Services;

namespace Tilde.Api.Data;

/// <summary>Aplica migraciones pendientes y ejecuta la carga semilla de forma idempotente.</summary>
public static class DbInitializer
{
    public static async Task InitializeAsync(TildeDbContext db, CancellationToken ct = default)
    {
        await db.Database.MigrateAsync(ct);

        var hasher = new PasswordHasher<User>();

        if (!await db.Users.AnyAsync(ct) && !await db.Courses.AnyAsync(ct))
        {
            var buffer = new SeedDataBuffer();
            SeedData.Populate(buffer);

            foreach (var user in buffer.Users)
            {
                if (user.Id != SeedData.SystemUserId && string.IsNullOrEmpty(user.PasswordHash))
                    user.PasswordHash = hasher.HashPassword(user, AuthService.DemoSeedPassword);
            }

            // Inserción en orden padre -> hijo para respetar claves foráneas.
            db.Languages.AddRange(buffer.Languages);
            db.Users.AddRange(buffer.Users);
            db.UserStats.AddRange(buffer.Stats.Values);
            db.Badges.AddRange(buffer.Badges);
            db.StoreItems.AddRange(buffer.StoreItems);
            db.Courses.AddRange(buffer.Courses);
            db.Decks.AddRange(buffer.Decks);
            db.Cards.AddRange(buffer.Cards);
            db.Enrollments.AddRange(buffer.Enrollments);
            db.CardProgresses.AddRange(buffer.CardProgresses);
            db.LessonProgresses.AddRange(buffer.LessonProgresses);
            db.ReviewLogs.AddRange(buffer.ReviewLogs);
            db.ActivityAttempts.AddRange(buffer.ActivityAttempts);
            db.ExamAttempts.AddRange(buffer.ExamAttempts);
            db.PlacementAttempts.AddRange(buffer.PlacementAttempts);
            db.DailyChallenges.AddRange(buffer.DailyChallenges);
            db.UserBadges.AddRange(buffer.UserBadges);
            db.DomainEvents.AddRange(buffer.Events);

            await db.SaveChangesAsync(ct);
            return;
        }

        // Reparación idempotente por si una BD existente tenía usuarios demo sin hash.
        var usersWithoutHash = await db.Users
            .Where(u => u.Id != SeedData.SystemUserId && (u.PasswordHash == null || u.PasswordHash == ""))
            .ToListAsync(ct);

        if (usersWithoutHash.Count > 0)
        {
            foreach (var user in usersWithoutHash)
                user.PasswordHash = hasher.HashPassword(user, AuthService.DemoSeedPassword);

            await db.SaveChangesAsync(ct);
        }
    }
}