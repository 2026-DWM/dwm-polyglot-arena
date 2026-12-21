"use client";

import { useQueryClient } from "@tanstack/react-query";
import { Clock } from "lucide-react";
import Link from "next/link";
import { useParams } from "next/navigation";
import { useEffect, useState } from "react";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { Pill } from "@/components/ui/pill";
import { es } from "@/i18n/es";
import { api } from "@/lib/api";
import type { ExamResult, ExamStart, LangCode } from "@/lib/api/types";
import { cn } from "@/lib/cn";

function formatTimer(seconds: number): string {
  const safe = Math.max(0, seconds);
  const mins = Math.floor(safe / 60);
  const secs = safe % 60;
  return `${String(mins).padStart(2, "0")}:${String(secs).padStart(2, "0")}`;
}

function getQuestionKind(prompt: string, options: string[]): string {
  if (prompt.includes("_____") || /completa/i.test(prompt)) return "Huecos";
  if (/cómo se dice/i.test(prompt)) return "Inversa";
  if (options.length === 2) return "V / F";
  return "Traducción";
}

export default function ExamenPage() {
  const params = useParams<{ lang: LangCode; unitNumber: string }>();
  const lang = params.lang;
  const unitNumber = Number(params.unitNumber);
  const queryClient = useQueryClient();

  const [exam, setExam] = useState<ExamStart | null>(null);
  const [answers, setAnswers] = useState<Record<string, number>>({});
  const [secondsLeft, setSecondsLeft] = useState(0);
  const [result, setResult] = useState<ExamResult | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [pending, setPending] = useState(false);

  useEffect(() => {
    if (!exam || result) return;
    const id = window.setInterval(() => {
      const remaining = Math.round((new Date(exam.expiresAt).getTime() - Date.now()) / 1000);
      setSecondsLeft(Math.max(0, remaining));
    }, 1000);
    return () => window.clearInterval(id);
  }, [exam, result]);

  async function handleStart() {
    setPending(true);
    setError(null);
    try {
      const started = await api.startUnitExam(lang, unitNumber);
      setExam(started);
      setAnswers({});
      setResult(null);
      setSecondsLeft(started.timeLimitSeconds);
    } catch (err) {
      setError(err instanceof Error ? err.message : es.common.apiOfflineHint);
    } finally {
      setPending(false);
    }
  }

  async function handleSubmit() {
    if (!exam) return;
    setPending(true);
    setError(null);
    try {
      const payload = Object.entries(answers).map(([questionId, selectedOptionIndex]) => ({
        questionId,
        selectedOptionIndex,
      }));
      const res = await api.submitExam(exam.attemptId, payload);
      setResult(res);
      await queryClient.invalidateQueries();
    } catch (err) {
      setError(err instanceof Error ? err.message : es.common.apiOfflineHint);
    } finally {
      setPending(false);
    }
  }

  const answeredCount = exam ? Object.keys(answers).length : 0;
  const totalQuestions = exam?.questions.length ?? 0;

  return (
    <div className="mx-auto max-w-[820px] px-10 pt-8 pb-16 max-[860px]:px-4 max-[860px]:pt-5">
      <div className="mb-5 flex flex-wrap items-center justify-between gap-3">
        <div>
          <h2 className="text-[22px] font-bold">{es.exam.title}</h2>
          <p className="text-sm text-text2">{es.exam.subtitle(unitNumber)}</p>
        </div>
        {exam && !result ? (
          <Pill tone="yellow" icon={Clock}>
            {es.exam.timeLeft(formatTimer(secondsLeft))}
          </Pill>
        ) : null}
      </div>

      {error ? (
        <Card className="mb-5 border-error p-4">
          <p className="text-sm font-semibold text-error">{error}</p>
        </Card>
      ) : null}

      {!exam && !result ? (
        <Card>
          <p className="text-[15px] text-text2">{es.exam.noPenalty}</p>
          <div className="mt-5 flex flex-wrap gap-3">
            <Button disabled={pending} onClick={handleStart}>
              {es.exam.start}
            </Button>
            <Link
              href={`/${lang}/actividades`}
              className="inline-flex h-11 items-center rounded-md border border-border px-4 text-[15px] font-semibold text-text no-underline transition-colors hover:border-text2"
            >
              {es.common.backToRoute}
            </Link>
          </div>
        </Card>
      ) : null}

      {exam && !result ? (
        <div className="flex flex-col gap-4">
          <div className="flex flex-wrap items-center justify-between gap-2 text-[13px] font-semibold text-text2">
            <span>{es.exam.passThreshold(exam.passPercent)}</span>
            <span>
              Respondidas: {answeredCount} / {totalQuestions}
            </span>
          </div>

          {exam.questions.map((question, qIndex) => {
            const kind = getQuestionKind(question.prompt, question.options);
            return (
              <Card key={question.id}>
                <div className="flex items-center justify-between gap-2">
                  <p className="text-[13px] font-semibold text-text2">
                    {es.exam.questionOf(qIndex + 1, exam.questions.length)}
                  </p>
                  <span className="inline-flex rounded-full border border-border bg-bg px-2.5 py-0.5 text-[11px] font-semibold text-text2">
                    {kind}
                  </span>
                </div>

                <div dir={exam.direction === "rtl" ? "rtl" : undefined} className="mt-2">
                  <p className="font-display text-[22px] font-bold text-text">{question.prompt}</p>
                  {question.auxiliaryReading ? (
                    <p className="text-sm text-text2">{question.auxiliaryReading}</p>
                  ) : null}
                </div>

                <div className="mt-4 grid grid-cols-2 gap-2 max-[520px]:grid-cols-1">
                  {question.options.map((option, optIdx) => {
                    const selected = answers[question.id] === optIdx;
                    return (
                      <button
                        key={`${question.id}-${optIdx}`}
                        type="button"
                        onClick={() => setAnswers((prev) => ({ ...prev, [question.id]: optIdx }))}
                        className={cn(
                          "min-h-11 rounded-md border px-4 py-2 text-left text-[15px] font-medium transition-colors",
                          selected
                            ? "border-cta bg-cta text-cta-text"
                            : "border-border bg-surface text-text hover:border-text2",
                        )}
                      >
                        {option}
                      </button>
                    );
                  })}
                </div>
              </Card>
            );
          })}

          <div className="flex flex-wrap items-center gap-3">
            <Button disabled={pending || answeredCount === 0} onClick={handleSubmit}>
              {es.exam.submit}
            </Button>
            {answeredCount < totalQuestions ? (
              <span className="text-sm text-text2">
                Quedan {totalQuestions - answeredCount} preguntas sin responder.
              </span>
            ) : null}
          </div>
        </div>
      ) : null}

      {result ? (
        <Card tone={result.outcome === "Aprobado" ? "yellow" : "surface"}>
          <h3 className="text-[22px] font-bold">
            {result.outcome === "Aprobado"
              ? es.exam.passed
              : result.outcome === "Expirado"
                ? es.exam.expired
                : es.exam.failed}
          </h3>
          <p className="mt-1 text-[15px] font-semibold">
            {es.exam.score(result.scorePercent, result.correctCount, result.totalQuestions)}
          </p>
          {result.outcome === "Aprobado" ? (
            <div className="mt-3 flex flex-wrap gap-2">
              <Pill tone="pink">+{result.awardedXp} XP</Pill>
              <Pill tone="pink">+{result.awardedCredits} créditos</Pill>
            </div>
          ) : (
            <p className="mt-2 text-sm text-text2">{es.exam.noPenalty}</p>
          )}
          {result.unitUnlocked && result.unlockedUnitNumber ? (
            <p className="mt-3 font-semibold">{es.exam.unlockedNext(result.unlockedUnitNumber)}</p>
          ) : null}

          {result.weakPoints.length > 0 ? (
            <div className="mt-5 border-t border-border pt-4">
              <h4 className="text-[15px] font-bold">{es.exam.weakPoints}</h4>
              <ul className="mt-2 space-y-1 text-sm">
                {result.weakPoints.map((wp) => (
                  <li key={wp.cardId}>
                    <b>{wp.front}</b> — {wp.back}
                    {wp.auxiliaryReading ? ` (${wp.auxiliaryReading})` : ""}
                  </li>
                ))}
              </ul>
            </div>
          ) : null}

          <div className="mt-6 flex flex-wrap gap-3">
            <Link
              href={`/${lang}/actividades`}
              className="inline-flex h-11 items-center rounded-md bg-cta px-5 text-[15px] font-semibold text-cta-text no-underline transition-colors hover:bg-cta-hover"
            >
              {es.common.backToRoute}
            </Link>
            {result.outcome !== "Aprobado" ? (
              <Button variant="secondary" onClick={handleStart}>
                {es.common.retry}
              </Button>
            ) : null}
          </div>
        </Card>
      ) : null}
    </div>
  );
}