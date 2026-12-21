"use client";

import { useQuery } from "@tanstack/react-query";
import { Check, RotateCcw, Volume2, X } from "lucide-react";
import { useEffect, useRef, useState } from "react";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { api } from "@/lib/api";
import { cn } from "@/lib/cn";

function normalize(value: string): string {
  return value.trim().toLowerCase().replace(/\s+/g, " ");
}

function speakText(text: string, langTag: string, rate = 1) {
  if (typeof window === "undefined" || !("speechSynthesis" in window)) return;
  window.speechSynthesis.cancel();
  const utterance = new SpeechSynthesisUtterance(text);
  utterance.lang = langTag;
  utterance.rate = rate;
  window.speechSynthesis.speak(utterance);
}

function StateMessage({ text }: { text: string }) {
  return (
    <Card>
      <p className="text-[15px] text-text2">{text}</p>
    </Card>
  );
}

function FinishCard({
  score,
  total,
  label,
  onRestart,
}: {
  score: number;
  total: number;
  label: string;
  onRestart: () => void;
}) {
  return (
    <Card className="flex flex-col items-start gap-4">
      <p className="text-[13px] font-semibold text-text2">{label}</p>
      <p className="font-display text-[32px] font-bold text-text">
        {score} / {total}
      </p>
      <Button type="button" onClick={onRestart}>
        <span className="inline-flex items-center gap-2">
          <RotateCcw size={16} aria-hidden="true" />
          Reintentar
        </span>
      </Button>
    </Card>
  );
}

export function QuizPanel({ lessonId, isRtl }: { lessonId: string; isRtl: boolean }) {
  const { data, isLoading, error } = useQuery({
    queryKey: ["activity-quiz", lessonId],
    queryFn: () => api.getQuiz(lessonId),
  });
  const [index, setIndex] = useState(0);
  const [selected, setSelected] = useState<number | null>(null);
  const [score, setScore] = useState(0);
  const [finished, setFinished] = useState(false);

  if (isLoading) return <StateMessage text="Cargando test..." />;
  if (error) return <StateMessage text="No se pudo cargar el test. Comprueba que la API esté activa." />;
  const items = data?.items ?? [];
  if (items.length === 0) return <StateMessage text="Esta lección aún no tiene preguntas de test." />;

  function restart() {
    setIndex(0);
    setSelected(null);
    setScore(0);
    setFinished(false);
  }

  if (finished) {
    return <FinishCard score={score} total={items.length} label="Test completado" onRestart={restart} />;
  }

  const item = items[index];
  const answered = selected !== null;
  const isCorrect = selected === item.correctOptionIndex;

  function choose(optIndex: number) {
    if (answered) return;
    setSelected(optIndex);
    if (optIndex === item.correctOptionIndex) setScore((s) => s + 1);
  }

  function next() {
    if (index + 1 >= items.length) {
      setFinished(true);
    } else {
      setIndex((i) => i + 1);
      setSelected(null);
    }
  }

  return (
    <Card className="flex flex-col gap-5">
      <div className="flex items-center justify-between text-sm text-text2">
        <span>Pregunta {index + 1} de {items.length}</span>
        <span>Aciertos: {score}</span>
      </div>

      <div dir={isRtl ? "rtl" : undefined}>
        <p className="font-display text-[28px] font-bold text-text">{item.prompt}</p>
        {item.auxiliaryReading ? (
          <p className="mt-1 text-[15px] text-text2">{item.auxiliaryReading}</p>
        ) : null}
      </div>

      <div className="grid grid-cols-1 gap-2.5 sm:grid-cols-2">
        {item.options.map((opt, i) => {
          const isRightOpt = i === item.correctOptionIndex;
          const isPicked = i === selected;
          return (
            <button
              key={`${item.cardId}-${i}`}
              type="button"
              disabled={answered}
              onClick={() => choose(i)}
              className={cn(
                "min-h-12 rounded-md border px-4 py-3 text-left text-[15px] font-medium transition-colors",
                !answered && "border-border bg-surface text-text hover:border-text2",
                answered && isRightOpt && "border-emerald-600 bg-emerald-50 text-emerald-950",
                answered && isPicked && !isRightOpt && "border-rose-600 bg-rose-50 text-rose-950",
                answered && !isPicked && !isRightOpt && "border-border bg-bg text-text2 opacity-70",
              )}
            >
              {opt}
            </button>
          );
        })}
      </div>

      {answered ? (
        <div className="flex flex-wrap items-center justify-between gap-3 rounded-md border border-border bg-bg p-4">
          <span className={cn("inline-flex items-center gap-2 text-sm font-semibold", isCorrect ? "text-emerald-700" : "text-rose-700")}>
            {isCorrect ? <Check size={16} aria-hidden="true" /> : <X size={16} aria-hidden="true" />}
            {isCorrect ? "Correcto" : `Respuesta correcta: ${item.options[item.correctOptionIndex]}`}
          </span>
          <Button type="button" onClick={next}>
            {index + 1 >= items.length ? "Ver resultado" : "Siguiente"}
          </Button>
        </div>
      ) : null}
    </Card>
  );
}

