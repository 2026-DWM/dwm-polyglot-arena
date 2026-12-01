/**
 * Capa de acceso a datos. Es el único módulo que conoce los mocks: cuando exista el cliente
 * generado desde el OpenAPI de /api, se sustituye aquí sin tocar componentes ni hooks.
 */
import { coursesMock } from "@/mocks/courses";
import { dailyGoalMock, userMock } from "@/mocks/user";
import { dailyChallengeMock, unitsMock } from "@/mocks/units";
import type { Course, DailyChallenge, DailyGoal, LangCode, Unit, UserSummary } from "./types";

// Estado simulado de la sesión: se reinicia al recargar.
let courses: Course[] = coursesMock.map((course) => ({ ...course }));

export const api = {
  async getUser(): Promise<UserSummary> {
    return userMock;
  },
  async getDailyGoal(): Promise<DailyGoal> {
    return dailyGoalMock;
  },
  async getCourses(): Promise<Course[]> {
    return courses.map((course) => ({ ...course }));
  },
  async startCourse(code: LangCode): Promise<Course> {
    courses = courses.map((course) =>
      course.code === code && !course.started
        ? { ...course, started: true, level: "Principiante", progressPercent: 0 }
        : course,
    );
    const started = courses.find((course) => course.code === code);
    if (!started) throw new Error(`Curso desconocido: ${code}`);
    return { ...started };
  },
  async getUnit(code: LangCode): Promise<Unit> {
    return unitsMock[code];
  },
  async getDailyChallenge(): Promise<DailyChallenge> {
    return dailyChallengeMock;
  },
};
