using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Tilde.Api.Domain;

namespace Tilde.Api.Data;

/// <summary>Contexto principal de Entity Framework Core para SQL Server.</summary>
public sealed class TildeDbContext(DbContextOptions<TildeDbContext> options) : DbContext(options)
{
    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public DbSet<User> Users => Set<User>();
    public DbSet<UserStats> UserStats => Set<UserStats>();
    public DbSet<UserSession> UserSessions => Set<UserSession>();
    public DbSet<Language> Languages => Set<Language>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Unit> Units => Set<Unit>();
    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<Deck> Decks => Set<Deck>();
    public DbSet<Card> Cards => Set<Card>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<CardProgress> CardProgresses => Set<CardProgress>();
    public DbSet<LessonProgress> LessonProgresses => Set<LessonProgress>();
    public DbSet<ReviewLog> ReviewLogs => Set<ReviewLog>();
    public DbSet<ActivityAttempt> ActivityAttempts => Set<ActivityAttempt>();
    public DbSet<ExamAttempt> ExamAttempts => Set<ExamAttempt>();
    public DbSet<PlacementAttempt> PlacementAttempts => Set<PlacementAttempt>();
    public DbSet<DailyChallengeRecord> DailyChallenges => Set<DailyChallengeRecord>();
    public DbSet<StoreItem> StoreItems => Set<StoreItem>();
    public DbSet<Badge> Badges => Set<Badge>();
    public DbSet<UserBadge> UserBadges => Set<UserBadge>();
    public DbSet<DomainEvent> DomainEvents => Set<DomainEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var xpConv = new ValueConverter<Xp, int>(v => v.Value, v => new Xp(v));
        var creditsConv = new ValueConverter<Credits, int>(v => v.Value, v => new Credits(v));
        var strListConv = StringListConverter();
        var strListComp = StringListComparer();
        var strSetConv = StringSetConverter();
        var strSetComp = StringSetComparer();
        var actListConv = ActivityListConverter();
        var actListComp = ActivityListComparer();

