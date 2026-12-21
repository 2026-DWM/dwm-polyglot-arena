using Tilde.Api.Domain;

namespace Tilde.Api.Services;

/// <summary>
/// Resultado de aplicar una valoración de repaso al progreso SRS de una tarjeta.
/// </summary>
public sealed record SrsUpdateResult(
    SrsState NewState,
    double NewEaseFactor,
    int PreviousIntervalDays,
    int NewIntervalDays,
    int NewRepetitions,
    int NewLapses,
    DateTimeOffset NextDueAt,
    bool WasCorrect);

/// <summary>
/// Interfaz sustituible del algoritmo de repetición espaciada (D-05, FLC-R03).
/// </summary>
public interface ISrsScheduler
{
    SrsUpdateResult Schedule(CardProgress current, ReviewRating rating, DateTimeOffset nowUtc);
}
