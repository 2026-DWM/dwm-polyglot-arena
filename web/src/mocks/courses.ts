import type { Course } from "@/lib/api/types";

export const coursesMock: Course[] = [
  {
    code: "en",
    name: "Inglés",
    badge: "EN",
    started: true,
    level: "Intermedio",
    progressPercent: 72,
  },
  {
    code: "de",
    name: "Alemán",
    badge: "DE",
    started: true,
    level: "Principiante",
    progressPercent: 18,
  },
  { code: "fr", name: "Francés", badge: "FR", started: false },
  { code: "it", name: "Italiano", badge: "IT", started: false },
  { code: "pt", name: "Portugués", badge: "PT", started: false },
  { code: "ja", name: "Japonés", badge: "JA", started: false },
];
