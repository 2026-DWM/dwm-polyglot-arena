/**
 * Textos de interfaz de Tilde (español). Único punto de entrada de cadenas visibles;
 * sin librería de i18n de momento. El contenido de los mocks (nombres de cursos,
 * lecciones…) es dato, no texto de interfaz.
 */
export const es = {
  brand: "Tilde",
  nav: {
    label: "Principal",
    activities: "Actividades",
    translate: "Traducir",
    dailyProblem: "Problema del día",
    ranking: "Ranking",
    store: "Tienda",
    profile: "Mi perfil",
    settings: "Ajustes",
  },
  shell: {
    openMenu: "Abrir menú",
    closeMenu: "Cerrar menú",
    mainMenu: "Menú principal",
    currentCourse: "Curso actual",
    changeCourse: "Cambiar de curso",
    credits: "Créditos",
    streak: (days: number) => `${days} días`,
    streakShort: (days: number) => `${days}`,
    streakLabel: (days: number) => `Racha de ${days} días`,
  },
  home: {
    greeting: (name: string) => `Hola, ${name}`,
    today: (topic: string, minutes: number) => `Hoy toca ${topic}. Son unos ${minutes} minutos.`,
    todayShort: (topic: string, minutes: number) => `Hoy toca ${topic}. Unos ${minutes} minutos.`,
    route: "Ruta de aprendizaje",
    summary: "Resumen",
    unitTitle: (n: number, title: string) => `Unidad ${n}: ${title}`,
    unitProgress: (done: number, total: number) => `${done} de ${total}`,
    continue: "Continuar",
    milestone: "Hito: examen de unidad",
    dailyGoal: "Meta diaria",
    xpOf: (target: number) => `de ${target} XP`,
    xpProgress: (current: number, target: number) => `${current} de ${target} XP`,
    xpMissing: (missing: number) => `Te faltan ${missing} XP.`,
    xpMissingHint: "Una lección más y casi llegas.",
    xpMissingShort: (missing: number) => `Te faltan ${missing}.`,
    dailyProblem: "Problema del día",
    dailyProblemStart: "Empezar reto",
    dailyProblemStartShort: "Empezar",
    dailyProblemInfo: (minutes: number, xp: number) =>
      `Un reto de ${minutes} minutos para sumar ${xp} XP extra.`,
    dailyProblemInfoShort: (minutes: number, xp: number) => `+${xp} XP en ${minutes} minutos`,
    dailyGoalRing: (current: number, target: number) => `Meta diaria: ${current} de ${target} XP`,
  },
  placeholder: {
    body: "Esta sección todavía está en construcción.",
  },
} as const;
