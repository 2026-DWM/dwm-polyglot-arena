"use client";

import { Eye, EyeOff, RotateCcw, Volume2 } from "lucide-react";
import Link from "next/link";
import { useParams } from "next/navigation";
import { useEffect, useRef, useState, type PointerEvent } from "react";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { Pill } from "@/components/ui/pill";
import { ProgressBar } from "@/components/ui/progress-bar";
import { es } from "@/i18n/es";
import {
  useCompleteLesson,
  useCourses,
  useMatching,
  useSentenceBuilder,
  useStudyQueue,
  useSubmitReview,
  useTracing,
} from "@/lib/api/hooks";
import type {
  CompleteLessonResult,
  LangCode,
  ReviewRating,
  StudyCard,
  TracingItem,
} from "@/lib/api/types";
import { cn } from "@/lib/cn";

import {
  AnagramPanel,
  ClozePanel,
  DictationPanel,
  MemoryPanel,
  QuizPanel,
  TrueFalsePanel,
} from "@/components/actividades/extra-activities";

type StudyTab = "matching" | "sentences" | "quiz" | "cloze" | "dictation" | "trueFalse" | "memory" | "anagram" | "tracing";

const RATINGS: ReviewRating[] = ["OtraVez", "Dificil", "Bien", "Facil"];

function speak(text: string, langCode: string, onUnavailable: () => void) {
  if (typeof window === "undefined" || !("speechSynthesis" in window)) {
    onUnavailable();
    return;
  }
  const utterance = new SpeechSynthesisUtterance(text);
  utterance.lang = langCode;
  window.speechSynthesis.cancel();
  window.speechSynthesis.speak(utterance);
}

function getTimestamp(): number {
  return Date.now();
}

function FlashcardsPanel({
  cards,
  lessonId,
  lang,
  isRtl,
  speechTag,
}: {
  cards: StudyCard[];
  lessonId: string;
  lang: LangCode;
  isRtl: boolean;
  speechTag: string;
}) {
  const submitReview = useSubmitReview(lessonId);
  const completeLesson = useCompleteLesson(lang, lessonId);
  const [index, setIndex] = useState(0);
  const [flipped, setFlipped] = useState(false);
  const [voiceWarning, setVoiceWarning] = useState(false);
  const [doneResult, setDoneResult] = useState<CompleteLessonResult | null>(null);
  const startedAt = useRef<number>(0);

  useEffect(() => {
    startedAt.current = getTimestamp();
  }, [index]);

  const current = cards[index];

  if (doneResult) {
    return (
      <Card tone="yellow">
        <h2 className="text-[22px] font-bold">{es.study.lessonCompleted}</h2>
        <p className="mt-1 text-[15px]">
          {es.study.lessonCompletedHint(doneResult.awardedXp, doneResult.awardedCredits)}
        </p>
        <div className="mt-5 flex flex-wrap gap-3">
          <Link
            href={`/${lang}/actividades`}
            className="inline-flex h-11 items-center rounded-md bg-on-pastel px-5 text-[15px] font-semibold text-yellow no-underline transition-opacity hover:opacity-90"
          >
            {es.common.backToRoute}
          </Link>
        </div>
      </Card>
    );
  }

  if (!current) {
    return (
      <Card>
        <p className="text-[15px] text-text2">{es.study.emptyQueue}</p>
        <Button
          className="mt-4"
          disabled={completeLesson.isPending}
          onClick={async () => setDoneResult(await completeLesson.mutateAsync())}
        >
          {es.study.completeLesson}
        </Button>
      </Card>
    );
  }

  async function handleRate(rating: ReviewRating) {
    const elapsed = startedAt.current > 0 ? Math.max(0, getTimestamp() - startedAt.current) : 0;
    await submitReview.mutateAsync({ cardId: current.id, rating, responseTimeMs: elapsed });
    setFlipped(false);
    setVoiceWarning(false);
    if (index + 1 < cards.length) {
      setIndex(index + 1);
    } else {
      setDoneResult(await completeLesson.mutateAsync());
    }
  }

  return (
    <div className="flex flex-col gap-5">
      <div className="flex items-center justify-between gap-4">
        <span className="text-[13px] font-semibold text-text2">
          {es.study.cardProgress(index + 1, cards.length)}
        </span>
        {current.isWeak ? <Pill tone="pink">{es.study.weakTag}</Pill> : null}
      </div>

      <ProgressBar
        value={index + 1}
        max={cards.length}
        tone="pink"
        label={es.study.cardProgress(index + 1, cards.length)}
      />

      <Card className="flex min-h-[260px] flex-col items-center justify-center gap-3 text-center">
        <div dir={isRtl ? "rtl" : undefined}>
          <p className="font-display text-[36px] leading-tight font-extrabold text-text max-[520px]:text-[28px]">
            {current.front}
          </p>
          {current.auxiliaryReading ? (
            <p className="mt-1 text-[16px] text-text2">{current.auxiliaryReading}</p>
          ) : null}
        </div>

        <Button
          variant="secondary"
          onClick={() => speak(current.front, speechTag, () => setVoiceWarning(true))}
          className="mt-2"
        >
          <Volume2 size={18} strokeWidth={1.6} aria-hidden="true" />
          {es.study.pronounce}
        </Button>

        {voiceWarning ? <p className="text-[13px] text-text2">{es.study.noVoice}</p> : null}

        {flipped ? (
          <div className="mt-4 w-full border-t border-border pt-4">
            <p className="font-display text-[22px] font-bold text-text">{current.back}</p>
            {current.exampleSentence ? (
              <p dir={isRtl ? "rtl" : undefined} className="mt-2 text-[15px] text-text">
                {current.exampleSentence}
              </p>
            ) : null}
            {current.exampleTranslation ? (
              <p className="mt-0.5 text-sm text-text2">{current.exampleTranslation}</p>
            ) : null}
          </div>
        ) : null}
      </Card>

      {!flipped ? (
        <Button onClick={() => setFlipped(true)} className="w-full">
          {es.study.showAnswer}
        </Button>
      ) : (
        <div className="flex flex-col gap-2">
          <p className="text-center text-[13px] font-semibold text-text2">{es.study.ratePrompt}</p>
          <div className="grid grid-cols-4 gap-2 max-[520px]:grid-cols-2">
            {RATINGS.map((rating) => (
              <Button
                key={rating}
                variant={rating === "Bien" ? "primary" : "secondary"}
                disabled={submitReview.isPending || completeLesson.isPending}
                onClick={() => handleRate(rating)}
              >
                {es.study.ratings[rating]}
              </Button>
            ))}
          </div>
        </div>
      )}
    </div>
  );
}