export function ClozePanel({ lessonId, isRtl }: { lessonId: string; isRtl: boolean }) {
  const { data, isLoading, error } = useQuery({
    queryKey: ["activity-cloze", lessonId],
    queryFn: () => api.getCloze(lessonId),
  });
  const [index, setIndex] = useState(0);
  const [selected, setSelected] = useState<string | null>(null);
  const [score, setScore] = useState(0);
  const [finished, setFinished] = useState(false);

  if (isLoading) return <StateMessage text="Cargando ejercicios de huecos..." />;
  if (error) return <StateMessage text="No se pudieron cargar los huecos. Comprueba que la API esté activa." />;
  const items = data?.items ?? [];
  if (items.length === 0) return <StateMessage text="Esta lección aún no tiene frases para completar." />;

  function restart() {
    setIndex(0);
    setSelected(null);
    setScore(0);
    setFinished(false);
  }

  if (finished) {
    return <FinishCard score={score} total={items.length} label="Huecos completados" onRestart={restart} />;
  }

  const item = items[index];
  const answered = selected !== null;
  const isCorrect = answered && normalize(selected) === normalize(item.missingWord);

  function choose(opt: string) {
    if (answered) return;
    setSelected(opt);
    if (normalize(opt) === normalize(item.missingWord)) setScore((s) => s + 1);
  }

  function next() {
    if (index + 1 >= items.length) {
      setFinished(true);
    } else {
      setIndex((i) => i + 1);
      setSelected(null);
    }
  }

  return (
    <Card className="flex flex-col gap-5">
      <div className="flex items-center justify-between text-sm text-text2">
        <span>Frase {index + 1} de {items.length}</span>
        <span>Aciertos: {score}</span>
      </div>

      <div className="rounded-md border border-border bg-bg p-4">
        <p dir={isRtl ? "rtl" : undefined} className="font-display text-[22px] font-bold text-text">
          {item.maskedSentence}
        </p>
        {item.auxiliaryReading ? (
          <p className="mt-1 text-sm text-text2">{item.auxiliaryReading}</p>
        ) : null}
        <p className="mt-2 text-sm text-text2">Traducción: {item.translation}</p>
      </div>

      <div className="grid grid-cols-1 gap-2.5 sm:grid-cols-2">
        {item.options.map((opt, i) => {
          const isRightOpt = normalize(opt) === normalize(item.missingWord);
          const isPicked = opt === selected;
          return (
            <button
              key={`${item.cardId}-${i}`}
              type="button"
              dir={isRtl ? "rtl" : undefined}
              disabled={answered}
              onClick={() => choose(opt)}
              className={cn(
                "min-h-12 rounded-md border px-4 py-3 text-left text-[15px] font-medium transition-colors",
                !answered && "border-border bg-surface text-text hover:border-text2",
                answered && isRightOpt && "border-emerald-600 bg-emerald-50 text-emerald-950",
                answered && isPicked && !isRightOpt && "border-rose-600 bg-rose-50 text-rose-950",
                answered && !isPicked && !isRightOpt && "border-border bg-bg text-text2 opacity-70",
              )}
            >
              {opt}
            </button>
          );
        })}
      </div>

      {answered ? (
        <div className="flex flex-wrap items-center justify-between gap-3 rounded-md border border-border bg-bg p-4">
          <span className={cn("inline-flex items-center gap-2 text-sm font-semibold", isCorrect ? "text-emerald-700" : "text-rose-700")}>
            {isCorrect ? <Check size={16} aria-hidden="true" /> : <X size={16} aria-hidden="true" />}
            {isCorrect ? "Correcto" : `Palabra correcta: ${item.missingWord}`}
          </span>
          <Button type="button" onClick={next}>
            {index + 1 >= items.length ? "Ver resultado" : "Siguiente"}
          </Button>
        </div>
      ) : null}
    </Card>
  );
}

