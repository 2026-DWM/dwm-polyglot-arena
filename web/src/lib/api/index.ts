/**
 * Capa de acceso a datos. Es el único módulo que habla con la API real (/api) o con los mocks
 * si la API no está levantada. Cuando exista el cliente generado desde OpenAPI, se sustituye aquí.
 */
import type {
  AnagramActivity,
  ClozeActivity,
  DictationActivity,
  MemoryActivity,
  QuizActivity,
  TrueFalseActivity,
} from "./extra-types";
import type { PlacementAnswer, PlacementResult, PlacementStart } from "./placement-types";
import { coursesMock } from "@/mocks/courses";
import { dailyChallengeMock, unitsMock } from "@/mocks/units";
import { dailyGoalMock, userMock } from "@/mocks/user";
import {
  credits,
  xp,
  type Badge,
  type CompleteLessonResult,
  type Course,
  type DailyChallenge,
  type DailyChallengeResult,
  type DailyGoal,
  type ExamResult,
  type ExamStart,
  type LangCode,
  type MatchingActivity,
  type ProfileData,
  type PurchaseResult,
  type RankingEntry,
  type ReviewRating,
  type ReviewResult,
  type SentenceBuilderActivity,
  type StoreItem,
  type StudyQueue,
  type ThemeMode,
  type TracingActivity,
  type TranslateResponse,
  type Unit,
  type UpdateUserSettingsPayload,
  type UserSettings,
  type UserSummary,
} from "./types";

const API_BASE = process.env.NEXT_PUBLIC_API_URL ?? "http://localhost:5080";

async function fetchJson<T>(path: string, init?: RequestInit): Promise<T> {
  const token =
    typeof window !== "undefined" ? window.localStorage.getItem("tilde_auth_token") : null;
  const response = await fetch(`${API_BASE}${path}`, {
    ...init,
    headers: {
      Accept: "application/json",
      ...(init?.body ? { "Content-Type": "application/json" } : {}),
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...init?.headers,
    },
    cache: "no-store",
  });

  if (!response.ok) {
    let message = `Error ${response.status} al consultar ${path}`;
    try {
      const problem = (await response.json()) as { detail?: string; title?: string };
      if (problem.detail) message = problem.detail;
      else if (problem.title) message = problem.title;
    } catch {
      // Mantiene el mensaje genérico si el cuerpo no es JSON.
    }
    throw new Error(message);
  }

  return (await response.json()) as T;
}

type RawBadge = Omit<Badge, "rewardCredits"> & { rewardCredits: number };
type RawUserSummary = Omit<UserSummary, "credits"> & { credits: number };
type RawDailyGoal = { current: number; target: number };
type RawSettings = Omit<UserSettings, "dailyGoalXp" | "theme"> & {
  dailyGoalXp: number;
  theme: ThemeMode;
};
type RawDailyChallenge = Omit<DailyChallenge, "rewardXp"> & { rewardXp: number };
type RawStoreItem = Omit<StoreItem, "priceCredits"> & { priceCredits: number };
type RawRankingEntry = Omit<RankingEntry, "weeklyXp"> & { weeklyXp: number };
type RawProfile = {
  user: RawUserSummary;
  summaryCards: {
    streakDays: number;
    totalCredits: number;
    lessonsCompleted: number;
    accuracyPercent: number;
  };
  totalXp: number;
  bestStreakDays: number;
  streakFreezes: number;
  myCourses: Course[];
  badges: RawBadge[];
};

function mapBadge(raw: RawBadge): Badge {
  return { ...raw, rewardCredits: credits(raw.rewardCredits) };
}

function mapUser(raw: RawUserSummary): UserSummary {
  return { ...raw, credits: credits(raw.credits) };
}

// Estado simulado de respaldo (solo se usa si /api no está en marcha).
let fallbackCourses: Course[] = coursesMock.map((course) => ({ ...course }));