function MatchingPanel({ lessonId }: { lessonId: string }) {
  const { data } = useMatching(lessonId);
  const [selectedLeft, setSelectedLeft] = useState<string | null>(null);
  const [matchedIds, setMatchedIds] = useState<string[]>([]);
  const [errors, setErrors] = useState(0);

  if (!data) return <p className="text-text2">{es.common.loading}</p>;

  const isRtl = data.direction === "rtl";
  const allMatched = data.leftItems.length > 0 && matchedIds.length === data.leftItems.length;

  function selectRight(cardId: string) {
    if (!selectedLeft) return;
    if (selectedLeft === cardId) {
      setMatchedIds((prev) => (prev.includes(cardId) ? prev : [...prev, cardId]));
    } else {
      setErrors((prev) => prev + 1);
    }
    setSelectedLeft(null);
  }

  return (
    <Card>
      <div className="mb-4 flex flex-wrap items-center justify-between gap-2">
        <p className="text-sm text-text2">{es.study.matchingHint}</p>
        <span className="text-[13px] font-semibold text-text2">
          {es.study.matchingErrors(errors)}
        </span>
      </div>

      <div className="grid grid-cols-2 gap-3">
        <div dir={isRtl ? "rtl" : undefined} className="flex flex-col gap-2">
          {data.leftItems.map((item) => {
            const matched = matchedIds.includes(item.cardId);
            const active = selectedLeft === item.cardId;
            return (
              <button
                key={`left-${item.cardId}`}
                type="button"
                disabled={matched}
                onClick={() => setSelectedLeft(item.cardId)}
                className={cn(
                  "min-h-11 rounded-md border px-3 py-2 text-left text-[15px] font-medium transition-colors",
                  matched
                    ? "cursor-not-allowed border-transparent bg-pink text-on-pastel"
                    : active
                      ? "border-cta bg-cta text-cta-text"
                      : "border-border bg-surface text-text hover:border-text2",
                )}
              >
                <span className="block">{item.text}</span>
                {item.auxiliaryReading ? (
                  <span className="text-[12px] opacity-75">{item.auxiliaryReading}</span>
                ) : null}
              </button>
            );
          })}
        </div>

        <div className="flex flex-col gap-2">
          {data.rightItems.map((item) => {
            const matched = matchedIds.includes(item.cardId);
            return (
              <button
                key={`right-${item.cardId}`}
                type="button"
                disabled={matched}
                onClick={() => selectRight(item.cardId)}
                className={cn(
                  "min-h-11 rounded-md border px-3 py-2 text-left text-[15px] font-medium transition-colors",
                  matched
                    ? "cursor-not-allowed border-transparent bg-pink text-on-pastel"
                    : "border-border bg-surface text-text hover:border-text2",
                )}
              >
                {item.text}
              </button>
            );
          })}
        </div>
      </div>

      {allMatched ? (
        <div className="mt-5 flex flex-wrap items-center justify-between gap-3 rounded-md bg-yellow px-4 py-3 text-on-pastel">
          <span className="font-semibold">{es.study.matchingDone}</span>
          <Button
            variant="inverse"
            onClick={() => {
              setMatchedIds([]);
              setErrors(0);
              setSelectedLeft(null);
            }}
          >
            <RotateCcw size={16} strokeWidth={1.6} aria-hidden="true" />
            {es.common.retry}
          </Button>
        </div>
      ) : null}
    </Card>
  );
}

