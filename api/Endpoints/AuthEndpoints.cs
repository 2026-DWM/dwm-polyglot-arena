using Tilde.Api.Services;

namespace Tilde.Api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/v1/auth").WithTags("Autenticación");

        group.MapGet("/session", async (HttpContext ctx, AuthService auth, CancellationToken ct) =>
                TypedResults.Ok(await auth.GetSessionAsync(ExtractBearerToken(ctx), ct)))
            .WithName("GetAuthSession")
            .WithSummary("Crea una cuenta nueva con edad obligatoria sin iniciar sesión automáticamente.");

        group.MapPost("/login", async (LoginRequest request, AuthService auth, CancellationToken ct) =>
            {
                var (result, error, status) = await auth.LoginAsync(request, ct);
                return error is not null
                    ? Results.Problem(title: "Error de acceso", detail: error, statusCode: status)
                    : Results.Ok(result);
            })
            .WithName("Login")
            .WithSummary("Crea una cuenta nueva con edad obligatoria sin iniciar sesión automáticamente.");

        group.MapPost("/register", async (RegisterRequest request, AuthService auth, CancellationToken ct) =>
            {
                var (result, error, status) = await auth.RegisterAsync(request, ct);
                return error is not null
                    ? Results.Problem(title: "Error de registro", detail: error, statusCode: status)
                    : Results.Created("/api/v1/auth/login", result);
            })
            .WithName("Register")
            .WithSummary("Crea una cuenta nueva con edad obligatoria sin iniciar sesión automáticamente.");

        group.MapPost("/logout", async (HttpContext ctx, AuthService auth, CancellationToken ct) =>
            {
                await auth.LogoutAsync(ExtractBearerToken(ctx), ct);
                return TypedResults.Ok(new { ok = true });
            })
            .WithName("Logout")
            .WithSummary("Crea una cuenta nueva con edad obligatoria sin iniciar sesión automáticamente.");
    }

    public static string? ExtractBearerToken(HttpContext ctx)
    {
        var header = ctx.Request.Headers.Authorization.ToString();
        if (header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            return header["Bearer ".Length..].Trim();
        return null;
    }
}