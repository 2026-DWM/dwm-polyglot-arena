namespace Tilde.Api.Domain;

/// <summary>Sesión persistente de autenticación (token Bearer).</summary>
public sealed class UserSession
{
    public required string Token { get; init; }
    public required string UserId { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset? ExpiresAt { get; set; }
}