function SentencesPanel({ lessonId }: { lessonId: string }) {
  const { data } = useSentenceBuilder(lessonId);
  const [exIndex, setExIndex] = useState(0);
  const [selected, setSelected] = useState<number[]>([]);
  const [checked, setChecked] = useState<boolean | null>(null);

  if (!data) return <p className="text-text2">{es.common.loading}</p>;
  const exercise = data.exercises[exIndex];
  if (!exercise) {
    return (
      <Card>
        <p className="text-sm text-text2">{es.study.sentenceEmpty}</p>
      </Card>
    );
  }

  const isRtl = data.direction === "rtl";

  function check() {
    const attempt = selected.map((i) => exercise.shuffledTokens[i] ?? "");
    const ok =
      attempt.length === exercise.expectedOrder.length &&
      attempt.every((tok, idx) => tok === exercise.expectedOrder[idx]);
    setChecked(ok);
  }

  return (
    <Card>
      <p className="text-sm text-text2">{es.study.sentenceHint}</p>
      <p className="mt-3 font-display text-lg font-bold text-text">{exercise.translation}</p>

      <div
        dir={isRtl ? "rtl" : undefined}
        className="mt-4 flex min-h-14 flex-wrap items-center gap-2 rounded-md border border-border bg-bg p-3"
      >
        {selected.map((idx) => (
          <button
            key={`sel-${idx}`}
            type="button"
            onClick={() => {
              setChecked(null);
              setSelected((prev) => prev.filter((item) => item !== idx));
            }}
            className="inline-flex h-11 items-center rounded-md bg-cta px-3.5 text-[15px] font-semibold text-cta-text"
          >
            {exercise.shuffledTokens[idx]}
          </button>
        ))}
      </div>

      <div dir={isRtl ? "rtl" : undefined} className="mt-3 flex flex-wrap gap-2">
        {exercise.shuffledTokens.map((tok, idx) => (
          <button
            key={`tok-${idx}`}
            type="button"
            disabled={selected.includes(idx)}
            onClick={() => {
              setChecked(null);
              setSelected((prev) => [...prev, idx]);
            }}
            className="inline-flex h-11 items-center rounded-md border border-border bg-surface px-3.5 text-[15px] font-medium text-text hover:border-text2 disabled:cursor-not-allowed disabled:border-transparent disabled:bg-disabled-bg disabled:text-disabled-text"
          >
            {tok}
          </button>
        ))}
      </div>

      <div className="mt-5 flex flex-wrap gap-2">
        <Button disabled={selected.length === 0} onClick={check}>
          {es.study.sentenceCheck}
        </Button>
        <Button
          variant="secondary"
          onClick={() => {
            setSelected([]);
            setChecked(null);
          }}
        >
          {es.study.sentenceClear}
        </Button>
        {data.exercises.length > 1 ? (
          <Button
            variant="secondary"
            onClick={() => {
              setExIndex((prev) => (prev + 1) % data.exercises.length);
              setSelected([]);
              setChecked(null);
            }}
          >
            Siguiente ({exIndex + 1}/{data.exercises.length})
          </Button>
        ) : null}
      </div>

      {checked !== null ? (
        <p
          className={cn(
            "mt-4 text-sm font-semibold",
            checked ? "text-text" : "text-error",
          )}
        >
          {checked
            ? es.study.sentenceCorrect
            : es.study.sentenceWrong(exercise.expectedOrder.join(" "))}
        </p>
      ) : null}
    </Card>
  );
}

