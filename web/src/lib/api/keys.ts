import type { LangCode } from "./types";

/** Claves de caché de TanStack Query, compartidas por servidor (precarga) y cliente (hooks). */
export const queryKeys = {
  user: ["user"] as const,
  dailyGoal: ["daily-goal"] as const,
  courses: ["courses"] as const,
  unit: (lang: LangCode) => ["unit", lang] as const,
  dailyChallenge: (lang: LangCode) => ["daily-challenge", lang] as const,
};
