using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Tilde.Api.Data;
using Tilde.Api.Domain;

namespace Tilde.Api.Services;

public sealed record AuthUserDto(
    string Id,
    string Name,
    string Alias,
    string Email,
    int Age,
    string Role,
    bool NeedsPlacementChoice);

public sealed record AuthResponseDto(
    string Token,
    AuthUserDto User);

public sealed record RegisterResponseDto(
    string UserId,
    string Name,
    string Alias,
    string Email,
    int Age,
    string Message);

public sealed record SessionResponseDto(
    bool Authenticated,
    AuthUserDto? User);

public sealed record LoginRequest(
    string Identifier,
    string Password);

public sealed record RegisterRequest(
    string Name,
    string Email,
    string Password,
    int? Age,
    string? Alias = null);

public sealed class AuthService(IClock clock, TildeDbContext db)
{
    public const string DemoSeedPassword = "tilde1234";

    private readonly PasswordHasher<User> _hasher = new();

    public async Task<string?> ResolveUserIdAsync(string? token, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(token)) return null;
        var now = clock.UtcNow;
        return await db.UserSessions
            .AsNoTracking()
            .Where(s => s.Token == token && (s.ExpiresAt == null || s.ExpiresAt > now))
            .Select(s => s.UserId)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<SessionResponseDto> GetSessionAsync(string? token, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(token))
            return new SessionResponseDto(false, null);

        var now = clock.UtcNow;
        var user = await (
            from s in db.UserSessions.AsNoTracking()
            join u in db.Users.AsNoTracking() on s.UserId equals u.Id
            where s.Token == token && (s.ExpiresAt == null || s.ExpiresAt > now)
            select u
        ).FirstOrDefaultAsync(ct);

        if (user is null)
            return new SessionResponseDto(false, null);

