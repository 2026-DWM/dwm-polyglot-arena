using Tilde.Api.Domain;

namespace Tilde.Api.Data;

/// <summary>Contenedor temporal en memoria usado únicamente por los datos semilla al inicializar la BD.</summary>
public sealed class SeedDataBuffer
{
    public List<User> Users { get; } = [];
    public Dictionary<string, UserStats> Stats { get; } = [];
    public List<Language> Languages { get; } = [];
    public List<Course> Courses { get; } = [];
    public List<Deck> Decks { get; } = [];
    public List<Card> Cards { get; } = [];
    public List<Enrollment> Enrollments { get; } = [];
    public List<CardProgress> CardProgresses { get; } = [];
    public List<LessonProgress> LessonProgresses { get; } = [];
    public List<ReviewLog> ReviewLogs { get; } = [];
    public List<ActivityAttempt> ActivityAttempts { get; } = [];
    public List<ExamAttempt> ExamAttempts { get; } = [];
    public List<PlacementAttempt> PlacementAttempts { get; } = [];
    public List<DailyChallengeRecord> DailyChallenges { get; } = [];
    public List<StoreItem> StoreItems { get; } = [];
    public List<Badge> Badges { get; } = [];
    public List<UserBadge> UserBadges { get; } = [];
    public List<DomainEvent> Events { get; } = [];
}