        modelBuilder.Entity<User>(b =>
        {
            b.ToTable("Users");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).HasMaxLength(128);
            b.Property(x => x.Name).HasMaxLength(120);
            b.Property(x => x.Alias).HasMaxLength(80);
            b.Property(x => x.Email).HasMaxLength(256);
            b.Property(x => x.Age).IsRequired();
            b.ToTable(t => t.HasCheckConstraint("CK_Users_Age_Range", "[Age] >= 5 AND [Age] <= 120"));
            b.HasIndex(x => x.Email).IsUnique();
            b.HasIndex(x => x.Alias).IsUnique();
            b.Property(x => x.Role).HasConversion<string>().HasMaxLength(32);
            b.Property(x => x.PasswordHash).HasMaxLength(512);

            b.OwnsOne(x => x.Preferences, p =>
            {
                p.Property(y => y.InterfaceLanguage).HasMaxLength(16);
                p.Property(y => y.Theme).HasConversion<string>().HasMaxLength(24);
                p.Property(y => y.TimeZoneId).HasMaxLength(64);
            });
        });

        modelBuilder.Entity<UserStats>(b =>
        {
            b.ToTable("UserStats");
            b.HasKey(x => x.UserId);
            b.Property(x => x.UserId).HasMaxLength(128);
            b.Property(x => x.TotalXp).HasConversion(xpConv);
            b.Property(x => x.WeeklyXp).HasConversion(xpConv);
            b.Property(x => x.TodayXp).HasConversion(xpConv);
            b.Property(x => x.Credits).HasConversion(creditsConv);
            b.Property(x => x.OwnedStoreItemIds).HasConversion(strListConv, strListComp);
            b.HasOne<User>()
                .WithOne()
                .HasForeignKey<UserStats>(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<UserSession>(b =>
        {
            b.ToTable("UserSessions");
            b.HasKey(x => x.Token);
            b.Property(x => x.Token).HasMaxLength(128);
            b.Property(x => x.UserId).HasMaxLength(128);
            b.HasIndex(x => x.UserId);
            b.HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Language>(b =>
        {
            b.ToTable("Languages");
            b.HasKey(x => x.Code);
            b.Property(x => x.Code).HasMaxLength(16);
            b.Property(x => x.Name).HasMaxLength(80);
            b.Property(x => x.Badge).HasMaxLength(16);
            b.Property(x => x.ScriptName).HasMaxLength(80);
            b.Property(x => x.Direction).HasConversion<string>().HasMaxLength(16);
            b.Property(x => x.AuxiliaryReadingLabel).HasMaxLength(80);
            b.Property(x => x.SpeechLangTag).HasMaxLength(32);
            b.Property(x => x.ApplicableActivities).HasConversion(actListConv, actListComp);
        });

        modelBuilder.Entity<Course>(b =>
        {
            b.ToTable("Courses");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).HasMaxLength(128);
            b.Property(x => x.LanguageCode).HasMaxLength(16);
            b.Property(x => x.Title).HasMaxLength(160);
            b.Property(x => x.DescriptiveLevel).HasMaxLength(64);
            b.Property(x => x.AuthorUserId).HasMaxLength(128);
            b.Property(x => x.Status).HasConversion<string>().HasMaxLength(32);
            b.HasOne<Language>()
                .WithMany()
                .HasForeignKey(x => x.LanguageCode)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasMany(x => x.Units)
                .WithOne()
                .HasForeignKey(u => u.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Unit>(b =>
        {
            b.ToTable("Units");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).HasMaxLength(128);
            b.Property(x => x.CourseId).HasMaxLength(128);
            b.Property(x => x.Title).HasMaxLength(160);
            b.HasIndex(x => new { x.CourseId, x.Number }).IsUnique();
            b.HasMany(x => x.Lessons)
                .WithOne()
                .HasForeignKey(l => l.UnitId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Lesson>(b =>
        {
            b.ToTable("Lessons");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).HasMaxLength(128);
            b.Property(x => x.UnitId).HasMaxLength(128);
            b.Property(x => x.Title).HasMaxLength(160);
            b.Property(x => x.TopicLower).HasMaxLength(160);
            b.Property(x => x.CardIds).HasConversion(strListConv, strListComp);
        });

        modelBuilder.Entity<Deck>(b =>
        {
            b.ToTable("Decks");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).HasMaxLength(128);
            b.Property(x => x.LanguageCode).HasMaxLength(16);
            b.Property(x => x.Title).HasMaxLength(160);
            b.Property(x => x.AuthorUserId).HasMaxLength(128);
            b.Property(x => x.Visibility).HasConversion<string>().HasMaxLength(32);
            b.Property(x => x.Origin).HasConversion<string>().HasMaxLength(32);
            b.Property(x => x.ClonedFromDeckId).HasMaxLength(128);
            b.Property(x => x.PasswordHash).HasMaxLength(512);
            b.Property(x => x.Tags).HasConversion(strListConv, strListComp);
            b.HasOne<Language>()
                .WithMany()
                .HasForeignKey(x => x.LanguageCode)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Card>(b =>
        {
            b.ToTable("Cards");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).HasMaxLength(128);
            b.Property(x => x.DeckId).HasMaxLength(128);
            b.Property(x => x.LanguageCode).HasMaxLength(16);
            b.Property(x => x.Front).HasMaxLength(1000);
            b.Property(x => x.Back).HasMaxLength(1000);
            b.Property(x => x.AuxiliaryReading).HasMaxLength(256);
            b.Property(x => x.Type).HasConversion<string>().HasMaxLength(32);
            b.Property(x => x.Tags).HasConversion(strListConv, strListComp);
            b.Property(x => x.StrokeHints).HasConversion(strListConv, strListComp);
            b.HasOne<Deck>()
                .WithMany()
                .HasForeignKey(x => x.DeckId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne<Language>()
                .WithMany()
                .HasForeignKey(x => x.LanguageCode)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Enrollment>(b =>
        {
            b.ToTable("Enrollments");
            b.HasKey(x => new { x.UserId, x.CourseId });
            b.Property(x => x.UserId).HasMaxLength(128);
            b.Property(x => x.CourseId).HasMaxLength(128);
            b.Property(x => x.LanguageCode).HasMaxLength(16);
            b.Property(x => x.Status).HasConversion<string>().HasMaxLength(32);
            b.HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne<Course>()
                .WithMany()
                .HasForeignKey(x => x.CourseId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CardProgress>(b =>
        {
            b.ToTable("CardProgresses");
            b.HasKey(x => new { x.UserId, x.CardId });
            b.Ignore(x => x.IsWeak);
            b.Property(x => x.UserId).HasMaxLength(128);
            b.Property(x => x.CardId).HasMaxLength(128);
            b.Property(x => x.State).HasConversion<string>().HasMaxLength(32);
            b.HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne<Card>()
                .WithMany()
                .HasForeignKey(x => x.CardId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<LessonProgress>(b =>
        {
            b.ToTable("LessonProgresses");
            b.HasKey(x => new { x.UserId, x.LessonId });
            b.Property(x => x.UserId).HasMaxLength(128);
            b.Property(x => x.LessonId).HasMaxLength(128);
            b.HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne<Lesson>()
                .WithMany()
                .HasForeignKey(x => x.LessonId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ReviewLog>(b =>
        {
            b.ToTable("ReviewLogs");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).HasMaxLength(128);
            b.Property(x => x.UserId).HasMaxLength(128);
            b.Property(x => x.CardId).HasMaxLength(128);
            b.Property(x => x.LessonId).HasMaxLength(128);
            b.Property(x => x.Rating).HasConversion<string>().HasMaxLength(32);
            b.HasIndex(x => new { x.UserId, x.ReviewedAt });
        });

        modelBuilder.Entity<ActivityAttempt>(b =>
        {
            b.ToTable("ActivityAttempts");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).HasMaxLength(128);
            b.Property(x => x.UserId).HasMaxLength(128);
            b.Property(x => x.LanguageCode).HasMaxLength(16);
            b.Property(x => x.LessonId).HasMaxLength(128);
            b.Property(x => x.ActivityType).HasConversion<string>().HasMaxLength(48);
            b.Property(x => x.AwardedXp).HasConversion(xpConv);
            b.HasIndex(x => new { x.UserId, x.CompletedAt });
        });

        modelBuilder.Entity<ExamAttempt>(b =>
        {
            b.ToTable("ExamAttempts");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).HasMaxLength(128);
            b.Property(x => x.UserId).HasMaxLength(128);
            b.Property(x => x.CourseId).HasMaxLength(128);
            b.Property(x => x.LanguageCode).HasMaxLength(16);
            b.Property(x => x.Outcome).HasConversion<string>().HasMaxLength(32);
            b.Property(x => x.AwardedXp).HasConversion(xpConv);
            b.Property(x => x.WeakCardIds).HasConversion(strListConv, strListComp);
            b.HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            b.OwnsMany(x => x.Questions, q =>
            {
                q.ToTable("ExamQuestions");
                q.WithOwner().HasForeignKey("ExamAttemptId");
                q.Property<string>("ExamAttemptId").HasMaxLength(128);
                q.Property(y => y.Id).HasMaxLength(128);
                q.Property(y => y.CardId).HasMaxLength(128);
                q.Property(y => y.AuxiliaryReading).HasMaxLength(256);
                q.Property(y => y.Options).HasConversion(strListConv, strListComp);
                q.HasKey("ExamAttemptId", nameof(ExamQuestion.Id));
            });
        });

        modelBuilder.Entity<PlacementAttempt>(b =>
        {
            b.ToTable("PlacementAttempts");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).HasMaxLength(128);
            b.Property(x => x.UserId).HasMaxLength(128);
            b.Property(x => x.CourseId).HasMaxLength(128);
            b.Property(x => x.LanguageCode).HasMaxLength(16);
            b.Property(x => x.RecommendedLevel).HasMaxLength(64);
            b.HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            b.OwnsMany(x => x.Questions, q =>
            {
                q.ToTable("PlacementQuestions");
                q.WithOwner().HasForeignKey("PlacementAttemptId");
                q.Property<string>("PlacementAttemptId").HasMaxLength(128);
                q.Property(y => y.Id).HasMaxLength(128);
                q.Property(y => y.CardId).HasMaxLength(128);
                q.Property(y => y.AuxiliaryReading).HasMaxLength(256);
                q.Property(y => y.Options).HasConversion(strListConv, strListComp);
                q.HasKey("PlacementAttemptId", nameof(PlacementQuestion.Id));
            });
        });

        modelBuilder.Entity<DailyChallengeRecord>(b =>
        {
            b.ToTable("DailyChallenges");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).HasMaxLength(128);
            b.Property(x => x.LanguageCode).HasMaxLength(16);
            b.Property(x => x.Title).HasMaxLength(160);
            b.Property(x => x.RewardXp).HasConversion(xpConv);
            b.Property(x => x.Tokens).HasConversion(strListConv, strListComp);
            b.Property(x => x.ExpectedOrder).HasConversion(strListConv, strListComp);
            b.Property(x => x.CompletedByUserIds).HasConversion(strSetConv, strSetComp);
            b.HasIndex(x => new { x.LanguageCode, x.Date });
        });

        modelBuilder.Entity<StoreItem>(b =>
        {
            b.ToTable("StoreItems");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).HasMaxLength(128);
            b.Property(x => x.Name).HasMaxLength(120);
            b.Property(x => x.Icon).HasMaxLength(64);
            b.Property(x => x.Kind).HasConversion<string>().HasMaxLength(32);
            b.Property(x => x.PriceCredits).HasConversion(creditsConv);
        });

        modelBuilder.Entity<Badge>(b =>
        {
            b.ToTable("Badges");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).HasMaxLength(128);
            b.Property(x => x.Name).HasMaxLength(120);
            b.Property(x => x.Icon).HasMaxLength(64);
            b.Property(x => x.ConditionKey).HasMaxLength(80);
            b.Property(x => x.RewardCredits).HasConversion(creditsConv);
        });

        modelBuilder.Entity<UserBadge>(b =>
        {
            b.ToTable("UserBadges");
            b.HasKey(x => new { x.UserId, x.BadgeId });
            b.Property(x => x.UserId).HasMaxLength(128);
            b.Property(x => x.BadgeId).HasMaxLength(128);
            b.HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne<Badge>()
                .WithMany()
                .HasForeignKey(x => x.BadgeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DomainEvent>(b =>
        {
            b.ToTable("DomainEvents");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).HasMaxLength(128);
            b.Property(x => x.UserId).HasMaxLength(128);
            b.Property(x => x.LanguageCode).HasMaxLength(16);
            b.Property(x => x.ReferenceId).HasMaxLength(128);
            b.Property(x => x.Type).HasConversion<string>().HasMaxLength(48);
            b.Property(x => x.XpDelta).HasConversion(xpConv);
            b.Property(x => x.CreditsDelta).HasConversion(creditsConv);
            b.HasIndex(x => new { x.UserId, x.OccurredAt });
        });
    }

    private static ValueConverter<List<string>, string> StringListConverter() =>
        new(
            v => JsonSerializer.Serialize(v, JsonOpts),
            v => string.IsNullOrWhiteSpace(v)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(v, JsonOpts) ?? new List<string>());

    private static ValueComparer<List<string>> StringListComparer() =>
        new(
            (a, b) => (a == null && b == null) || (a != null && b != null && a.SequenceEqual(b)),
            v => v == null ? 0 : v.Aggregate(0, (h, item) => HashCode.Combine(h, item == null ? 0 : item.GetHashCode(StringComparison.Ordinal))),
            v => v == null ? new List<string>() : v.ToList());

    private static ValueConverter<HashSet<string>, string> StringSetConverter() =>
        new(
            v => JsonSerializer.Serialize(v, JsonOpts),
            v => string.IsNullOrWhiteSpace(v)
                ? new HashSet<string>(StringComparer.Ordinal)
                : new HashSet<string>(
                    JsonSerializer.Deserialize<List<string>>(v, JsonOpts) ?? new List<string>(),
                    StringComparer.Ordinal));

    private static ValueComparer<HashSet<string>> StringSetComparer() =>
        new(
            (a, b) => (a == null && b == null) || (a != null && b != null && a.SetEquals(b)),
            v => v == null ? 0 : v.OrderBy(x => x, StringComparer.Ordinal).Aggregate(0, (h, item) => HashCode.Combine(h, item.GetHashCode(StringComparison.Ordinal))),
            v => v == null ? new HashSet<string>(StringComparer.Ordinal) : v.ToHashSet(StringComparer.Ordinal));

    private static ValueConverter<List<ActivityType>, string> ActivityListConverter() =>
        new(
            v => JsonSerializer.Serialize(v, JsonOpts),
            v => string.IsNullOrWhiteSpace(v)
                ? new List<ActivityType>()
                : JsonSerializer.Deserialize<List<ActivityType>>(v, JsonOpts) ?? new List<ActivityType>());

    private static ValueComparer<List<ActivityType>> ActivityListComparer() =>
        new(
            (a, b) => (a == null && b == null) || (a != null && b != null && a.SequenceEqual(b)),
            v => v == null ? 0 : v.Aggregate(0, (h, item) => HashCode.Combine(h, item.GetHashCode())),
            v => v == null ? new List<ActivityType>() : v.ToList());
}