export function DictationPanel({
  lessonId,
  isRtl,
  speechTag,
}: {
  lessonId: string;
  isRtl: boolean;
  speechTag: string;
}) {
  const { data, isLoading, error } = useQuery({
    queryKey: ["activity-dictation", lessonId],
    queryFn: () => api.getDictation(lessonId),
  });
  const [index, setIndex] = useState(0);
  const [selected, setSelected] = useState<string | null>(null);
  const [score, setScore] = useState(0);
  const [finished, setFinished] = useState(false);

  if (isLoading) return <StateMessage text="Cargando dictado..." />;
  if (error) return <StateMessage text="No se pudo cargar el dictado. Comprueba que la API esté activa." />;
  const items = data?.items ?? [];
  if (items.length === 0) return <StateMessage text="Esta lección aún no tiene ejercicios de dictado." />;

  function restart() {
    setIndex(0);
    setSelected(null);
    setScore(0);
    setFinished(false);
  }

  if (finished) {
    return <FinishCard score={score} total={items.length} label="Dictado completado" onRestart={restart} />;
  }

  const item = items[index];
  const tag = item.speechLangTag || speechTag;
  const answered = selected !== null;
  const isCorrect = answered && normalize(selected) === normalize(item.targetText);

  function choose(opt: string) {
    if (answered) return;
    setSelected(opt);
    if (normalize(opt) === normalize(item.targetText)) setScore((s) => s + 1);
  }

  function next() {
    if (index + 1 >= items.length) {
      setFinished(true);
    } else {
      setIndex((i) => i + 1);
      setSelected(null);
    }
  }

  return (
    <Card className="flex flex-col gap-5">
      <div className="flex items-center justify-between text-sm text-text2">
        <span>Audio {index + 1} de {items.length}</span>
        <span>Aciertos: {score}</span>
      </div>

      <div className="flex flex-wrap items-center gap-3">
        <Button type="button" onClick={() => speakText(item.targetText, tag, 1)}>
          <span className="inline-flex items-center gap-2">
            <Volume2 size={16} aria-hidden="true" />
            Escuchar
          </span>
        </Button>
        <button
          type="button"
          onClick={() => speakText(item.targetText, tag, 0.65)}
          className="inline-flex h-11 items-center rounded-md border border-border bg-surface px-4 text-sm font-semibold text-text hover:border-text2"
        >
          Escuchar despacio
        </button>
      </div>

      <p className="text-sm text-text2">
        Significado de apoyo: <span className="font-semibold text-text">{item.translation}</span>
      </p>

      <div className="grid grid-cols-1 gap-2.5 sm:grid-cols-2">
        {item.options.map((opt, i) => {
          const isRightOpt = normalize(opt) === normalize(item.targetText);
          const isPicked = opt === selected;
          return (
            <button
              key={`${item.cardId}-${i}`}
              type="button"
              dir={isRtl ? "rtl" : undefined}
              disabled={answered}
              onClick={() => choose(opt)}
              className={cn(
                "min-h-12 rounded-md border px-4 py-3 text-left text-[15px] font-medium transition-colors",
                !answered && "border-border bg-surface text-text hover:border-text2",
                answered && isRightOpt && "border-emerald-600 bg-emerald-50 text-emerald-950",
                answered && isPicked && !isRightOpt && "border-rose-600 bg-rose-50 text-rose-950",
                answered && !isPicked && !isRightOpt && "border-border bg-bg text-text2 opacity-70",
              )}
            >
              {opt}
            </button>
          );
        })}
      </div>

      {answered ? (
        <div className="flex flex-wrap items-center justify-between gap-3 rounded-md border border-border bg-bg p-4">
          <div className="text-sm">
            <p className={cn("inline-flex items-center gap-2 font-semibold", isCorrect ? "text-emerald-700" : "text-rose-700")}>
              {isCorrect ? <Check size={16} aria-hidden="true" /> : <X size={16} aria-hidden="true" />}
              {isCorrect ? "Correcto" : `Era: ${item.targetText}`}
            </p>
            {item.auxiliaryReading ? (
              <p className="mt-1 text-text2">{item.auxiliaryReading}</p>
            ) : null}
          </div>
          <Button type="button" onClick={next}>
            {index + 1 >= items.length ? "Ver resultado" : "Siguiente"}
          </Button>
        </div>
      ) : null}
    </Card>
  );
}

