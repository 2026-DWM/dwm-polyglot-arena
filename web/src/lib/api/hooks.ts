"use client";

import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { api } from ".";
import { queryKeys } from "./keys";
import type { LangCode } from "./types";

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
