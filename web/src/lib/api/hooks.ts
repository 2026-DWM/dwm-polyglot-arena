"use client";

import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { api } from ".";
import { queryKeys } from "./keys";
import type { LangCode, ReviewRating, UpdateUserSettingsPayload } from "./types";

export function useUser() {
  return useQuery({ queryKey: queryKeys.user, queryFn: api.getUser });
}

export function useSettings() {
  return useQuery({ queryKey: queryKeys.settings, queryFn: api.getSettings });
}

export function useUpdateSettings() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (payload: UpdateUserSettingsPayload) => api.updateSettings(payload),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: queryKeys.settings });
      queryClient.invalidateQueries({ queryKey: queryKeys.dailyGoal });
      queryClient.invalidateQueries({ queryKey: queryKeys.ranking("en") });
    },
  });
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
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: queryKeys.courses });
      queryClient.invalidateQueries({ queryKey: queryKeys.profile });
    },
  });
}

export function useUnit(lang: LangCode) {
  return useQuery({ queryKey: queryKeys.unit(lang), queryFn: () => api.getUnit(lang) });
}

export function useDailyChallenge(lang: LangCode) {
  return useQuery({
    queryKey: queryKeys.dailyChallenge(lang),
    queryFn: () => api.getDailyChallenge(lang),
  });
}

export function useSubmitDailyChallenge(lang: LangCode) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (answerTokens: string[]) => api.submitDailyChallenge(lang, answerTokens),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: queryKeys.dailyChallenge(lang) });
      queryClient.invalidateQueries({ queryKey: queryKeys.dailyGoal });
      queryClient.invalidateQueries({ queryKey: queryKeys.user });
      queryClient.invalidateQueries({ queryKey: queryKeys.profile });
    },
  });
}

export function useStudyQueue(lessonId: string) {
  return useQuery({
    queryKey: queryKeys.studyQueue(lessonId),
    queryFn: () => api.getStudyQueue(lessonId),
  });
}

export function useSubmitReview(lessonId: string) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (vars: { cardId: string; rating: ReviewRating; responseTimeMs: number }) =>
      api.submitReview(lessonId, vars.cardId, vars.rating, vars.responseTimeMs),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: queryKeys.dailyGoal });
      queryClient.invalidateQueries({ queryKey: queryKeys.user });
      queryClient.invalidateQueries({ queryKey: queryKeys.profile });
    },
  });
}

export function useCompleteLesson(lang: LangCode, lessonId: string) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: () => api.completeLesson(lessonId),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: queryKeys.unit(lang) });
      queryClient.invalidateQueries({ queryKey: queryKeys.courses });
      queryClient.invalidateQueries({ queryKey: queryKeys.dailyGoal });
      queryClient.invalidateQueries({ queryKey: queryKeys.user });
      queryClient.invalidateQueries({ queryKey: queryKeys.profile });
    },
  });
}

export function useMatching(lessonId: string) {
  return useQuery({
    queryKey: queryKeys.matching(lessonId),
    queryFn: () => api.getMatching(lessonId),
  });
}

export function useSentenceBuilder(lessonId: string) {
  return useQuery({
    queryKey: queryKeys.sentenceBuilder(lessonId),
    queryFn: () => api.getSentenceBuilder(lessonId),
  });
}

export function useTracing(lessonId: string) {
  return useQuery({
    queryKey: queryKeys.tracing(lessonId),
    queryFn: () => api.getTracing(lessonId),
  });
}

export function useRanking(lang: LangCode) {
  return useQuery({
    queryKey: queryKeys.ranking(lang),
    queryFn: () => api.getRanking(lang),
  });
}

export function useStore() {
  return useQuery({ queryKey: queryKeys.store, queryFn: api.getStore });
}

export function usePurchaseItem() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (itemId: string) => api.purchaseItem(itemId),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: queryKeys.store });
      queryClient.invalidateQueries({ queryKey: queryKeys.user });
      queryClient.invalidateQueries({ queryKey: queryKeys.profile });
    },
  });
}

export function useProfile() {
  return useQuery({ queryKey: queryKeys.profile, queryFn: api.getProfile });
}