export function TrueFalsePanel({ lessonId, isRtl }: { lessonId: string; isRtl: boolean }) {
  const { data, isLoading, error } = useQuery({
    queryKey: ["activity-true-false", lessonId],
    queryFn: () => api.getTrueFalse(lessonId),
  });
  const [index, setIndex] = useState(0);
  const [picked, setPicked] = useState<boolean | null>(null);
  const [score, setScore] = useState(0);
  const [finished, setFinished] = useState(false);

  if (isLoading) return <StateMessage text="Cargando verdadero / falso..." />;
  if (error) return <StateMessage text="No se pudo cargar verdadero / falso. Comprueba que la API esté activa." />;
  const items = data?.items ?? [];
  if (items.length === 0) return <StateMessage text="Esta lección aún no tiene ítems de verdadero / falso." />;

  function restart() {
    setIndex(0);
    setPicked(null);
    setScore(0);
    setFinished(false);
  }

  if (finished) {
    return <FinishCard score={score} total={items.length} label="Verdadero / falso completado" onRestart={restart} />;
  }

  const item = items[index];
  const answered = picked !== null;
  const isCorrect = answered && picked === item.isTrue;

  function choose(value: boolean) {
    if (answered) return;
    setPicked(value);
    if (value === item.isTrue) setScore((s) => s + 1);
  }

  function next() {
    if (index + 1 >= items.length) {
      setFinished(true);
    } else {
      setIndex((i) => i + 1);
      setPicked(null);
    }
  }

  return (
    <Card className="flex flex-col gap-5">
      <div className="flex items-center justify-between text-sm text-text2">
        <span>Afirmación {index + 1} de {items.length}</span>
        <span>Aciertos: {score}</span>
      </div>

      <div className="rounded-md border border-border bg-bg p-5 text-center">
        <p dir={isRtl ? "rtl" : undefined} className="font-display text-[28px] font-bold text-text">
          {item.prompt}
        </p>
        {item.auxiliaryReading ? (
          <p className="mt-1 text-sm text-text2">{item.auxiliaryReading}</p>
        ) : null}
        <p className="mt-3 text-sm text-text2">¿Significa...</p>
        <p className="mt-1 text-[20px] font-semibold text-text">{item.shownTranslation}</p>
      </div>

      <div className="grid grid-cols-2 gap-3">
        {[
          { label: "Verdadero", value: true },
          { label: "Falso", value: false },
        ].map(({ label, value }) => {
          const isPicked = picked === value;
          const isRightBtn = item.isTrue === value;
          return (
            <button
              key={label}
              type="button"
              disabled={answered}
              onClick={() => choose(value)}
              className={cn(
                "h-12 rounded-md border text-[15px] font-semibold transition-colors",
                !answered && "border-border bg-surface text-text hover:border-text2",
                answered && isRightBtn && "border-emerald-600 bg-emerald-50 text-emerald-950",
                answered && isPicked && !isRightBtn && "border-rose-600 bg-rose-50 text-rose-950",
                answered && !isPicked && !isRightBtn && "border-border bg-bg text-text2 opacity-70",
              )}
            >
              {label}
            </button>
          );
        })}
      </div>

      {answered ? (
        <div className="flex flex-wrap items-center justify-between gap-3 rounded-md border border-border bg-bg p-4">
          <span className={cn("inline-flex items-center gap-2 text-sm font-semibold", isCorrect ? "text-emerald-700" : "text-rose-700")}>
            {isCorrect ? <Check size={16} aria-hidden="true" /> : <X size={16} aria-hidden="true" />}
            {item.isTrue ? "Correcto: coincide con su significado." : `Traducción real: ${item.correctTranslation}`}
          </span>
          <Button type="button" onClick={next}>
            {index + 1 >= items.length ? "Ver resultado" : "Siguiente"}
          </Button>
        </div>
      ) : null}
    </Card>
  );
}