        var dto = await MapUserAsync(user, ct);
        return new SessionResponseDto(true, dto);
    }

    public async Task<(AuthResponseDto? Result, string? Error, int StatusCode)> LoginAsync(
        LoginRequest request,
        CancellationToken ct = default)
    {
        var identifier = request.Identifier?.Trim() ?? string.Empty;
        var password = request.Password ?? string.Empty;

        if (string.IsNullOrWhiteSpace(identifier) || string.IsNullOrEmpty(password))
            return (null, "Introduce tu correo o alias y la contraseña.", StatusCodes.Status400BadRequest);

        var emailLower = identifier.ToLowerInvariant();
        var found = await db.Users.FirstOrDefaultAsync(u =>
            u.Id != SeedData.SystemUserId &&
            (u.Email == emailLower || u.Alias == identifier), ct);

        if (found is null || string.IsNullOrEmpty(found.PasswordHash))
            return (null, "Correo, alias o contraseña incorrectos.", StatusCodes.Status401Unauthorized);

        var check = _hasher.VerifyHashedPassword(found, found.PasswordHash, password);
        if (check == PasswordVerificationResult.Failed)
            return (null, "Correo, alias o contraseña incorrectos.", StatusCodes.Status401Unauthorized);

        if (check == PasswordVerificationResult.SuccessRehashNeeded)
            found.PasswordHash = _hasher.HashPassword(found, password);

        var token = GenerateToken();
        var now = clock.UtcNow;
        db.UserSessions.Add(new UserSession
        {
            Token = token,
            UserId = found.Id,
            CreatedAt = now,
            ExpiresAt = now.AddDays(30)
        });

        await db.SaveChangesAsync(ct);
        var dto = await MapUserAsync(found, ct);
        return (new AuthResponseDto(token, dto), null, StatusCodes.Status200OK);
    }

    public async Task<(RegisterResponseDto? Result, string? Error, int StatusCode)> RegisterAsync(
        RegisterRequest request,
        CancellationToken ct = default)
    {
        var name = request.Name?.Trim() ?? string.Empty;
        var email = request.Email?.Trim().ToLowerInvariant() ?? string.Empty;
        var password = request.Password ?? string.Empty;
        var age = request.Age;

        if (name.Length < 2)
            return (null, "El nombre debe tener al menos 2 caracteres.", StatusCodes.Status400BadRequest);
        if (!email.Contains('@') || !email.Contains('.'))
            return (null, "Introduce un correo electrónico válido.", StatusCodes.Status400BadRequest);
        if (password.Length < 6)
            return (null, "La contraseña debe tener al menos 6 caracteres.", StatusCodes.Status400BadRequest);
        if (age is null or < 5 or > 120)
            return (null, "La edad es obligatoria y debe estar entre 5 y 120 años.", StatusCodes.Status400BadRequest);

        if (await db.Users.AsNoTracking().AnyAsync(u => u.Email == email, ct))
            return (null, "Ya existe una cuenta con ese correo electrónico.", StatusCodes.Status409Conflict);

        var rawAlias = string.IsNullOrWhiteSpace(request.Alias) ? email.Split('@')[0] : request.Alias.Trim();
        var baseAlias = new string(rawAlias.ToLowerInvariant().Where(c => char.IsLetterOrDigit(c) || c == '_' || c == '.').ToArray());
        if (string.IsNullOrWhiteSpace(baseAlias)) baseAlias = "usuario";

        var existingAliases = (await db.Users
            .AsNoTracking()
            .Where(u => u.Alias.StartsWith(baseAlias))
            .Select(u => u.Alias)
            .ToListAsync(ct))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var alias = baseAlias;
        var suffix = 1;
        while (existingAliases.Contains(alias))
            alias = $"{baseAlias}_{suffix++}";

        var now = clock.UtcNow;
        var todayLocal = SystemClock.LocalDate(now, "Europe/Madrid");
        var userId = $"user-{Guid.NewGuid():N}";

        var created = new User
        {
            Id = userId,
            Name = name,
            Alias = alias,
            Email = email,
            Age = age.Value,
            Role = UserRole.Usuario,
            Preferences = new UserPreferences
            {
                InterfaceLanguage = "es",
                Theme = ThemeMode.Sistema,
                DailyGoalXp = 50,
                TimeZoneId = "Europe/Madrid",
                DailyReminder = true,
                SoundEffects = false,
                FocusMode = true,
                ShowInRanking = true,
                DailyNewCardsLimit = 20
            },
            CreatedAt = now
        };
        created.PasswordHash = _hasher.HashPassword(created, password);

        db.Users.Add(created);
        db.UserStats.Add(new UserStats
        {
            UserId = userId,
            TotalXp = Xp.Zero,
            WeeklyXp = Xp.Zero,
            TodayXp = Xp.Zero,
            Credits = Credits.Zero,
            StreakDays = 0,
            BestStreakDays = 0,
            StreakFreezes = 0,
            LastActivityLocalDate = todayLocal,
            LastDailyXpResetDate = todayLocal
        });
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            return (null, "No se pudo completar el registro porque el correo o alias ya existe.", StatusCodes.Status409Conflict);
        }

        return (
            new RegisterResponseDto(userId, name, alias, email, age.Value, "Cuenta creada; por favor, inicie sesión."),
            null,
            StatusCodes.Status201Created);
    }

    public async Task LogoutAsync(string? token, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(token)) return;
        await db.UserSessions.Where(s => s.Token == token).ExecuteDeleteAsync(ct);
    }

    private static string GenerateToken() =>
        Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
            .Replace('+', '-')
            .Replace('/', '_')
            .TrimEnd('=');

    private async Task<AuthUserDto> MapUserAsync(User user, CancellationToken ct)
    {
        var hasPlacement = await db.PlacementAttempts
            .AsNoTracking()
            .AnyAsync(p => p.UserId == user.Id && p.SubmittedAt != null, ct);

        var lessonsCompleted = await db.UserStats
            .AsNoTracking()
            .Where(s => s.UserId == user.Id)
            .Select(s => s.TotalLessonsCompleted)
            .FirstOrDefaultAsync(ct);

        var needsPlacementChoice = !hasPlacement && lessonsCompleted == 0;
        return new AuthUserDto(user.Id, user.Name, user.Alias, user.Email, user.Age, user.Role.ToString(), needsPlacementChoice);
    }
}