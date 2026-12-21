using Tilde.Api.Domain;

namespace Tilde.Api.Contracts;

public sealed record HealthResponse(string Status);

public sealed record LanguageDto(
    string Code,
    string Name,
    string Badge,
    string ScriptName,
    string Direction,
    bool SupportsHandwriting,
    string? AuxiliaryReadingLabel,
    string? SpeechLangTag,
    IReadOnlyList<string> ApplicableActivities);

/// <summary>Resumen de usuario compatible con el frontend /web (UserSummary).</summary>
public sealed record UserSummaryDto(
    string Name,
    string Alias,
    string Role,
    int StreakDays,
    int Credits);

public sealed record UserSettingsDto(
    string InterfaceLanguage,
    string Theme,
    int DailyGoalXp,
    string TimeZoneId,
    bool DailyReminder,
    bool SoundEffects,
    bool FocusMode,
    bool ShowInRanking,
    int DailyNewCardsLimit);

public sealed record UpdateUserSettingsRequest(
    string? InterfaceLanguage,
    string? Theme,
    int? DailyGoalXp,
    string? TimeZoneId,
    bool? DailyReminder,
    bool? SoundEffects,
    bool? FocusMode,
    bool? ShowInRanking,
    int? DailyNewCardsLimit);

public sealed record DailyGoalDto(
    int Current,
    int Target);

/// <summary>Resumen de curso compatible con el frontend /web (Course).</summary>
public sealed record CourseSummaryDto(
    string Code,
    string Name,
    string Badge,
    string Title,
    string Description,
    string ScriptName,
    string Direction,
    bool SupportsHandwriting,
    bool Started,
    string? Level,
    int? ProgressPercent,
    int? CurrentUnitNumber,
    int TotalUnits);

public sealed record LessonNodeDto(
    string Id,
    string Title,
    string State,
    bool IsMilestone,
    int EstimatedMinutes,
    int BestScorePercent);

public sealed record UnitDto(
    string Id,
    int Number,
    string Title,
    string Description,
    int Completed,
    int Total,
    string TodayTopic,
    int EstimatedMinutes,
    bool Unlocked,
    bool ExamPassed,
    IReadOnlyList<LessonNodeDto> Nodes);

public sealed record LessonDetailDto(
    string Id,
    string UnitId,
    int UnitNumber,
    string UnitTitle,
    string LanguageCode,
    string Direction,
    string Title,
    string TopicLower,
    int EstimatedMinutes,
    bool IsMilestone,
    string State,
    int BestScorePercent,
    int ActivitiesCompleted,
    int CardCount,
    int DueCardsCount,
    IReadOnlyList<string> ApplicableActivities);

public sealed record StudyCardDto(
    string Id,
    string Front,
    string Back,
    string? AuxiliaryReading,
    string? ExampleSentence,
    string? ExampleTranslation,
    string? Notes,
    string Type,
    string Direction,
    bool SupportsHandwriting,
    string SrsState,
    double EaseFactor,
    int IntervalDays,
    int Repetitions,
    bool IsWeak,
    DateTimeOffset DueAt);

public sealed record StudyQueueDto(
    string LessonId,
    string LanguageCode,
    string Direction,
    int DailyNewLimit,
    int NewCardsRemainingToday,
    int DueCount,
    IReadOnlyList<StudyCardDto> Cards);

public sealed record SubmitReviewRequest(
    string CardId,
    string Rating,
    int ResponseTimeMs = 0);

public sealed record ReviewResultDto(
    string CardId,
    string NewState,
    double EaseFactor,
    int IntervalDays,
    DateTimeOffset NextDueAt,
    int AwardedXp,
    int TodayXp,
    int DailyGoalXp,
    int StreakDays,
    IReadOnlyList<BadgeDto> UnlockedBadges);

public sealed record CompleteLessonResultDto(
    string LessonId,
    bool Completed,
    int AwardedXp,
    int AwardedCredits,
    int UnitCompleted,
    int UnitTotal,
    string? NextActiveLessonId,
    bool MilestoneUnlocked,
    IReadOnlyList<BadgeDto> UnlockedBadges);

public sealed record MatchingPairItemDto(
    string CardId,
    string Text,
    string? AuxiliaryReading);

public sealed record MatchingActivityDto(
    string LessonId,
    string LanguageCode,
    string Direction,
    IReadOnlyList<MatchingPairItemDto> LeftItems,
    IReadOnlyList<MatchingPairItemDto> RightItems);

