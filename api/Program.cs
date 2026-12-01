// Tilde API — esqueleto v0: solo /health y OpenAPI. Sin base de datos ni autenticación.
const string CorsPolicy = "Web";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

// CORS explícito: solo el origen del frontend en desarrollo.
builder.Services.AddCors(options =>
    options.AddPolicy(CorsPolicy, policy => policy
        .WithOrigins("http://localhost:3000")
        .WithMethods("GET")
        .WithHeaders("Content-Type", "Accept")));

var app = builder.Build();

app.UseCors(CorsPolicy);

// Contrato OpenAPI publicado en /openapi/v1.json (base del cliente generado para /web).
app.MapOpenApi();

app.MapGet("/health", () => TypedResults.Ok(new HealthResponse("ok")))
    .WithName("GetHealth")
    .WithSummary("Comprueba que la API está en marcha.");

app.Run();

internal sealed record HealthResponse(string Status);
