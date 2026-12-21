import {
  xp,
  type DailyChallenge,
  type LangCode,
  type LessonNode,
  type Unit,
} from "@/lib/api/types";

const officeUnit: Unit = {
  id: "en-u3",
  number: 3,
  title: "En la oficina",
  description: "Comunica plazos y acuerdos con claridad.",
  completed: 3,
  total: 7,
  todayTopic: "negociar plazos",
  estimatedMinutes: 8,
  unlocked: true,
  examPassed: false,
  nodes: [
    { id: "saludos", title: "Saludos formales", state: "done" },
    { id: "reuniones", title: "Reuniones", state: "done" },
    { id: "correo", title: "Correo electrónico", state: "done" },
    { id: "plazos", title: "Negociar plazos", state: "active" },
    { id: "prorroga", title: "Pedir una prórroga", state: "locked" },
    { id: "informe", title: "Escribir un informe", state: "locked" },
    { id: "en-u3-exam", title: "Hito: examen de unidad", state: "milestone", isMilestone: true },
  ],
};

function firstUnit(lang: LangCode, nodes: LessonNode[]): Unit {
  return {
    id: `${lang}-u1`,
    number: 1,
    title: "Primeros pasos",
    description: "Empieza con lo esencial para comunicarte.",
    completed: 0,
    total: nodes.length,
    todayTopic: nodes[0]?.title.toLowerCase() ?? "",
    estimatedMinutes: 6,
    unlocked: true,
    examPassed: false,
    nodes,
  };
}

function buildStartNodes(lang: LangCode): LessonNode[] {
  return [
    { id: `${lang}-u1-l1`, title: "Saludos", state: "active" },
    { id: `${lang}-u1-l2`, title: "Presentarse", state: "locked" },
    { id: `${lang}-u1-exam`, title: "Hito: examen de unidad", state: "milestone", isMilestone: true },
  ];
}

export const unitsMock: Record<LangCode, Unit> = {
  en: officeUnit,
  fr: firstUnit("fr", buildStartNodes("fr")),
  es: firstUnit("es", buildStartNodes("es")),
  it: firstUnit("it", buildStartNodes("it")),
  ja: firstUnit("ja", [
    { id: "ja-u1-l1", title: "Vocales hiragana", state: "active" },
    { id: "ja-u1-l2", title: "Saludos básicos", state: "locked" },
    { id: "ja-u1-l3", title: "Bebidas y cortesía", state: "locked" },
    { id: "ja-u1-l4", title: "Primeros números", state: "locked" },
    { id: "ja-u1-exam", title: "Hito: examen de unidad", state: "milestone", isMilestone: true },
  ]),
  zh: firstUnit("zh", buildStartNodes("zh")),
  ru: firstUnit("ru", buildStartNodes("ru")),
  ar: firstUnit("ar", buildStartNodes("ar")),
};

export const dailyChallengeMock: DailyChallenge = {
  title: "Ordena la frase correcta",
  minutes: 3,
  rewardXp: xp(15),
  prompt: "Ordena las palabras para decir «Necesitamos mover el plazo al viernes».",
  direction: "ltr",
  tokens: ["Friday", "to", "deadline", "the", "move", "to", "need", "We"],
  translation: "Necesitamos mover el plazo al viernes",
  completedToday: false,
};