export const api = {
  async getUser(): Promise<UserSummary> {
    try {
      return mapUser(await fetchJson<RawUserSummary>("/api/v1/me"));
    } catch {
      return { ...userMock, streakDays: 0, credits: credits(0) };
    }
  },

  async getSettings(): Promise<UserSettings> {
    const raw = await fetchJson<RawSettings>("/api/v1/me/settings");
    return { ...raw, dailyGoalXp: xp(raw.dailyGoalXp) };
  },

  async updateSettings(payload: UpdateUserSettingsPayload): Promise<UserSettings> {
    const raw = await fetchJson<RawSettings>("/api/v1/me/settings", {
      method: "PATCH",
      body: JSON.stringify({
        ...payload,
        dailyGoalXp: payload.dailyGoalXp !== undefined ? Number(payload.dailyGoalXp) : undefined,
      }),
    });
    return { ...raw, dailyGoalXp: xp(raw.dailyGoalXp) };
  },

  async getDailyGoal(): Promise<DailyGoal> {
    try {
      const raw = await fetchJson<RawDailyGoal>("/api/v1/daily-goal");
      return { current: xp(raw.current), target: xp(raw.target) };
    } catch {
      return dailyGoalMock;
    }
  },

  async getCourses(): Promise<Course[]> {
    try {
      return await fetchJson<Course[]>("/api/v1/courses");
    } catch {
      return fallbackCourses.map((course) => ({ ...course }));
    }
  },

  async startCourse(code: LangCode): Promise<Course> {
    try {
      return await fetchJson<Course>(`/api/v1/courses/${code}/start`, { method: "POST" });
    } catch {
      fallbackCourses = fallbackCourses.map((course) =>
        course.code === code && !course.started
          ? { ...course, started: true, level: "Principiante", progressPercent: 0, currentUnitNumber: 1 }
          : course,
      );
      const started = fallbackCourses.find((course) => course.code === code);
      if (!started) throw new Error(`Curso desconocido: ${code}`);
      return { ...started };
    }
  },

  async getUnit(code: LangCode): Promise<Unit> {
    try {
      return await fetchJson<Unit>(`/api/v1/courses/${code}/unit`);
    } catch {
      return unitsMock[code];
    }
  },

  async getDailyChallenge(code: LangCode = "en"): Promise<DailyChallenge> {
    try {
      const raw = await fetchJson<RawDailyChallenge>(`/api/v1/courses/${code}/daily-challenge`);
      return { ...raw, rewardXp: xp(raw.rewardXp) };
    } catch {
      const byLang: Record<string, Partial<DailyChallenge>> = {
        es: { title: "Ordena el saludo", prompt: "Forma: Buenos días", tokens: ["días", "Buenos", "tardes"], direction: "ltr" },
        fr: { title: "Ordena la frase correcta", prompt: "Ordena las palabras para decir «Necesitamos mover el plazo al viernes».", tokens: ["vendredi", "au", "délai", "le", "reporter", "de", "besoin", "avons", "Nous"], direction: "ltr" },
        it: { title: "Ordena la frase correcta", prompt: "Ordena las palabras para decir «Necesitamos mover el plazo al viernes».", tokens: ["venerdì", "a", "scadenza", "la", "spostare", "di", "bisogno", "abbiamo", "Noi"], direction: "ltr" },
        ja: { title: "Ordena la frase correcta", prompt: "Ordena las palabras para decir «Necesitamos mover el plazo al viernes».", tokens: ["金曜日", "に", "期限", "を", "移す", "必要", "が", "ある"], direction: "ltr" },
        ru: { title: "Ordena la frase correcta", prompt: "Ordena las palabras para decir «Necesitamos mover el plazo al viernes».", tokens: ["пятницу", "на", "срок", "перенести", "нужно", "Нам"], direction: "ltr" },
        zh: { title: "Ordena la frase correcta", prompt: "Ordena las palabras para decir «Necesitamos mover el plazo al viernes».", tokens: ["周五", "把", "截止日期", "移到", "我们需要"], direction: "ltr" },
        ar: { title: "Ordena la frase correcta", prompt: "Ordena las palabras para decir «Necesitamos mover el plazo al viernes».", tokens: ["الجمعة", "إلى", "الموعد", "نقل", "نحتاج"], direction: "rtl" },
      };
      const extra = byLang[String(code).toLowerCase()] ?? {};
      return {
        ...dailyChallengeMock,
        languageCode: code,
        ...extra,
      };
    }
  },

  async submitDailyChallenge(code: LangCode, answerTokens: string[]): Promise<DailyChallengeResult> {
    const raw = await fetchJson<{
      correct: boolean;
      alreadyCompleted: boolean;
      awardedXp: number;
      awardedCredits: number;
      expectedOrder: string[];
      explanation: string;
      todayXp: number;
      streakDays: number;
      unlockedBadges: RawBadge[];
    }>(`/api/v1/courses/${code}/daily-challenge/submit`, {
      method: "POST",
      body: JSON.stringify({ answerTokens }),
    });
    return {
      ...raw,
      awardedXp: xp(raw.awardedXp),
      awardedCredits: credits(raw.awardedCredits),
      todayXp: xp(raw.todayXp),
      unlockedBadges: raw.unlockedBadges.map(mapBadge),
    };
  },

  async getStudyQueue(lessonId: string): Promise<StudyQueue> {
    return fetchJson<StudyQueue>(`/api/v1/study/lessons/${encodeURIComponent(lessonId)}/queue`);
  },

  async submitReview(
    lessonId: string,
    cardId: string,
    rating: ReviewRating,
    responseTimeMs: number,
  ): Promise<ReviewResult> {
    const raw = await fetchJson<{
      cardId: string;
      newState: string;
      easeFactor: number;
      intervalDays: number;
      nextDueAt: string;
      awardedXp: number;
      todayXp: number;
      dailyGoalXp: number;
      streakDays: number;
      unlockedBadges: RawBadge[];
    }>(`/api/v1/study/lessons/${encodeURIComponent(lessonId)}/reviews`, {
      method: "POST",
      body: JSON.stringify({ cardId, rating, responseTimeMs }),
    });
    return {
      ...raw,
      awardedXp: xp(raw.awardedXp),
      todayXp: xp(raw.todayXp),
      dailyGoalXp: xp(raw.dailyGoalXp),
      unlockedBadges: raw.unlockedBadges.map(mapBadge),
    };
  },

  async completeLesson(lessonId: string): Promise<CompleteLessonResult> {
    const raw = await fetchJson<{
      lessonId: string;
      completed: boolean;
      awardedXp: number;
      awardedCredits: number;
      unitCompleted: number;
      unitTotal: number;
      nextActiveLessonId?: string | null;
      milestoneUnlocked: boolean;
      unlockedBadges: RawBadge[];
    }>(`/api/v1/study/lessons/${encodeURIComponent(lessonId)}/complete`, {
      method: "POST",
    });
    return {
      ...raw,
      awardedXp: xp(raw.awardedXp),
      awardedCredits: credits(raw.awardedCredits),
      unlockedBadges: raw.unlockedBadges.map(mapBadge),
    };
  },

  async getMatching(lessonId: string): Promise<MatchingActivity> {
    return fetchJson<MatchingActivity>(
      `/api/v1/activities/lessons/${encodeURIComponent(lessonId)}/matching`,
    );
  },

  async getSentenceBuilder(lessonId: string): Promise<SentenceBuilderActivity> {
    return fetchJson<SentenceBuilderActivity>(
      `/api/v1/activities/lessons/${encodeURIComponent(lessonId)}/sentence-builder`,
    );
  },

  async getTracing(lessonId: string): Promise<TracingActivity> {
    return fetchJson<TracingActivity>(
      `/api/v1/activities/lessons/${encodeURIComponent(lessonId)}/tracing`,
    );
  },
  async getQuiz(lessonId: string): Promise<QuizActivity> {
    return fetchJson<QuizActivity>(
      `/api/v1/activities/lessons/${encodeURIComponent(lessonId)}/quiz`,
    );
  },
  async getCloze(lessonId: string): Promise<ClozeActivity> {
    return fetchJson<ClozeActivity>(
      `/api/v1/activities/lessons/${encodeURIComponent(lessonId)}/cloze`,
    );
  },
  async getDictation(lessonId: string): Promise<DictationActivity> {
    return fetchJson<DictationActivity>(
      `/api/v1/activities/lessons/${encodeURIComponent(lessonId)}/dictation`,
    );
  },
  async getTrueFalse(lessonId: string): Promise<TrueFalseActivity> {
    return fetchJson<TrueFalseActivity>(
      `/api/v1/activities/lessons/${encodeURIComponent(lessonId)}/true-false`,
    );
  },
  async getMemory(lessonId: string): Promise<MemoryActivity> {
    return fetchJson<MemoryActivity>(
      `/api/v1/activities/lessons/${encodeURIComponent(lessonId)}/memory`,
    );
  },
  async getAnagram(lessonId: string): Promise<AnagramActivity> {
    return fetchJson<AnagramActivity>(
      `/api/v1/activities/lessons/${encodeURIComponent(lessonId)}/anagram`,
    );
  },
  async startPlacementExam(lang: LangCode): Promise<PlacementStart> {
    return fetchJson<PlacementStart>(
      `/api/v1/courses/${encodeURIComponent(lang)}/placement/start`,
      { method: "POST" },
    );
  },
  async submitPlacementExam(
    lang: LangCode,
    attemptId: string,
    answers: PlacementAnswer[],
    applyPlacement = true,
  ): Promise<PlacementResult> {
    return fetchJson<PlacementResult>(
      `/api/v1/courses/${encodeURIComponent(lang)}/placement/${encodeURIComponent(attemptId)}/submit`,
      {
        method: "POST",
        body: JSON.stringify({ answers, applyPlacement }),
      },
    );
  },

  async startUnitExam(lang: LangCode, unitNumber: number): Promise<ExamStart> {
    return fetchJson<ExamStart>(`/api/v1/courses/${lang}/units/${unitNumber}/exam/start`, {
      method: "POST",
    });
  },

  async submitExam(
    attemptId: string,
    answers: Array<{ questionId: string; selectedOptionIndex: number }>,
  ): Promise<ExamResult> {
    const raw = await fetchJson<{
      attemptId: string;
      outcome: string;
      scorePercent: number;
      correctCount: number;
      totalQuestions: number;
      passPercent: number;
      unitUnlocked: boolean;
      unlockedUnitNumber?: number | null;
      awardedXp: number;
      awardedCredits: number;
      weakPoints: ExamResult["weakPoints"];
      unlockedBadges: RawBadge[];
    }>(`/api/v1/exams/attempts/${encodeURIComponent(attemptId)}/submit`, {
      method: "POST",
      body: JSON.stringify({ answers }),
    });
    return {
      ...raw,
      awardedXp: xp(raw.awardedXp),
      awardedCredits: credits(raw.awardedCredits),
      unlockedBadges: raw.unlockedBadges.map(mapBadge),
    };
  },

  async translate(text: string, sourceLang: LangCode, targetLang: LangCode): Promise<TranslateResponse> {
    return fetchJson<TranslateResponse>("/api/v1/translate", {
      method: "POST",
      body: JSON.stringify({ text, sourceLang, targetLang }),
    });
  },

  async getRanking(lang: LangCode): Promise<RankingEntry[]> {
    const raw = await fetchJson<RawRankingEntry[]>(`/api/v1/courses/${lang}/ranking`);
    return raw.map((entry) => ({ ...entry, weeklyXp: xp(entry.weeklyXp) }));
  },

  async getStore(): Promise<StoreItem[]> {
    const raw = await fetchJson<RawStoreItem[]>("/api/v1/store");
    return raw.map((item) => ({ ...item, priceCredits: credits(item.priceCredits) }));
  },

  async purchaseItem(itemId: string): Promise<PurchaseResult> {
    const raw = await fetchJson<{
      item: RawStoreItem;
      remainingCredits: number;
      streakFreezes: number;
    }>(`/api/v1/store/${encodeURIComponent(itemId)}/purchase`, {
      method: "POST",
    });
    return {
      item: { ...raw.item, priceCredits: credits(raw.item.priceCredits) },
      remainingCredits: credits(raw.remainingCredits),
      streakFreezes: raw.streakFreezes,
    };
  },

  async getProfile(): Promise<ProfileData> {
    const raw = await fetchJson<RawProfile>("/api/v1/me/profile");
    return {
      user: mapUser(raw.user),
      summaryCards: {
        streakDays: raw.summaryCards.streakDays,
        totalCredits: credits(raw.summaryCards.totalCredits),
        lessonsCompleted: raw.summaryCards.lessonsCompleted,
        accuracyPercent: raw.summaryCards.accuracyPercent,
      },
      totalXp: xp(raw.totalXp),
      bestStreakDays: raw.bestStreakDays,
      streakFreezes: raw.streakFreezes,
      myCourses: raw.myCourses,
      badges: raw.badges.map(mapBadge),
    };
  },
};
