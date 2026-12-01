/**
 * Modelo de datos del frontend. XP y créditos son magnitudes distintas: se tipan
 * con marcas para que no puedan mezclarse ni asignarse una a otra.
 */
type Brand<T, B extends string> = T & { readonly __brand: B };

/** Puntos de experiencia (progreso y metas). */
export type Xp = Brand<number, "Xp">;
/** Créditos (moneda del usuario). */
export type Credits = Brand<number, "Credits">;

export const xp = (value: number): Xp => value as Xp;
export const credits = (value: number): Credits => value as Credits;

export const LANG_CODES = ["en", "de", "fr", "it", "pt", "ja"] as const;
export type LangCode = (typeof LANG_CODES)[number];

export function isLangCode(value: string): value is LangCode {
  return (LANG_CODES as readonly string[]).includes(value);
}

export type Course = {
  code: LangCode;
  /** Nombre del idioma en español. */
  name: string;
  /** Texto corto del icono («EN»). */
  badge: string;
  started: boolean;
  /** Etiqueta descriptiva del curso; solo en cursos empezados. */
  level?: string;
  /** Avance del curso, 0–100; solo en cursos empezados. */
  progressPercent?: number;
};

export type UserSummary = {
  name: string;
  streakDays: number;
  credits: Credits;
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
};

export type Unit = {
  number: number;
  title: string;
  description: string;
  completed: number;
  total: number;
  /** Tema de la lección activa, en minúscula, para «Hoy toca …». */
  todayTopic: string;
  estimatedMinutes: number;
  nodes: LessonNode[];
};

export type DailyChallenge = {
  title: string;
  minutes: number;
  rewardXp: Xp;
};
