import { dehydrate, type DehydratedState } from "@tanstack/react-query";
import { api } from ".";
import { queryKeys } from "./keys";
import { getQueryClient } from "./query-client";
import { LANG_CODES } from "./types";

/**
 * Precarga en el servidor los datos que usa el shell y las pantallas, y los devuelve
 * deshidratados para el cliente.
 */
export async function getDehydratedState(): Promise<DehydratedState> {
  const queryClient = getQueryClient();
  await Promise.all([
    queryClient.prefetchQuery({ queryKey: queryKeys.user, queryFn: api.getUser }),
    queryClient.prefetchQuery({ queryKey: queryKeys.dailyGoal, queryFn: api.getDailyGoal }),
    queryClient.prefetchQuery({ queryKey: queryKeys.courses, queryFn: api.getCourses }),
    ...LANG_CODES.flatMap((lang) => [
      queryClient.prefetchQuery({
        queryKey: queryKeys.unit(lang),
        queryFn: () => api.getUnit(lang),
      }),
      queryClient.prefetchQuery({
        queryKey: queryKeys.dailyChallenge(lang),
        queryFn: () => api.getDailyChallenge(lang),
      }),
    ]),
  ]);
  return dehydrate(queryClient);
}