function TracingCanvas({ item, onNext }: { item: TracingItem; onNext: () => void }) {
  const canvasRef = useRef<HTMLCanvasElement | null>(null);
  const drawing = useRef(false);
  const [showGuide, setShowGuide] = useState(true);

  function getPoint(event: PointerEvent<HTMLCanvasElement>) {
    const rect = event.currentTarget.getBoundingClientRect();
    return { x: event.clientX - rect.left, y: event.clientY - rect.top };
  }

  function start(event: PointerEvent<HTMLCanvasElement>) {
    const ctx = canvasRef.current?.getContext("2d");
    if (!ctx) return;
    drawing.current = true;
    const pt = getPoint(event);
    ctx.beginPath();
    ctx.moveTo(pt.x, pt.y);
  }

  function move(event: PointerEvent<HTMLCanvasElement>) {
    if (!drawing.current) return;
    const ctx = canvasRef.current?.getContext("2d");
    if (!ctx) return;
    const color = getComputedStyle(document.documentElement).getPropertyValue("--text").trim();
    if (color) ctx.strokeStyle = color;
    ctx.lineWidth = 4;
    ctx.lineCap = "round";
    ctx.lineJoin = "round";
    const pt = getPoint(event);
    ctx.lineTo(pt.x, pt.y);
    ctx.stroke();
  }

  function end() {
    drawing.current = false;
  }

  function clearCanvas() {
    const canvas = canvasRef.current;
    const ctx = canvas?.getContext("2d");
    if (canvas && ctx) ctx.clearRect(0, 0, canvas.width, canvas.height);
  }

  return (
    <Card>
      <p className="text-sm text-text2">{es.study.tracingSelfEval}</p>
      <div className="mt-4 flex flex-wrap items-start gap-6">
        <div className="relative size-[220px] overflow-hidden rounded-lg border border-border bg-bg">
          {showGuide ? (
            <span
              aria-hidden="true"
              className="pointer-events-none absolute inset-0 grid place-items-center font-display text-[110px] leading-none text-text opacity-20 select-none"
            >
              {item.character}
            </span>
          ) : null}
          <canvas
            ref={canvasRef}
            width={220}
            height={220}
            onPointerDown={start}
            onPointerMove={move}
            onPointerUp={end}
            onPointerLeave={end}
            className="relative z-[1] size-[220px] touch-none"
          />
        </div>

        <div className="min-w-0 flex-1">
          <p className="font-display text-[24px] font-bold text-text">{item.meaning}</p>
          {item.auxiliaryReading ? (
            <p className="text-[15px] text-text2">{item.auxiliaryReading}</p>
          ) : null}
          <ul className="mt-3 list-disc space-y-1 pl-5 text-sm text-text2">
            {item.strokeHints.map((hint, idx) => (
              <li key={idx}>{hint}</li>
            ))}
          </ul>
          <div className="mt-4 flex flex-wrap gap-2">
            <Button variant="secondary" onClick={clearCanvas}>
              <RotateCcw size={16} strokeWidth={1.6} aria-hidden="true" />
              {es.study.tracingClear}
            </Button>
            <Button variant="secondary" onClick={() => setShowGuide((prev) => !prev)}>
              {showGuide ? (
                <EyeOff size={16} strokeWidth={1.6} aria-hidden="true" />
              ) : (
                <Eye size={16} strokeWidth={1.6} aria-hidden="true" />
              )}
              {showGuide ? es.study.tracingHideGuide : es.study.tracingGuide}
            </Button>
            <Button
              onClick={() => {
                clearCanvas();
                onNext();
              }}
            >
              {es.study.tracingNext}
            </Button>
          </div>
        </div>
      </div>
    </Card>
  );
}

