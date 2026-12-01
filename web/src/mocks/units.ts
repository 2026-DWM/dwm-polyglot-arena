import {
  xp,
  type DailyChallenge,
  type LangCode,
  type LessonNode,
  type Unit,
} from "@/lib/api/types";

const officeUnit: Unit = {
  number: 3,
  title: "En la oficina",
  description: "Comunica plazos y acuerdos con claridad.",
  completed: 4,
  total: 7,
  todayTopic: "negociar plazos",
  estimatedMinutes: 8,
  nodes: [
    { id: "saludos", title: "Saludos formales", state: "done" },
    { id: "reuniones", title: "Reuniones", state: "done" },
    { id: "correo", title: "Correo electrónico", state: "done" },
    { id: "plazos", title: "Negociar plazos", state: "active" },
    { id: "prorroga", title: "Pedir una prórroga", state: "locked" },
    { id: "informe", title: "Escribir un informe", state: "locked" },
    { id: "examen", title: "Hito: examen de unidad", state: "milestone" },
  ],
};

function firstUnit(nodes: LessonNode[]): Unit {
  return {
    number: 1,
    title: "Primeros pasos",
    description: "Empieza con lo esencial para comunicarte.",
    completed: 0,
    total: nodes.length - 1,
    todayTopic: nodes[0]?.title.toLowerCase() ?? "",
    estimatedMinutes: 6,
    nodes,
  };
}

const startNodes: LessonNode[] = [
  { id: "saludos", title: "Saludos", state: "active" },
  { id: "presentarse", title: "Presentarse", state: "locked" },
  { id: "numeros", title: "Números", state: "locked" },
  { id: "dias", title: "Días y horas", state: "locked" },
  { id: "preguntas", title: "Preguntas básicas", state: "locked" },
  { id: "repaso", title: "Repaso", state: "locked" },
  { id: "examen", title: "Hito: examen de unidad", state: "milestone" },
];

export const unitsMock: Record<LangCode, Unit> = {
  en: officeUnit,
  de: firstUnit(startNodes),
  fr: firstUnit(startNodes),
  it: firstUnit(startNodes),
  pt: firstUnit(startNodes),
  ja: firstUnit(startNodes),
};

export const dailyChallengeMock: DailyChallenge = {
  title: "Ordena la frase correcta",
  minutes: 3,
  rewardXp: xp(15),
};
