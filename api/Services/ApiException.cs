namespace Tilde.Api.Services;

/// <summary>Excepción controlada de aplicación para mapear errores uniformes (ProblemDetails).</summary>
public sealed class ApiException(int statusCode, string title, string detail) : Exception(detail)
{
    public int StatusCode { get; } = statusCode;
    public string Title { get; } = title;

    public static ApiException NotFound(string detail) => new(404, "No encontrado", detail);
    public static ApiException BadRequest(string detail) => new(400, "Solicitud no válida", detail);
    public static ApiException Conflict(string detail) => new(409, "Conflicto de estado", detail);
}
