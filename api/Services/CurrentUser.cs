namespace Tilde.Api.Services;

/// <summary>Identidad del usuario autenticado en la petición HTTP actual (Scoped).</summary>
public interface ICurrentUser
{
    string? UserId { get; }
    bool IsAuthenticated { get; }
    string RequiredUserId { get; }
    void Set(string? userId);
}

public sealed class CurrentUser : ICurrentUser
{
    public string? UserId { get; private set; }
    public bool IsAuthenticated => !string.IsNullOrEmpty(UserId);

    public string RequiredUserId =>
        UserId ?? throw new ApiException(
            StatusCodes.Status401Unauthorized,
            "Sesión requerida",
            "Inicia sesión para acceder a tus datos.");

    public void Set(string? userId) => UserId = userId;
}