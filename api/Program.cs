using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Tilde.Api.Data;
using Tilde.Api.Endpoints;
using Tilde.Api.Services;

const string CorsPolicy = "Web";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? ["http://localhost:3000"];

builder.Services.AddCors(options =>
    options.AddPolicy(CorsPolicy, policy => policy
        .WithOrigins(allowedOrigins)
        .WithMethods("GET", "POST", "PATCH", "PUT", "DELETE", "OPTIONS")
        .WithHeaders("Content-Type", "Accept", "Authorization")));

var connectionString = builder.Configuration.GetConnectionString("TildeDb")
    ?? throw new InvalidOperationException("Falta la cadena de conexión 'ConnectionStrings:TildeDb'.");

// EF Core 10 + SQL Server (un DbContext Scoped por petición HTTP).
builder.Services.AddDbContext<TildeDbContext>(options =>
    options.UseSqlServer(connectionString));

// Servicios sin estado o puros de dominio.
builder.Services.AddSingleton<IClock, SystemClock>();
builder.Services.AddSingleton<ISrsScheduler, Sm2SrsScheduler>();
builder.Services.AddSingleton<ContentGenerator>();

// Servicios de aplicación con EF Core (Scoped).
builder.Services.AddScoped<ICurrentUser, CurrentUser>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<GamificationService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<CourseService>();
builder.Services.AddScoped<StudyService>();
builder.Services.AddScoped<ActivityService>();
builder.Services.AddScoped<StoreService>();
builder.Services.AddScoped<ExamService>();
builder.Services.AddHttpClient<TranslationService>(client => client.Timeout = TimeSpan.FromSeconds(8));

var app = builder.Build();

// Migraciones e inicialización semilla (omitido en tiempo de diseño para dotnet ef).
if (!EF.IsDesignTime)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<TildeDbContext>();
    await DbInitializer.InitializeAsync(db);
}

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
        if (exception is ApiException apiEx)
        {
            await Results.Problem(
                title: apiEx.Title,
                detail: apiEx.Message,
                statusCode: apiEx.StatusCode).ExecuteAsync(context);
            return;
        }

        await Results.Problem(
            title: "Error interno del servidor",
            detail: app.Environment.IsDevelopment() ? exception?.Message : "Se produjo un error inesperado.",
            statusCode: StatusCodes.Status500InternalServerError).ExecuteAsync(context);
    });
});

app.UseCors(CorsPolicy);

app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value ?? string.Empty;

    if (!path.StartsWith("/api/v1/auth/", StringComparison.OrdinalIgnoreCase))
    {
        var token = AuthEndpoints.ExtractBearerToken(context);
        if (!string.IsNullOrWhiteSpace(token))
        {
            var authService = context.RequestServices.GetRequiredService<AuthService>();
            var userId = await authService.ResolveUserIdAsync(token, context.RequestAborted);
            if (userId is not null)
                context.RequestServices.GetRequiredService<ICurrentUser>().Set(userId);
        }

        if (!HttpMethods.IsOptions(context.Request.Method) &&
            !context.RequestServices.GetRequiredService<ICurrentUser>().IsAuthenticated &&
            IsPrivateApi(path))
        {
            await Results.Problem(
                title: "Sesión requerida",
                detail: "Inicia sesión para acceder a tus datos.",
                statusCode: StatusCodes.Status401Unauthorized).ExecuteAsync(context);
            return;
        }
    }

    await next();
});

app.MapOpenApi();
app.MapTildeEndpoints();
app.MapAuthEndpoints();

app.Run();

static bool IsPrivateApi(string path) =>
    path.StartsWith("/api/v1/me", StringComparison.OrdinalIgnoreCase) ||
    path.StartsWith("/api/v1/daily-goal", StringComparison.OrdinalIgnoreCase) ||
    path.StartsWith("/api/v1/store", StringComparison.OrdinalIgnoreCase) ||
    path.StartsWith("/api/v1/badges", StringComparison.OrdinalIgnoreCase) ||
    path.StartsWith("/api/v1/study", StringComparison.OrdinalIgnoreCase) ||
    path.StartsWith("/api/v1/exams", StringComparison.OrdinalIgnoreCase) ||
    path.StartsWith("/api/v1/decks/", StringComparison.OrdinalIgnoreCase) ||
    path.StartsWith("/api/v1/activities/attempts", StringComparison.OrdinalIgnoreCase) ||
    path.Contains("/placement", StringComparison.OrdinalIgnoreCase) ||
    path.Contains("/exam/", StringComparison.OrdinalIgnoreCase) ||
    (path.StartsWith("/api/v1/courses/", StringComparison.OrdinalIgnoreCase) &&
     (path.EndsWith("/start", StringComparison.OrdinalIgnoreCase) ||
      path.EndsWith("/unit", StringComparison.OrdinalIgnoreCase) ||
      path.EndsWith("/units", StringComparison.OrdinalIgnoreCase) ||
      path.EndsWith("/daily-challenge", StringComparison.OrdinalIgnoreCase) ||
      path.EndsWith("/daily-challenge/submit", StringComparison.OrdinalIgnoreCase) ||
      path.EndsWith("/ranking", StringComparison.OrdinalIgnoreCase)));