public sealed record SentenceBuilderActivityDto(
    string LessonId,
    string LanguageCode,
    string Direction,
    IReadOnlyList<SentencePromptDto> Exercises);

public sealed record SentencePromptDto(
    string CardId,
    string Translation,
    string? AuxiliaryReading,
    IReadOnlyList<string> ShuffledTokens,
    IReadOnlyList<string> ExpectedOrder);

public sealed record TracingItemDto(
    string CardId,
    string Character,
    string? AuxiliaryReading,
    string Meaning,
    IReadOnlyList<string> StrokeHints);

public sealed record TracingActivityDto(
    string LessonId,
    string LanguageCode,
    string Direction,
    bool Applicable,
    string? Message,
    IReadOnlyList<TracingItemDto> Items);

public sealed record QuizItemDto(
    string CardId,
    string Prompt,
    string? AuxiliaryReading,
    IReadOnlyList<string> Options,
    int CorrectOptionIndex);

public sealed record QuizActivityDto(
    string LessonId,
    string LanguageCode,
    string Direction,
    IReadOnlyList<QuizItemDto> Items);

public sealed record ClozeItemDto(
    string CardId,
    string MaskedSentence,
    string MissingWord,
    string Translation,
    string? AuxiliaryReading,
    IReadOnlyList<string> Options);

public sealed record ClozeActivityDto(
    string LessonId,
    string LanguageCode,
    string Direction,
    IReadOnlyList<ClozeItemDto> Items);

public sealed record DictationItemDto(
    string CardId,
    string TargetText,
    string Translation,
    string? AuxiliaryReading,
    string? SpeechLangTag,
    IReadOnlyList<string> Options);

public sealed record DictationActivityDto(
    string LessonId,
    string LanguageCode,
    string Direction,
    IReadOnlyList<DictationItemDto> Items);

public sealed record TrueFalseItemDto(
    string CardId,
    string Prompt,
    string? AuxiliaryReading,
    string ShownTranslation,
    bool IsTrue,
    string CorrectTranslation);

public sealed record TrueFalseActivityDto(
    string LessonId,
    string LanguageCode,
    string Direction,
    IReadOnlyList<TrueFalseItemDto> Items);

public sealed record MemoryCardDto(
    string TileId,
    string PairId,
    string Text,
    string? AuxiliaryReading,
    string Side);

public sealed record MemoryActivityDto(
    string LessonId,
    string LanguageCode,
    string Direction,
    IReadOnlyList<MemoryCardDto> Tiles);

public sealed record AnagramItemDto(
    string CardId,
    string Meaning,
    string? AuxiliaryReading,
    string TargetWord,
    IReadOnlyList<string> ScrambledChars);

public sealed record AnagramActivityDto(
    string LessonId,
    string LanguageCode,
    string Direction,
    IReadOnlyList<AnagramItemDto> Items);

public sealed record PlacementQuestionDto(
    string Id,
    int UnitNumber,
    string Prompt,
    string? AuxiliaryReading,
    IReadOnlyList<string> Options);

public sealed record PlacementStartDto(
    string AttemptId,
    string CourseId,
    string LanguageCode,
    string CourseTitle,
    string Direction,
    IReadOnlyList<PlacementQuestionDto> Questions);

public sealed record SubmitPlacementRequest(
    IReadOnlyList<ExamAnswerDto> Answers,
    bool ApplyPlacement = true);

public sealed record PlacementUnitBreakdownDto(
    int UnitNumber,
    string UnitTitle,
    int CorrectCount,
    int TotalCount);

public sealed record PlacementResultDto(
    string AttemptId,
    int ScorePercent,
    int CorrectCount,
    int TotalQuestions,
    int RecommendedUnitNumber,
    string RecommendedUnitTitle,
    string RecommendedLevel,
    bool AppliedToCourse,
    int AwardedXp,
    IReadOnlyList<PlacementUnitBreakdownDto> Breakdown);

public sealed record SubmitActivityAttemptRequest(
    string? LessonId,
    string LanguageCode,
    string ActivityType,
    int CorrectCount,
    int ErrorCount,
    int DurationSeconds,
    IReadOnlyList<string>? FailedCardIds = null);

