using Tilde.Api.Domain;

namespace Tilde.Api.Services;

/// <summary>
/// Implementación SM-2 simplificada (D-05, FLC-R01..FLC-R04).
/// </summary>
public sealed class Sm2SrsScheduler : ISrsScheduler
{
    /// <summary>Umbral configurable de días sin fallos recientes para considerar una tarjeta dominada (FLC-R04).</summary>
    public const int MasteredIntervalThresholdDays = 21;
    private const double MinEaseFactor = 1.3;

    public SrsUpdateResult Schedule(CardProgress current, ReviewRating rating, DateTimeOffset nowUtc)
    {
        var prevInterval = current.IntervalDays;
        var ease = current.EaseFactor <= 0 ? 2.5 : current.EaseFactor;
        var reps = current.Repetitions;
        var lapses = current.Lapses;

        int nextInterval;
        bool wasCorrect;
        DateTimeOffset nextDue;
        SrsState nextState;

        switch (rating)
        {
            case ReviewRating.OtraVez:
                wasCorrect = false;
                reps = 0;
                lapses += 1;
                nextInterval = 0;
                ease = Math.Max(MinEaseFactor, Math.Round(ease - 0.2, 2));
                nextDue = nowUtc.AddMinutes(10);
                nextState = SrsState.EnAprendizaje;
                break;

            case ReviewRating.Dificil:
                wasCorrect = true;
                reps = Math.Max(1, reps);
                nextInterval = prevInterval <= 0 ? 1 : Math.Max(1, (int)Math.Round(prevInterval * 1.2));
                ease = Math.Max(MinEaseFactor, Math.Round(ease - 0.15, 2));
                nextDue = nowUtc.AddDays(nextInterval);
                nextState = nextInterval >= MasteredIntervalThresholdDays ? SrsState.Dominada : SrsState.EnRepaso;
                break;

            case ReviewRating.Bien:
                wasCorrect = true;
                reps += 1;
                nextInterval = reps switch
                {
                    1 => 1,
                    2 => 6,
                    _ => Math.Max(1, (int)Math.Round(Math.Max(1, prevInterval) * ease))
                };
                nextDue = nowUtc.AddDays(nextInterval);
                nextState = nextInterval >= MasteredIntervalThresholdDays ? SrsState.Dominada : SrsState.EnRepaso;
                break;

            case ReviewRating.Facil:
                wasCorrect = true;
                reps += 1;
                ease = Math.Round(ease + 0.15, 2);
                nextInterval = reps switch
                {
                    1 => 4,
                    2 => 10,
                    _ => Math.Max(4, (int)Math.Round(Math.Max(1, prevInterval) * ease * 1.3))
                };
                nextDue = nowUtc.AddDays(nextInterval);
                nextState = nextInterval >= MasteredIntervalThresholdDays ? SrsState.Dominada : SrsState.EnRepaso;
                break;

            default:
                throw new ArgumentOutOfRangeException(nameof(rating), rating, "Valoración SRS no soportada.");
        }

        return new SrsUpdateResult(
            nextState,
            ease,
            prevInterval,
            nextInterval,
            reps,
            lapses,
            nextDue,
            wasCorrect);
    }
}
