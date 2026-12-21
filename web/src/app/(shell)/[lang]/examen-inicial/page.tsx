"use client";

import { useQueryClient } from "@tanstack/react-query";
import { Check, ChevronLeft, ChevronRight, RotateCcw } from "lucide-react";
import Link from "next/link";
import { useParams } from "next/navigation";
import { useState } from "react";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { ProgressBar } from "@/components/ui/progress-bar";
import { api } from "@/lib/api";
import { useCourses } from "@/lib/api/hooks";
import type { PlacementResult, PlacementStart } from "@/lib/api/placement-types";
import type { LangCode } from "@/lib/api/types";
import { cn } from "@/lib/cn";

export default function ExamenInicialPage() {
  const params = useParams<{ lang: LangCode }>();
  const lang = params.lang;
  const queryClient = useQueryClient();
  const { data: courses } = useCourses();
  const course = courses?.find((c) => c.code === lang);

  const [attempt, setAttempt] = useState<PlacementStart | null>(null);
  const [answers, setAnswers] = useState<Record<string, number>>({});
  const [index, setIndex] = useState(0);
  const [applyPlacement, setApplyPlacement] = useState(true);
  const [result, setResult] = useState<PlacementResult | null>(null);
  const [loading, setLoading] = useState(false);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  async function startExam() {
    setLoading(true);
    setError(null);
    setResult(null);
    setAnswers({});
    setIndex(0);
    try {
      const started = await api.startPlacementExam(lang);
      setAttempt(started);
    } catch (err) {
      setError(
        err instanceof Error
          ? err.message
          : "No se pudo iniciar el examen inicial. Comprueba que la API esté en marcha.",
      );
    } finally {
      setLoading(false);
    }
  }

  async function submitExam() {
    if (!attempt) return;
    setSubmitting(true);
    setError(null);
    try {
      const payload = Object.entries(answers).map(([questionId, selectedOptionIndex]) => ({
        questionId,
        selectedOptionIndex,
      }));
      const res = await api.submitPlacementExam(lang, attempt.attemptId, payload, applyPlacement);
      setResult(res);
      await queryClient.invalidateQueries();
    } catch (err) {
      setError(
        err instanceof Error
          ? err.message
          : "No se pudo corregir el examen inicial. Inténtalo de nuevo.",
      );
    } finally {
      setSubmitting(false);
    }
  }

  const courseName = attempt?.courseTitle ?? course?.title ?? course?.name ?? lang.toUpperCase();

  return (
    <div className="mx-auto max-w-[820px] px-10 pt-8 pb-16 max-[860px]:px-4 max-[860px]:pt-5">
      <div className="mb-5 flex flex-wrap items-center justify-between gap-3">
        <div>
          <h2 className="font-display text-[24px] font-bold text-text">Examen inicial</h2>
          <p className="text-sm text-text2">{courseName}</p>
        </div>
        <Link
          href={`/${lang}/actividades`}
          className="inline-flex h-11 items-center rounded-md border border-border px-4 text-[14px] font-semibold text-text no-underline transition-colors hover:border-text2"
        >
          Volver a actividades
        </Link>
      </div>

      {error ? (
        <Card className="mb-5 border-rose-600 bg-rose-50 text-rose-950">
          <p className="text-sm font-semibold">{error}</p>
        </Card>
      ) : null}

      {!attempt && !result ? (
        <Card className="flex flex-col gap-4">
          <p className="text-[15px] text-text">
            Responde unas preguntas breves para detectar tu nivel en <strong>{courseName}</strong> y
            recomendarte la unidad de inicio adecuada.
          </p>
          <p className="text-sm text-text2">
            Sin límite de tiempo. Al finalizar verás tu acierto por unidad y podrás empezar desde el
            punto recomendado.
          </p>

          <label className="flex items-center gap-2.5 text-sm text-text">
            <input
              type="checkbox"
              checked={applyPlacement}
              onChange={(e) => setApplyPlacement(e.target.checked)}
              className="size-4 accent-cta"
            />
            Aplicar automáticamente la unidad recomendada al curso
          </label>

          <div>
            <Button type="button" disabled={loading} onClick={startExam}>
              {loading ? "Preparando examen..." : "Empezar examen inicial"}
            </Button>
          </div>
        </Card>
      ) : null}

      {attempt && !result ? (() => {
        const questions = attempt.questions;
        const current = questions[index];
        const answeredCount = Object.keys(answers).length;
        const isLast = index >= questions.length - 1;
        const isRtl = attempt.direction === "rtl";
        const selected = current ? answers[current.id] : undefined;

        return (
          <Card className="flex flex-col gap-5">
            <div className="flex flex-col gap-2">
              <div className="flex flex-wrap items-center justify-between gap-2 text-sm text-text2">
                <span>
                  Pregunta {index + 1} de {questions.length} · Unidad {current.unitNumber}
                </span>
                <span>Respondidas: {answeredCount} / {questions.length}</span>
              </div>
              <ProgressBar
                value={answeredCount}
                max={questions.length}
                tone="cta"
                size="sm"
                label="Progreso del examen inicial"
              />
            </div>

            <div dir={isRtl ? "rtl" : undefined} className="rounded-md border border-border bg-bg p-5">
              <span className="mb-2 inline-flex rounded-full border border-border bg-surface px-2.5 py-0.5 text-[11px] font-semibold uppercase tracking-wide text-text2">
                {current.prompt.startsWith("Completa el hueco:")
                  ? "Completar frase"
                  : current.prompt.startsWith("¿Cómo se dice")
                    ? "Traducción inversa"
                    : current.options.length === 2
                      ? "Verdadero o falso"
                      : "Traducción"}
              </span>
              <p className="font-display text-[24px] font-bold text-text">{current.prompt}</p>
              {current.auxiliaryReading ? (
                <p className="mt-1 text-[15px] text-text2">{current.auxiliaryReading}</p>
              ) : null}
            </div>

            <div className="grid grid-cols-1 gap-2.5 sm:grid-cols-2">
              {current.options.map((opt, optIdx) => {
                const picked = selected === optIdx;
                return (
                  <button
                    key={`${current.id}-${optIdx}`}
                    type="button"
                    onClick={() => setAnswers((prev) => ({ ...prev, [current.id]: optIdx }))}
                    className={cn(
                      "min-h-12 rounded-md border px-4 py-3 text-left text-[15px] font-medium transition-colors",
                      picked
                        ? "border-cta bg-cta text-cta-text"
                        : "border-border bg-surface text-text hover:border-text2",
                    )}
                  >
                    {opt}
                  </button>
                );
              })}
            </div>

            <div className="flex flex-wrap items-center justify-between gap-3 pt-1">
              <button
                type="button"
                disabled={index === 0}
                onClick={() => setIndex((i) => Math.max(0, i - 1))}
                className="inline-flex h-11 items-center gap-1.5 rounded-md border border-border bg-surface px-4 text-sm font-semibold text-text hover:border-text2 disabled:opacity-40"
              >
                <ChevronLeft size={16} aria-hidden="true" />
                Anterior
              </button>

              {isLast ? (
                <Button type="button" disabled={submitting || answeredCount === 0} onClick={submitExam}>
                  {submitting ? "Corrigiendo..." : "Corregir examen"}
                </Button>
              ) : (
                <Button type="button" onClick={() => setIndex((i) => Math.min(questions.length - 1, i + 1))}>
                  <span className="inline-flex items-center gap-1.5">
                    Siguiente
                    <ChevronRight size={16} aria-hidden="true" />
                  </span>
                </Button>
              )}
            </div>

            {answeredCount < questions.length && isLast ? (
              <p className="text-xs text-text2">
                Te quedan {questions.length - answeredCount} preguntas sin responder (puedes volver con «Anterior» o corregir ya).
              </p>
            ) : null}
          </Card>
        );
      })() : null}

      {result ? (
        <div className="flex flex-col gap-5">
          <Card className="flex flex-col gap-3">
            <p className="inline-flex items-center gap-2 text-sm font-semibold text-emerald-700">
              <Check size={16} aria-hidden="true" />
              Examen inicial corregido
            </p>
            <p className="font-display text-[34px] font-bold text-text">
              {result.scorePercent}% ({result.correctCount} / {result.totalQuestions})
            </p>
            <p className="text-[15px] text-text">
              Nivel recomendado: <strong>{result.recommendedLevel}</strong> · Unidad{" "}
              <strong>{result.recommendedUnitNumber}</strong> ({result.recommendedUnitTitle})
            </p>
            <p className="text-sm text-text2">
              {result.appliedToCourse
                ? "Tu ruta se ha actualizado a tu nivel recomendado."
                : "La ruta no se ha modificado (modo solo consulta)."}
              {result.awardedXp > 0 ? ` · +${result.awardedXp} XP` : ""}
            </p>

            <div className="mt-2 flex flex-wrap gap-3">
              <Link
                href={`/${lang}/actividades`}
                className="inline-flex h-11 items-center rounded-md bg-cta px-5 text-[15px] font-semibold text-cta-text no-underline transition-colors hover:bg-cta-hover"
              >
                Ir a mi nivel
              </Link>
              <button
                type="button"
                onClick={startExam}
                className="inline-flex h-11 items-center gap-2 rounded-md border border-border bg-surface px-4 text-sm font-semibold text-text hover:border-text2"
              >
                <RotateCcw size={16} aria-hidden="true" />
                Repetir examen
              </button>
            </div>
          </Card>

          <Card className="flex flex-col gap-3">
            <h3 className="text-base font-bold text-text">Desglose por nivel</h3>
            <div className="flex flex-col gap-3">
              {result.breakdown.map((b) => (
                <div key={b.unitNumber} className="flex flex-col gap-1">
                  <div className="flex items-center justify-between text-sm">
                    <span className="font-medium text-text">
                      Unidad {b.unitNumber}: {b.unitTitle}
                    </span>
                    <span className="text-text2">
                      {b.correctCount} / {b.totalCount}
                    </span>
                  </div>
                  <ProgressBar
                    value={b.correctCount}
                    max={Math.max(1, b.totalCount)}
                    tone="cta"
                    size="sm"
                    label={`Unidad ${b.unitNumber}`}
                  />
                </div>
              ))}
            </div>
          </Card>
        </div>
      ) : null}
    </div>
  );
}