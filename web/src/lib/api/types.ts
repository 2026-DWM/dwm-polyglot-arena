/**
 * Modelo de datos del frontend. XP y créditos son magnitudes distintas (D-17, PRE-R03):
 * se tipan con marcas para que no puedan mezclarse ni asignarse una a otra.
 */
type Brand<T, B extends string> = T & { readonly __brand: B };

/** Puntos de experiencia (progreso y metas). */
export type Xp = Brand<number, "Xp">;
/** Créditos (moneda del usuario). */
export type Credits = Brand<number, "Credits">;

export const xp = (value: number): Xp => value as Xp;
export const credits = (value: number): Credits => value as Credits;

/** Los 8 idiomas definidos en docs/01-dominio/idiomas.md (D-03). */
export const LANG_CODES = ["en", "fr", "es", "it", "ja", "zh", "ru", "ar"] as const;
export type LangCode = (typeof LANG_CODES)[number];

export type ScriptDirection = "ltr" | "rtl";

export function isLangCode(value: string): value is LangCode {
  return (LANG_CODES as readonly string[]).includes(value);
}

export type Course = {
  code: LangCode;
  /** Nombre del idioma en español. */
  name: string;
  /** Texto corto del icono («EN»). */
  badge: string;
  title?: string;
  description?: string;
  scriptName?: string;
  direction?: ScriptDirection;
  supportsHandwriting?: boolean;
  started: boolean;
  /** Etiqueta descriptiva del curso; solo en cursos empezados (sin MCER, D-02). */
  level?: string;
  /** Avance del curso, 0–100; solo en cursos empezados. */
  progressPercent?: number;
  currentUnitNumber?: number;
  totalUnits?: number;
};

export type UserSummary = {
  name: string;
  alias?: string;
  role?: string;
  streakDays: number;
  credits: Credits;
};

export type ThemeMode = "Sistema" | "Claro" | "Oscuro";

export type UserSettings = {
  interfaceLanguage: string;
  theme: ThemeMode;
  dailyGoalXp: Xp;
  timeZoneId: string;
  dailyReminder: boolean;
  soundEffects: boolean;
  focusMode: boolean;
  showInRanking: boolean;
  dailyNewCardsLimit: number;
};

export type UpdateUserSettingsPayload = {
  theme?: ThemeMode;
  dailyGoalXp?: Xp;
  dailyReminder?: boolean;
  soundEffects?: boolean;
  focusMode?: boolean;
  showInRanking?: boolean;
};

export type DailyGoal = {
  current: Xp;
  target: Xp;
};

export type NodeState = "done" | "active" | "locked" | "milestone";

export type LessonNode = {
  id: string;
  title: string;
  state: NodeState;
  isMilestone?: boolean;
  estimatedMinutes?: number;
  bestScorePercent?: number;
};

export type Unit = {
  id?: string;
  number: number;
  title: string;
  description: string;
  completed: number;
  total: number;
  /** Tema de la lección activa, en minúscula, para «Hoy toca …». */
  todayTopic: string;
  estimatedMinutes: number;
  unlocked?: boolean;
  examPassed?: boolean;
  nodes: LessonNode[];
};

export type DailyChallenge = {
  id?: string;
  languageCode?: LangCode;
  title: string;
  minutes: number;
  rewardXp: Xp;
  prompt?: string;
  direction?: ScriptDirection;
  tokens?: string[];
  translation?: string;
  completedToday?: boolean;
};

export type DailyChallengeResult = {
  correct: boolean;
  alreadyCompleted: boolean;
  awardedXp: Xp;
  awardedCredits: Credits;
  expectedOrder: string[];
  explanation: string;
  todayXp: Xp;
  streakDays: number;
  unlockedBadges: Badge[];
};

export type StudyCard = {
  id: string;
  front: string;
  back: string;
  auxiliaryReading?: string | null;
  exampleSentence?: string | null;
  exampleTranslation?: string | null;
  notes?: string | null;
  type: string;
  direction: ScriptDirection;
  supportsHandwriting: boolean;
  srsState: string;
  easeFactor: number;
  intervalDays: number;
  repetitions: number;
  isWeak: boolean;
  dueAt: string;
};

