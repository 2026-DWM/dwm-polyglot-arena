import type { LangCode } from "./types";

/** Claves de caché de TanStack Query, compartidas por servidor (precarga) y cliente (hooks). */
export const queryKeys = {
  user: ["user"] as const,
  settings: ["settings"] as const,
  dailyGoal: ["daily-goal"] as const,
  courses: ["courses"] as const,
  unit: (lang: LangCode) => ["unit", lang] as const,
  dailyChallenge: (lang: LangCode) => ["daily-challenge", lang] as const,
  studyQueue: (lessonId: string) => ["study-queue", lessonId] as const,
  matching: (lessonId: string) => ["matching", lessonId] as const,
  sentenceBuilder: (lessonId: string) => ["sentence-builder", lessonId] as const,
  tracing: (lessonId: string) => ["tracing", lessonId] as const,
  ranking: (lang: LangCode) => ["ranking", lang] as const,
  store: ["store"] as const,
  profile: ["profile"] as const,
};