export function MemoryPanel({ lessonId, isRtl }: { lessonId: string; isRtl: boolean }) {
  const { data, isLoading, error, refetch } = useQuery({
    queryKey: ["activity-memory", lessonId],
    queryFn: () => api.getMemory(lessonId),
  });
  const [flippedIds, setFlippedIds] = useState<string[]>([]);
  const [matchedPairs, setMatchedPairs] = useState<string[]>([]);
  const [errors, setErrors] = useState(0);
  const timerRef = useRef<ReturnType<typeof setTimeout> | null>(null);

  useEffect(() => {
    return () => {
      if (timerRef.current) clearTimeout(timerRef.current);
    };
  }, []);

  if (isLoading) return <StateMessage text="Cargando juego de memoria..." />;
  if (error) return <StateMessage text="No se pudo cargar memoria. Comprueba que la API esté activa." />;
  const tiles = data?.tiles ?? [];
  if (tiles.length === 0) return <StateMessage text="Esta lección aún no tiene parejas de memoria." />;

  const totalPairs = new Set(tiles.map((t) => t.pairId)).size;
  const done = matchedPairs.length >= totalPairs;

  function reset() {
    if (timerRef.current) clearTimeout(timerRef.current);
    setFlippedIds([]);
    setMatchedPairs([]);
    setErrors(0);
    void refetch();
  }

  function flip(tileId: string) {
    if (flippedIds.length >= 2) return;
    if (flippedIds.includes(tileId)) return;
    const tile = tiles.find((t) => t.tileId === tileId);
    if (!tile || matchedPairs.includes(tile.pairId)) return;

    const next = [...flippedIds, tileId];
    setFlippedIds(next);

    if (next.length === 2) {
      const first = tiles.find((t) => t.tileId === next[0]);
      if (first && first.pairId === tile.pairId) {
        setMatchedPairs((prev) => [...prev, tile.pairId]);
        setFlippedIds([]);
      } else {
        setErrors((e) => e + 1);
        timerRef.current = setTimeout(() => {
          setFlippedIds([]);
        }, 700);
      }
    }
  }

  return (
    <Card className="flex flex-col gap-4">
      <div className="flex flex-wrap items-center justify-between gap-2 text-sm text-text2">
        <span>Parejas: {matchedPairs.length} / {totalPairs}</span>
        <span>Fallos: {errors}</span>
      </div>

      <div className="grid grid-cols-2 gap-3 sm:grid-cols-3 md:grid-cols-4">
        {tiles.map((tile) => {
          const isMatched = matchedPairs.includes(tile.pairId);
          const isOpen = isMatched || flippedIds.includes(tile.tileId);
          const isTargetSide = tile.side === "front" || tile.side === "source";
          return (
            <button
              key={tile.tileId}
              type="button"
              onClick={() => flip(tile.tileId)}
              dir={isOpen && isRtl && isTargetSide ? "rtl" : undefined}
              className={cn(
                "flex min-h-24 flex-col items-center justify-center rounded-md border p-3 text-center transition-colors",
                !isOpen && "border-border bg-bg text-text2 hover:border-text2",
                isOpen && !isMatched && "border-cta bg-surface text-text",
                isMatched && "border-emerald-600 bg-emerald-50 text-emerald-950",
              )}
            >
              {isOpen ? (
                <>
                  <span className="text-[15px] font-semibold">{tile.text}</span>
                  {tile.auxiliaryReading ? (
                    <span className="mt-1 text-xs text-text2">{tile.auxiliaryReading}</span>
                  ) : null}
                </>
              ) : (
                <span className="text-lg font-bold">?</span>
              )}
            </button>
          );
        })}
      </div>

      {done ? (
        <div className="flex flex-wrap items-center justify-between gap-3 rounded-md border border-emerald-600 bg-emerald-50 p-4 text-emerald-950">
          <span className="text-sm font-semibold">Has encontrado todas las parejas ({errors} fallos).</span>
          <Button type="button" onClick={reset}>Jugar otra vez</Button>
        </div>
      ) : null}
    </Card>
  );
}

