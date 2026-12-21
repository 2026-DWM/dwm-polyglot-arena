"use client";

import { CheckCircle2, Lightbulb, RotateCcw } from "lucide-react";
import Link from "next/link";
import { useEffect, useState } from "react";
import { useCurrentLang } from "@/components/shell/shell-context";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { Pill } from "@/components/ui/pill";
import { es } from "@/i18n/es";
import { useDailyChallenge, useSubmitDailyChallenge } from "@/lib/api/hooks";
import type { DailyChallengeResult } from "@/lib/api/types";

function shuffleTokensIfOrdered(tokens: string[]): string[] {
  if (tokens.length <= 2) return tokens;
  const copy = [...tokens];
  for (let attempt = 0; attempt < 6; attempt++) {
    for (let i = copy.length - 1; i > 0; i--) {
      const j = Math.floor(Math.random() * (i + 1));
      [copy[i], copy[j]] = [copy[j], copy[i]];
    }
    const sameOrder = copy.every((t, idx) => t === tokens[idx]);
    if (!sameOrder) return copy;
  }
  return copy;
}
function getMadridDateKey(now = new Date()): string {
  return new Intl.DateTimeFormat("en-CA", {
    timeZone: "Europe/Madrid",
    year: "numeric",
    month: "2-digit",
    day: "2-digit",
  }).format(now);
}
function formatTimeUntilMidnight(now = new Date()): string {
  const nextMidnight = new Date(now);
  nextMidnight.setHours(24, 0, 0, 0);
  const diffMs = Math.max(0, nextMidnight.getTime() - now.getTime());
  const totalMinutes = Math.floor(diffMs / 60000);
  const hours = Math.floor(totalMinutes / 60);
  const minutes = totalMinutes % 60;
  return `${hours}h ${minutes}m`;
}
export default function ProblemadeldiaPage() {
  const lang = useCurrentLang();
  const { data: challenge, isLoading, error } = useDailyChallenge(lang);
  const submit = useSubmitDailyChallenge(lang);
  const [selectedIndexes, setSelectedIndexes] = useState<number[]>([]);
  const [result, setResult] = useState<DailyChallengeResult | null>(null);
    const todayKey = getMadridDateKey();
  const storageKey = `polyglot_daily_done_${lang}_${todayKey}`;
  const [completedLocally, setCompletedLocally] = useState<boolean>(false);

  useEffect(() => {
    try {
      setCompletedLocally(window.localStorage.getItem(storageKey) === "1");
    } catch {}
  }, [storageKey]);

  useEffect(() => {
    if (result?.correct) {
      setCompletedLocally(true);
      try {
        window.localStorage.setItem(storageKey, "1");
      } catch {}
    }
  }, [result, storageKey]);

const effectiveCompletedToday = Boolean(challenge?.completedToday || result?.correct || completedLocally);
  const [remainingUntilReset, setRemainingUntilReset] = useState(() => formatTimeUntilMidnight());

  useEffect(() => {
    const timer = window.setInterval(() => {
      setRemainingUntilReset(formatTimeUntilMidnight());
    }, 60000);
    return () => window.clearInterval(timer);
  }, []);

  const tokens = challenge?.tokens ?? [];
  const isRtl = challenge?.direction === "rtl";

  function toggleToken(index: number) {
    setResult(null);
    setSelectedIndexes((prev) =>
      prev.includes(index) ? prev.filter((item) => item !== index) : [...prev, index],
    );
  }

  async function handleSubmit() {
    const answerTokens = selectedIndexes.map((idx) => tokens[idx] ?? "");
    const res = await submit.mutateAsync(answerTokens);
    setResult(res);
  }

  return (
    <div className="mx-auto max-w-[780px] px-10 pt-8 pb-16 max-[860px]:px-4 max-[860px]:pt-5">
      {isLoading ? <p className="text-text2">{es.common.loading}</p> : null}

      {error ? (
        <Card>
          <h2 className="text-lg font-bold">{es.common.errorTitle}</h2>
          <p className="mt-1 text-sm text-text2">{es.common.apiOfflineHint}</p>
        </Card>
      ) : null}

      {challenge ? (
        <div className="flex flex-col gap-5">
          <Card tone="yellow">
            <div className="flex flex-wrap items-center justify-between gap-3">
              <span className="inline-flex items-center gap-2 text-[13px] font-semibold">
                <Lightbulb size={18} strokeWidth={1.6} aria-hidden="true" />
                {es.home.dailyProblem}
              </span>
              {effectiveCompletedToday ? (
                <span className="inline-flex items-center gap-1.5 rounded-full bg-on-pastel px-3 py-1 text-[13px] font-semibold text-yellow">
                  <CheckCircle2 size={16} strokeWidth={1.6} aria-hidden="true" />
                  Ya has completado el reto del día · Nuevo reto en {remainingUntilReset} (a partir de las 00:00)
                </span>
              ) : null}
            </div>
            <h2 className="mt-3 text-[24px] font-bold max-[860px]:text-[20px]">
              {challenge.title}
            </h2>
            <p className="mt-1 text-[15px] opacity-85">
              {es.dailyProblem.subtitle(challenge.minutes, challenge.rewardXp)}
            </p>
          </Card>

          <Card>
            <p className="text-[15px] font-medium text-text">
              {challenge.prompt ?? challenge.translation}
            </p>

            {/* Zona de respuesta */}
            <div
              dir={isRtl ? "rtl" : undefined}
              className={`mt-5 flex min-h-16 flex-wrap items-center gap-2 rounded-md border border-border bg-bg p-3 ${effectiveCompletedToday ? "opacity-60" : ""}`}
            >
              {selectedIndexes.length === 0 ? (
                <span className="text-sm text-text2">{es.dailyProblem.selectedPlaceholder}</span>
              ) : (
                selectedIndexes.map((tokenIdx) => (
                  <button
                    key={`selected-${tokenIdx}`}
                    type="button"
                    disabled={effectiveCompletedToday} onClick={() => { if (!effectiveCompletedToday) toggleToken(tokenIdx); }}
                    className="inline-flex h-11 items-center rounded-md border border-cta bg-cta px-4 text-[15px] font-semibold text-cta-text transition-colors hover:bg-cta-hover"
                  >
                    {tokens[tokenIdx]}
                  </button>
                ))
              )}
            </div>

            {/* Fichas disponibles */}
            <div dir={isRtl ? "rtl" : undefined} className={`mt-4 flex flex-wrap gap-2 ${effectiveCompletedToday ? "pointer-events-none opacity-50 select-none" : ""}`}>
              {tokens.map((token, idx) => {
                const used = selectedIndexes.includes(idx);
                return (
                  <button
                    key={`token-${idx}`}
                    type="button"
                    disabled={used || effectiveCompletedToday}
                    onClick={() => toggleToken(idx)}
                    className="inline-flex h-11 items-center rounded-md border border-border bg-surface px-4 text-[15px] font-medium text-text transition-colors hover:border-text2 disabled:cursor-not-allowed disabled:border-transparent disabled:bg-disabled-bg disabled:text-disabled-text"
                  >
                    {token}
                  </button>
                );
              })}
            </div>

            <div className="mt-6 flex flex-wrap gap-3">
              <Button
                disabled={effectiveCompletedToday || selectedIndexes.length === 0 || submit.isPending}
                onClick={handleSubmit}
              >
                {es.dailyProblem.check}
              </Button>
              <Button
                variant="secondary"
                disabled={effectiveCompletedToday || selectedIndexes.length === 0}
                onClick={() => {
                  setSelectedIndexes([]);
                  setResult(null);
                }}
              >
                <RotateCcw size={18} strokeWidth={1.6} aria-hidden="true" />
                {es.dailyProblem.clear}
              </Button>
            </div>

            {result ? (
              <div className="mt-5 rounded-md border border-border bg-bg p-4">
                <p
                  className={
                    result.correct
                      ? "font-semibold text-text"
                      : "font-semibold text-error"
                  }
                >
                  {result.explanation}
                </p>
                {result.correct && !result.alreadyCompleted ? (
                  <div className="mt-3 flex flex-wrap gap-2">
                    <Pill tone="yellow">+{result.awardedXp} XP</Pill>
                    <Pill tone="pink">+{result.awardedCredits} créditos</Pill>
                  </div>
                ) : null}
                {result.alreadyCompleted ? (
                  <p className="mt-2 text-sm text-text2">{es.dailyProblem.alreadyDone}</p>
                ) : null}
              </div>
            ) : null}

            {submit.error ? (
              <p className="mt-4 text-sm font-medium text-error">{submit.error.message}</p>
            ) : null}
          </Card>

          <div>
            <Link
              href={`/${lang}/actividades`}
              className="inline-flex h-11 items-center rounded-md border border-border px-4 text-[15px] font-semibold text-text no-underline transition-colors hover:border-text2"
            >
              {es.common.backToRoute}
            </Link>
          </div>
        </div>
      ) : null}
    </div>
  );
}