function TracingPanel({ lessonId }: { lessonId: string }) {
  const { data } = useTracing(lessonId);
  const [index, setIndex] = useState(0);

  if (!data) return <p className="text-text2">{es.common.loading}</p>;
  if (!data.applicable || data.items.length === 0) {
    return (
      <Card>
        <p className="text-sm text-text2">{data.message ?? es.study.emptyQueue}</p>
      </Card>
    );
  }

  const item = data.items[index] ?? data.items[0];
  return (
    <TracingCanvas
      item={item}
      onNext={() => setIndex((prev) => (prev + 1) % data.items.length)}
    />
  );
}

export default function EstudiarPage() {
  const params = useParams<{ lang: LangCode; lessonId: string }>();
  const lang = params.lang;
  const lessonId = params.lessonId;
  const { data: queue, isLoading, error } = useStudyQueue(lessonId);
  const { data: courses } = useCourses();
  const [tab, setTab] = useState<StudyTab>("matching");

  const course = courses?.find((c) => c.code === lang);
  const supportsTracing = course?.supportsHandwriting ?? false;
  const speechTag = lang === "ja" ? "ja-JP" : lang === "zh" ? "zh-CN" : lang === "ar" ? "ar-SA" : lang === "ru" ? "ru-RU" : lang === "fr" ? "fr-FR" : lang === "it" ? "it-IT" : lang === "es" ? "es-ES" : "en-GB";

  const baseTabs: StudyTab[] = [
    "matching",
    "sentences",
    "quiz",
    "cloze",
    "dictation",
    "trueFalse",
    "memory",
    "anagram",
  ];
  const tabs: StudyTab[] = supportsTracing ? [...baseTabs, "tracing"] : baseTabs;

  return (
    <div className="mx-auto max-w-[820px] px-10 pt-8 pb-16 max-[860px]:px-4 max-[860px]:pt-5">
      <div className="mb-5 flex flex-wrap items-center justify-between gap-3">
        <div role="tablist" aria-label={es.study.title} className="flex flex-wrap gap-2">
          {tabs.map((id) => (
            <button
              key={id}
              type="button"
              role="tab"
              aria-selected={tab === id}
              onClick={() => setTab(id)}
              className={cn(
                "inline-flex h-11 items-center rounded-md border px-4 text-[14px] font-semibold transition-colors",
                tab === id
                  ? "border-cta bg-cta text-cta-text"
                  : "border-border bg-surface text-text hover:border-text2",
              )}
            >
              {es.study.tabs[id]}
            </button>
          ))}
        </div>

        <Link
          href={`/${lang}/actividades`}
          className="inline-flex h-11 items-center rounded-md border border-border px-4 text-[14px] font-semibold text-text no-underline transition-colors hover:border-text2"
        >
          {es.common.backToRoute}
        </Link>
      </div>

      {isLoading ? <p className="text-text2">{es.common.loading}</p> : null}

      {error ? (
        <Card>
          <h2 className="text-lg font-bold">{es.common.errorTitle}</h2>
          <p className="mt-1 text-sm text-text2">{es.common.apiOfflineHint}</p>
        </Card>
      ) : null}

      {queue ? (
        <>
          {(tab as string) === "flashcards" ? (
            <FlashcardsPanel
              cards={queue.cards}
              lessonId={lessonId}
              lang={lang}
              isRtl={queue.direction === "rtl"}
              speechTag={speechTag}
            />
          ) : null}
          {tab === "matching" ? <MatchingPanel lessonId={lessonId} /> : null}
          {tab === "sentences" ? <SentencesPanel lessonId={lessonId} /> : null}
          {tab === "quiz" ? <QuizPanel lessonId={lessonId} isRtl={queue.direction === "rtl"} /> : null}
          {tab === "cloze" ? <ClozePanel lessonId={lessonId} isRtl={queue.direction === "rtl"} /> : null}
          {tab === "dictation" ? <DictationPanel lessonId={lessonId} isRtl={queue.direction === "rtl"} speechTag={speechTag} /> : null}
          {tab === "trueFalse" ? <TrueFalsePanel lessonId={lessonId} isRtl={queue.direction === "rtl"} /> : null}
          {tab === "memory" ? <MemoryPanel lessonId={lessonId} isRtl={queue.direction === "rtl"} /> : null}
          {tab === "anagram" ? <AnagramPanel lessonId={lessonId} isRtl={queue.direction === "rtl"} /> : null}
          {tab === "tracing" ? <TracingPanel lessonId={lessonId} /> : null}
        </>
      ) : null}
    </div>
  );
}