export function AnagramPanel({ lessonId, isRtl }: { lessonId: string; isRtl: boolean }) {
  const { data, isLoading, error } = useQuery({
    queryKey: ["activity-anagram", lessonId],
    queryFn: () => api.getAnagram(lessonId),
  });
  const [index, setIndex] = useState(0);
  const [picked, setPicked] = useState<number[]>([]);
  const [status, setStatus] = useState<"idle" | "correct" | "wrong" | "revealed">("idle");
  const [score, setScore] = useState(0);
  const [finished, setFinished] = useState(false);

  if (isLoading) return <StateMessage text="Cargando anagramas..." />;
  if (error) return <StateMessage text="No se pudieron cargar los anagramas. Comprueba que la API esté activa." />;
  const items = data?.items ?? [];
  if (items.length === 0) return <StateMessage text="Esta lección aún no tiene anagramas." />;

  function restart() {
    setIndex(0);
    setPicked([]);
    setStatus("idle");
    setScore(0);
    setFinished(false);
  }

  if (finished) {
    return <FinishCard score={score} total={items.length} label="Anagramas completados" onRestart={restart} />;
  }

  const item = items[index];
  const built = picked.map((i) => item.scrambledChars[i]).join("");
  const locked = status === "correct" || status === "revealed";

  function addIndex(i: number) {
    if (locked || picked.includes(i)) return;
    setPicked((prev) => [...prev, i]);
    if (status === "wrong") setStatus("idle");
  }

  function removeAt(pos: number) {
    if (locked) return;
    setPicked((prev) => prev.filter((_, idx) => idx !== pos));
    if (status === "wrong") setStatus("idle");
  }

  function check() {
    const cleanBuilt = built.replace(/\s+/g, "").toLowerCase();
    const cleanTarget = item.targetWord.replace(/\s+/g, "").toLowerCase();
    if (cleanBuilt === cleanTarget) {
      setStatus("correct");
      setScore((s) => s + 1);
    } else {
      setStatus("wrong");
    }
  }

  function next() {
    if (index + 1 >= items.length) {
      setFinished(true);
    } else {
      setIndex((i) => i + 1);
      setPicked([]);
      setStatus("idle");
    }
  }

  return (
    <Card className="flex flex-col gap-5">
      <div className="flex items-center justify-between text-sm text-text2">
        <span>Palabra {index + 1} de {items.length}</span>
        <span>Aciertos: {score}</span>
      </div>

      <div>
        <p className="text-sm text-text2">Ordena las letras para formar:</p>
        <p className="font-display text-[26px] font-bold text-text">{item.meaning}</p>
        {item.auxiliaryReading ? (
          <p className="mt-1 text-sm text-text2">Pista: {item.auxiliaryReading}</p>
        ) : null}
      </div>

      <div
        dir={isRtl ? "rtl" : undefined}
        className="flex min-h-14 flex-wrap items-center gap-2 rounded-md border border-border bg-bg p-3"
      >
        {picked.length === 0 ? (
          <span className="text-sm text-text2">Pulsa las letras en orden...</span>
        ) : (
          picked.map((charIdx, pos) => (
            <button
              key={`picked-${charIdx}-${pos}`}
              type="button"
              onClick={() => removeAt(pos)}
              className="min-w-10 rounded-md border border-cta bg-surface px-3 py-1.5 text-[18px] font-bold text-text"
            >
              {item.scrambledChars[charIdx]}
            </button>
          ))
        )}
      </div>

      <div dir={isRtl ? "rtl" : undefined} className="flex flex-wrap gap-2">
        {item.scrambledChars.map((ch, i) => {
          const used = picked.includes(i);
          return (
            <button
              key={`pool-${i}`}
              type="button"
              disabled={used || locked}
              onClick={() => addIndex(i)}
              className={cn(
                "min-w-11 rounded-md border px-3 py-2 text-[18px] font-semibold transition-colors",
                used || locked
                  ? "border-border bg-bg text-text2 opacity-40"
                  : "border-border bg-surface text-text hover:border-text2",
              )}
            >
              {ch}
            </button>
          );
        })}
      </div>

      {status === "wrong" ? (
        <p className="text-sm font-semibold text-rose-700">No coincide todavía. Prueba otro orden o limpia.</p>
      ) : null}

      {locked ? (
        <div className="flex flex-wrap items-center justify-between gap-3 rounded-md border border-border bg-bg p-4">
          <span className={cn("inline-flex items-center gap-2 text-sm font-semibold", status === "correct" ? "text-emerald-700" : "text-text")}>
            {status === "correct" ? <Check size={16} aria-hidden="true" /> : null}
            {status === "correct" ? `Correcto: ${item.targetWord}` : `Respuesta: ${item.targetWord}`}
          </span>
          <Button type="button" onClick={next}>
            {index + 1 >= items.length ? "Ver resultado" : "Siguiente"}
          </Button>
        </div>
      ) : (
        <div className="flex flex-wrap gap-2">
          <Button type="button" disabled={picked.length === 0} onClick={check}>
            Comprobar
          </Button>
          <button
            type="button"
            onClick={() => { setPicked([]); setStatus("idle"); }}
            className="inline-flex h-11 items-center rounded-md border border-border bg-surface px-4 text-sm font-semibold text-text hover:border-text2"
          >
            Limpiar
          </button>
          <button
            type="button"
            onClick={() => setStatus("revealed")}
            className="inline-flex h-11 items-center rounded-md border border-border bg-surface px-4 text-sm font-semibold text-text2 hover:border-text2"
          >
            Ver respuesta
          </button>
        </div>
      )}
    </Card>
  );
}