public sealed record ActivityAttemptResultDto(
    string AttemptId,
    int ScorePercent,
    int AwardedXp,
    int TodayXp,
    int StreakDays,
    IReadOnlyList<string> MarkedWeakCardIds,
    IReadOnlyList<BadgeDto> UnlockedBadges);

public sealed record DailyChallengeDto(
    string Id,
    string LanguageCode,
    string Title,
    int Minutes,
    int RewardXp,
    string Prompt,
    string Direction,
    IReadOnlyList<string> Tokens,
    string Translation,
    bool CompletedToday);

public sealed record SubmitDailyChallengeRequest(
    IReadOnlyList<string> AnswerTokens);

public sealed record DailyChallengeResultDto(
    bool Correct,
    bool AlreadyCompleted,
    int AwardedXp,
    int AwardedCredits,
    IReadOnlyList<string> ExpectedOrder,
    string Explanation,
    int TodayXp,
    int StreakDays,
    IReadOnlyList<BadgeDto> UnlockedBadges);

public sealed record TranslateRequest(
    string Text,
    string SourceLang,
    string TargetLang);

public sealed record TranslateResponseDto(
    string Query,
    string SourceLang,
    string TargetLang,
    string? Translation,
    string? AuxiliaryReading,
    string? ExampleSentence,
    string? ExampleTranslation,
    string Source);

public sealed record ExamQuestionDto(
    string Id,
    string Prompt,
    string? AuxiliaryReading,
    IReadOnlyList<string> Options);

public sealed record ExamStartDto(
    string AttemptId,
    string CourseId,
    string LanguageCode,
    int UnitNumber,
    int TimeLimitSeconds,
    int PassPercent,
    string Direction,
    DateTimeOffset StartedAt,
    DateTimeOffset ExpiresAt,
    IReadOnlyList<ExamQuestionDto> Questions);

public sealed record ExamAnswerDto(
    string QuestionId,
    int SelectedOptionIndex);

public sealed record SubmitExamRequest(
    IReadOnlyList<ExamAnswerDto> Answers);

public sealed record WeakPointDto(
    string CardId,
    string Front,
    string Back,
    string? AuxiliaryReading);

public sealed record ExamResultDto(
    string AttemptId,
    string Outcome,
    int ScorePercent,
    int CorrectCount,
    int TotalQuestions,
    int PassPercent,
    bool UnitUnlocked,
    int? UnlockedUnitNumber,
    int AwardedXp,
    int AwardedCredits,
    IReadOnlyList<WeakPointDto> WeakPoints,
    IReadOnlyList<BadgeDto> UnlockedBadges);

public sealed record BadgeDto(
    string Id,
    string Name,
    string Description,
    string Icon,
    int RewardCredits,
    bool Unlocked,
    DateTimeOffset? AwardedAt);

public sealed record StoreItemDto(
    string Id,
    string Name,
    string Description,
    string Kind,
    int PriceCredits,
    string Icon,
    bool Consumable,
    bool Owned);

public sealed record PurchaseResultDto(
    StoreItemDto Item,
    int RemainingCredits,
    int StreakFreezes);

public sealed record RankingEntryDto(
    int Position,
    string Alias,
    int WeeklyXp,
    int StreakDays,
    bool IsCurrentUser);

public sealed record DeckSummaryDto(
    string Id,
    string LanguageCode,
    string Title,
    string Description,
    string Origin,
    string Visibility,
    string? ClonedFromDeckId,
    int CardCount,
    IReadOnlyList<string> Tags);

public sealed record ProfileSummaryCardsDto(
    int StreakDays,
    int TotalCredits,
    int LessonsCompleted,
    int AccuracyPercent);

public sealed record ProfileDto(
    UserSummaryDto User,
    ProfileSummaryCardsDto SummaryCards,
    int TotalXp,
    int BestStreakDays,
    int StreakFreezes,
    IReadOnlyList<CourseSummaryDto> MyCourses,
    IReadOnlyList<BadgeDto> Badges);

public sealed record DashboardDto(
    int TotalXp,
    int WeeklyXp,
    int TodayXp,
    int DailyGoalXp,
    int StreakDays,
    int BestStreakDays,
    int Credits,
    int AccuracyPercent,
    int MinutesStudied,
    int MasteredCards,
    int LearningCards,
    int DueCardsCount,
    int TotalReviews,
    IReadOnlyList<WeakPointDto> WeakPoints,
    IReadOnlyList<CourseSummaryDto> Courses);
