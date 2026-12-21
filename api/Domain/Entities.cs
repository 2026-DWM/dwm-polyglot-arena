namespace Tilde.Api.Domain;

/// <summary>
/// Puntos de experiencia (D-17). Tipo fuerte distinto de <see cref="Credits"/> para evitar mezclas.
/// </summary>
public readonly record struct Xp(int Value)
{
    public static Xp Zero => new(0);
    public static Xp operator +(Xp a, Xp b) => new(a.Value + b.Value);
    public static Xp operator -(Xp a, Xp b) => new(Math.Max(0, a.Value - b.Value));
    public override string ToString() => $"{Value} XP";
}

/// <summary>
/// Créditos: moneda virtual del usuario (D-17, GAM-R12). No es intercambiable con <see cref="Xp"/>.
/// </summary>
public readonly record struct Credits(int Value)
{
    public static Credits Zero => new(0);
    public static Credits operator +(Credits a, Credits b) => new(a.Value + b.Value);
    public static Credits operator -(Credits a, Credits b) => new(a.Value - b.Value);
    public override string ToString() => $"{Value} créditos";
}

public sealed class UserPreferences
{
    public string InterfaceLanguage { get; set; } = "es";
    public ThemeMode Theme { get; set; } = ThemeMode.Sistema;
    public int DailyGoalXp { get; set; } = 50;
    public string TimeZoneId { get; set; } = "Europe/Madrid";
    public bool DailyReminder { get; set; } = true;
    public bool SoundEffects { get; set; } = false;
    public bool FocusMode { get; set; } = true;
    public bool ShowInRanking { get; set; } = true;
    public int DailyNewCardsLimit { get; set; } = 20;
}

public sealed class User
{
    public required string Id { get; init; }
    public required string Name { get; set; }
    public required string Alias { get; set; }
    public required string Email { get; init; }
    public int Age { get; set; }
    public UserRole Role { get; set; } = UserRole.Usuario;
    public UserPreferences Preferences { get; init; } = new();
    public string? PasswordHash { get; set; }
    public DateTimeOffset CreatedAt { get; init; }
}

public sealed class UserStats
{
    public required string UserId { get; init; }
    public Xp TotalXp { get; set; } = Xp.Zero;
    public Xp WeeklyXp { get; set; } = Xp.Zero;
    public Xp TodayXp { get; set; } = Xp.Zero;
    public Credits Credits { get; set; } = Credits.Zero;
    public int StreakDays { get; set; }
    public int BestStreakDays { get; set; }
    public int StreakFreezes { get; set; }
    public DateOnly? LastActivityLocalDate { get; set; }
    public DateOnly? LastDailyXpResetDate { get; set; }
    public int TotalLessonsCompleted { get; set; }
    public int TotalReviews { get; set; }
    public int CorrectReviews { get; set; }
    public int TotalMinutesStudied { get; set; }
    public List<string> OwnedStoreItemIds { get; init; } = [];
}

/// <summary>Idioma como dato (IDI-R01, IDI-R02, IDI-R03).</summary>
public sealed class Language
{
    public required string Code { get; init; }
    public required string Name { get; init; }
    public required string Badge { get; init; }
    public required string ScriptName { get; init; }
    public required ScriptDirection Direction { get; init; }
    public bool SupportsHandwriting { get; init; }
    public string? AuxiliaryReadingLabel { get; init; }
    public string? SpeechLangTag { get; init; }
    public List<ActivityType> ApplicableActivities { get; init; } = [];
}