export type StudyQueue = {
  lessonId: string;
  languageCode: LangCode;
  direction: ScriptDirection;
  dailyNewLimit: number;
  newCardsRemainingToday: number;
  dueCount: number;
  cards: StudyCard[];
};

export type ReviewRating = "OtraVez" | "Dificil" | "Bien" | "Facil";

export type ReviewResult = {
  cardId: string;
  newState: string;
  easeFactor: number;
  intervalDays: number;
  nextDueAt: string;
  awardedXp: Xp;
  todayXp: Xp;
  dailyGoalXp: Xp;
  streakDays: number;
  unlockedBadges: Badge[];
};

export type CompleteLessonResult = {
  lessonId: string;
  completed: boolean;
  awardedXp: Xp;
  awardedCredits: Credits;
  unitCompleted: number;
  unitTotal: number;
  nextActiveLessonId?: string | null;
  milestoneUnlocked: boolean;
  unlockedBadges: Badge[];
};

export type MatchingPairItem = {
  cardId: string;
  text: string;
  auxiliaryReading?: string | null;
};

export type MatchingActivity = {
  lessonId: string;
  languageCode: LangCode;
  direction: ScriptDirection;
  leftItems: MatchingPairItem[];
  rightItems: MatchingPairItem[];
};

export type SentencePrompt = {
  cardId: string;
  translation: string;
  auxiliaryReading?: string | null;
  shuffledTokens: string[];
  expectedOrder: string[];
};

export type SentenceBuilderActivity = {
  lessonId: string;
  languageCode: LangCode;
  direction: ScriptDirection;
  exercises: SentencePrompt[];
};

export type TracingItem = {
  cardId: string;
  character: string;
  auxiliaryReading?: string | null;
  meaning: string;
  strokeHints: string[];
};

export type TracingActivity = {
  lessonId: string;
  languageCode: LangCode;
  direction: ScriptDirection;
  applicable: boolean;
  message?: string | null;
  items: TracingItem[];
};

export type ExamQuestion = {
  id: string;
  prompt: string;
  auxiliaryReading?: string | null;
  options: string[];
};

export type ExamStart = {
  attemptId: string;
  courseId: string;
  languageCode: LangCode;
  unitNumber: number;
  timeLimitSeconds: number;
  passPercent: number;
  direction: ScriptDirection;
  startedAt: string;
  expiresAt: string;
  questions: ExamQuestion[];
};

export type WeakPoint = {
  cardId: string;
  front: string;
  back: string;
  auxiliaryReading?: string | null;
};

export type ExamResult = {
  attemptId: string;
  outcome: string;
  scorePercent: number;
  correctCount: number;
  totalQuestions: number;
  passPercent: number;
  unitUnlocked: boolean;
  unlockedUnitNumber?: number | null;
  awardedXp: Xp;
  awardedCredits: Credits;
  weakPoints: WeakPoint[];
  unlockedBadges: Badge[];
};

export type Badge = {
  id: string;
  name: string;
  description: string;
  icon: string;
  rewardCredits: Credits;
  unlocked: boolean;
  awardedAt?: string | null;
};

export type StoreItem = {
  id: string;
  name: string;
  description: string;
  kind: string;
  priceCredits: Credits;
  icon: string;
  consumable: boolean;
  owned: boolean;
};

export type PurchaseResult = {
  item: StoreItem;
  remainingCredits: Credits;
  streakFreezes: number;
};

export type RankingEntry = {
  position: number;
  alias: string;
  weeklyXp: Xp;
  streakDays: number;
  isCurrentUser: boolean;
};

export type ProfileSummaryCards = {
  streakDays: number;
  totalCredits: Credits;
  lessonsCompleted: number;
  accuracyPercent: number;
};

export type ProfileData = {
  user: UserSummary;
  summaryCards: ProfileSummaryCards;
  totalXp: Xp;
  bestStreakDays: number;
  streakFreezes: number;
  myCourses: Course[];
  badges: Badge[];
};

export type TranslateResponse = {
  query: string;
  sourceLang: string;
  targetLang: string;
  translation?: string | null;
  auxiliaryReading?: string | null;
  exampleSentence?: string | null;
  exampleTranslation?: string | null;
  source: string;
};
