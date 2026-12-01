"use client";

import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { api } from ".";
import type { LangCode } from "./types";

export const queryKeys = {
  user: ["user"] as const,
  dailyGoal: ["daily-goal"] as const,
  courses: ["courses"] as const,
  unit: (lang: LangCode) => ["unit", lang] as const,
  dailyChallenge: (lang: LangCode) => ["daily-challenge", lang] as const,
};

export function useUser() {
  return useQuery({ queryKey: queryKeys.user, queryFn: api.getUser });
}

export function useDailyGoal() {
  return useQuery({ queryKey: queryKeys.dailyGoal, queryFn: api.getDailyGoal });
}

export function useCourses() {
  return useQuery({ queryKey: queryKeys.courses, queryFn: api.getCourses });
}

export function useStartCourse() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (code: LangCode) => api.startCourse(code),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: queryKeys.courses }),
  });
}

export function useUnit(lang: LangCode) {
  return useQuery({ queryKey: queryKeys.unit(lang), queryFn: () => api.getUnit(lang) });
}

export function useDailyChallenge(lang: LangCode) {
  return useQuery({
    queryKey: queryKeys.dailyChallenge(lang),
    queryFn: () => api.getDailyChallenge(),
  });
}