public sealed class Course
{
    public required string Id { get; init; }
    public required string LanguageCode { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    /// <summary>Etiqueta descriptiva («Principiante», «Intermedio»). Prohibido usar A1–C2 (CUR-R01).</summary>
    public required string DescriptiveLevel { get; init; }
    public required string AuthorUserId { get; init; }
    public CourseStatus Status { get; init; } = CourseStatus.Publicado;
    public List<Unit> Units { get; init; } = [];
}

public sealed class Unit
{
    public required string Id { get; init; }
    public required string CourseId { get; init; }
    public required int Number { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public int ExamTimeLimitSeconds { get; init; } = 300;
    public int ExamPassPercent { get; init; } = 70;
    public List<Lesson> Lessons { get; init; } = [];
}

public sealed class Lesson
{
    public required string Id { get; init; }
    public required string UnitId { get; init; }
    public required int Order { get; init; }
    public required string Title { get; init; }
    public required string TopicLower { get; init; }
    public required int EstimatedMinutes { get; init; }
    public required bool IsMilestone { get; init; }
    public List<string> CardIds { get; init; } = [];
}

public sealed class Deck
{
    public required string Id { get; init; }
    public required string LanguageCode { get; init; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required string AuthorUserId { get; init; }
    public DeckVisibility Visibility { get; set; } = DeckVisibility.Publico;
    public ContentOrigin Origin { get; init; } = ContentOrigin.Oficial;
    public string? ClonedFromDeckId { get; init; }
    public List<string> Tags { get; init; } = [];
    public string? PasswordHash { get; set; }
    public DateTimeOffset CreatedAt { get; init; }
}

public sealed class Card
{
    public required string Id { get; init; }
    public required string DeckId { get; init; }
    public required string LanguageCode { get; init; }
    public required string Front { get; init; }
    public required string Back { get; init; }
    public string? AuxiliaryReading { get; init; }
    public string? ExampleSentence { get; init; }
    public string? ExampleTranslation { get; init; }
    public string? Notes { get; init; }
    public CardType Type { get; init; } = CardType.Vocabulario;
    public List<string> Tags { get; init; } = [];
    /// <summary>Pistas de orden de trazo para escrituras con lienzo (IDI-R02, ACT-R04).</summary>
    public List<string> StrokeHints { get; init; } = [];
}

public sealed class Enrollment
{
    public required string UserId { get; init; }
    public required string CourseId { get; init; }
    public required string LanguageCode { get; init; }
    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.EnCurso;
    public int CurrentUnitNumber { get; set; } = 1;
    public DateTimeOffset StartedAt { get; init; }
    public DateTimeOffset? CompletedAt { get; set; }
}

/// <summary>Estado SRS por usuario y tarjeta (FLC-R01..FLC-R06, MOD-R01).</summary>
public sealed class CardProgress
{
    public required string UserId { get; init; }
    public required string CardId { get; init; }
    public SrsState State { get; set; } = SrsState.Nueva;
    public double EaseFactor { get; set; } = 2.5;
    public int IntervalDays { get; set; }
    public int Repetitions { get; set; }
    public int Lapses { get; set; }
    public int WeakActivityErrors { get; set; }
    public bool IsWeak => WeakActivityErrors >= 2 || Lapses >= 2;
    public DateTimeOffset DueAt { get; set; }
    public DateTimeOffset? LastReviewedAt { get; set; }
}

public sealed class LessonProgress
{
    public required string UserId { get; init; }
    public required string LessonId { get; init; }
    public bool Completed { get; set; }
    public int BestScorePercent { get; set; }
    public int ActivitiesCompleted { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
}

/// <summary>Registro inmutable de cada repaso (FLC-R09, MOD-R02).</summary>
public sealed record ReviewLog(
    string Id,
    string UserId,
    string CardId,
    string LessonId,
    ReviewRating Rating,
    bool WasCorrect,
    int ResponseTimeMs,
    int PreviousIntervalDays,
    int NewIntervalDays,
    DateTimeOffset ReviewedAt);

public sealed record ActivityAttempt(
    string Id,
    string UserId,
    string LanguageCode,
    string? LessonId,
    ActivityType ActivityType,
    int CorrectCount,
    int ErrorCount,
    int DurationSeconds,
    int ScorePercent,
    Xp AwardedXp,
    DateTimeOffset CompletedAt);

public sealed class ExamQuestion
{
    public required string Id { get; init; }
    public required string CardId { get; init; }
    public required string Prompt { get; init; }
    public string? AuxiliaryReading { get; init; }
    public required List<string> Options { get; init; }
    public required int CorrectOptionIndex { get; init; }
}

public sealed class ExamAttempt
{
    public required string Id { get; init; }
    public required string UserId { get; init; }
    public required string CourseId { get; init; }
    public required string LanguageCode { get; init; }
    public required int UnitNumber { get; init; }
    public required int TimeLimitSeconds { get; init; }
    public required int PassPercent { get; init; }
    public required List<ExamQuestion> Questions { get; init; }
    public required DateTimeOffset StartedAt { get; init; }
    public required DateTimeOffset ExpiresAt { get; init; }
    public DateTimeOffset? SubmittedAt { get; set; }
    public ExamOutcome Outcome { get; set; } = ExamOutcome.EnCurso;
    public int ScorePercent { get; set; }
    public int CorrectCount { get; set; }
    public Xp AwardedXp { get; set; } = Xp.Zero;
    public List<string> WeakCardIds { get; set; } = [];
}

public sealed class PlacementQuestion
{
    public required string Id { get; init; }
    public required string CardId { get; init; }
    public required int UnitNumber { get; init; }
    public required string Prompt { get; init; }
    public string? AuxiliaryReading { get; init; }
    public required List<string> Options { get; init; }
    public required int CorrectOptionIndex { get; init; }
}

public sealed class PlacementAttempt
{
    public required string Id { get; init; }
    public required string UserId { get; init; }
    public required string CourseId { get; init; }
    public required string LanguageCode { get; init; }
    public required List<PlacementQuestion> Questions { get; init; }
    public required DateTimeOffset StartedAt { get; init; }
    public DateTimeOffset? SubmittedAt { get; set; }
    public int RecommendedUnitNumber { get; set; } = 1;
    public string RecommendedLevel { get; set; } = "Principiante";
    public int ScorePercent { get; set; }
}

public sealed class DailyChallengeRecord
{
    public required string Id { get; init; }
    public required string LanguageCode { get; init; }
    public required DateOnly Date { get; init; }
    public required string Title { get; init; }
    public required int Minutes { get; init; }
    public required Xp RewardXp { get; init; }
    public required string Prompt { get; init; }
    public required List<string> Tokens { get; init; }
    public required List<string> ExpectedOrder { get; init; }
    public required string Translation { get; init; }
    public HashSet<string> CompletedByUserIds { get; init; } = [];
}

public sealed class StoreItem
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required StoreItemKind Kind { get; init; }
    public required Credits PriceCredits { get; init; }
    public required string Icon { get; init; }
    public bool Consumable { get; init; }
}

/// <summary>Medalla definida como datos, sin jerarquía de metal (D-02, MOD-R04, GAM-R15, GAM-R16).</summary>
public sealed class Badge
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required string Icon { get; init; }
    public required string ConditionKey { get; init; }
    public required int Threshold { get; init; }
    public Credits RewardCredits { get; init; } = Credits.Zero;
}

public sealed record UserBadge(
    string UserId,
    string BadgeId,
    DateTimeOffset AwardedAt);

public sealed record DomainEvent(
    string Id,
    string UserId,
    DomainEventType Type,
    string? LanguageCode,
    string? ReferenceId,
    Xp XpDelta,
    Credits CreditsDelta,
    DateTimeOffset OccurredAt,
    string Description);
