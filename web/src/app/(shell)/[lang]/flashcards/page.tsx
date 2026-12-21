"use client";

import Link from "next/link";
import { useParams } from "next/navigation";
import { useEffect, useMemo, useState } from "react";
import { Card } from "@/components/ui/card";
import { useProfile, useUnit } from "@/lib/api/hooks";
import type { LangCode } from "@/lib/api/types";

const LANG_NAMES: Record<string, string> = {
  ar: "Árabe",
  en: "Inglés",
  es: "Español",
  fr: "Francés",
  it: "Italiano",
  ja: "Japonés",
  ru: "Ruso",
  zh: "Chino",
};

const FALLBACK_BY_LANG: Record<string, Array<{ front: string; back: string; hint: string }>> = {
  en: [
    { front: "Good morning", back: "Buenos días", hint: "Nivel actual" },
    { front: "Where is the station?", back: "¿Dónde está la estación?", hint: "Nivel actual" },
    { front: "Thank you very much", back: "Muchas gracias", hint: "Nivel actual" },
  ],
  es: [
    { front: "Buenos días", back: "Good morning / Saludo matinal", hint: "Nivel actual" },
    { front: "¿Dónde está la estación?", back: "Where is the station?", hint: "Nivel actual" },
    { front: "Muchas gracias", back: "Thank you very much", hint: "Nivel actual" },
  ],
  fr: [
    { front: "Bonjour", back: "Hola / Buenos días", hint: "Nivel actual" },
    { front: "Un café, s'il vous plaît", back: "Un café, por favor", hint: "Nivel actual" },
    { front: "Merci beaucoup", back: "Muchas gracias", hint: "Nivel actual" },
  ],
  it: [
    { front: "Buongiorno", back: "Buenos días", hint: "Nivel actual" },
    { front: "Dov'è la stazione?", back: "¿Dónde está la estación?", hint: "Nivel actual" },
    { front: "Grazie mille", back: "Muchas gracias", hint: "Nivel actual" },
  ],
  ja: [
    { front: "おはようございます", back: "Buenos días (ohayō gozaimasu)", hint: "Nivel actual" },
    { front: "駅はどこですか？", back: "¿Dónde está la estación?", hint: "Nivel actual" },
    { front: "ありがとうございます", back: "Muchas gracias", hint: "Nivel actual" },
  ],
  zh: [
    { front: "早上好", back: "Buenos días (zǎoshang hǎo)", hint: "Nivel actual" },
    { front: "车站在哪里？", back: "¿Dónde está la estación?", hint: "Nivel actual" },
    { front: "非常感谢", back: "Muchas gracias", hint: "Nivel actual" },
  ],
  ru: [
    { front: "Привет", back: "Hola (informal)", hint: "Nivel actual" },
    { front: "Спасибо", back: "Gracias", hint: "Nivel actual" },
    { front: "Как дела?", back: "¿Qué tal?", hint: "Nivel actual" },
  ],
  ar: [
    { front: "صباح الخير", back: "Buenos días (ṣabāḥ al-khayr)", hint: "Nivel actual" },
    { front: "أين المحطة؟", back: "¿Dónde está la estación?", hint: "Nivel actual" },
    { front: "شكراً جزيلاً", back: "Muchas gracias", hint: "Nivel actual" },
  ],
};

export default function FlashcardsPage() {
  const params = useParams<{ lang: string }>();
  const rawLang = String(params?.lang ?? "").toLowerCase(); const lang = (rawLang || "en") as LangCode;
  const { data: unit } = useUnit(lang);
  const { data: profile } = useProfile();

  const [index, setIndex] = useState(0);
  const [flipped, setFlipped] = useState(false);

  const langLabel = LANG_NAMES[lang] ?? lang.toUpperCase();
  const levelLabel =
    (profile as { level?: string; ceftLevel?: string } | undefined)?.ceftLevel ||
    (profile as { level?: string } | undefined)?.level ||
    unit?.title ||
    "A1";

  const cards = useMemo(() => {
    const unitLessons = (unit as (typeof unit & { lessons?: Array<{ title?: string; subtitle?: string }> }) | undefined)?.lessons;
    const fromUnit =
      unitLessons?.flatMap((lesson, lIdx) => ({
        front: lesson.title || `Tarjeta ${lIdx + 1}`,
        back: lesson.subtitle || "Repaso de tu nivel",
        hint: `${langLabel} · ${levelLabel}`,
      })) ?? [];

    if (fromUnit.length > 0) return fromUnit;
    return (FALLBACK_BY_LANG[lang] ?? [{ front: `Repaso de ${langLabel}`, back: `Vocabulario base en ${langLabel}`, hint: "Nivel actual" }]).map((item) => ({
      ...item,
      hint: `${langLabel} · ${levelLabel}`,
    }));
  }, [unit, lang, langLabel, levelLabel]);

  useEffect(() => {
    setIndex(0);
    setFlipped(false);
  }, [lang, cards.length]);

  const current = cards[index] ?? cards[0];

  return (
    <div className="mx-auto max-w-[920px] space-y-5 px-8 pt-7 pb-16 max-[860px]:px-4">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div>
          <h1 className="font-display text-[28px] font-bold text-text">Flashcards</h1>
          <p className="mt-1 text-sm text-text2">
            {langLabel} · {levelLabel}
          </p>
        </div>
        <Link
          href={`/${lang}/actividades`}
          className="rounded-xl border border-border bg-surface px-4 py-2 text-sm font-semibold text-text hover:border-cta"
        >
          Volver a actividades
        </Link>
      </div>

      <Card className="flex flex-col items-center justify-between gap-6 p-8 text-center">
        <div className="flex w-full items-center justify-between text-xs font-semibold text-text2">
          <span>{current.hint}</span>
          <span>
            Tarjeta {index + 1} de {cards.length}
          </span>
        </div>

        <button
          type="button"
          onClick={() => setFlipped((prev) => !prev)}
          className="flex min-h-[210px] w-full flex-col items-center justify-center rounded-2xl border border-border bg-bg px-6 py-8 transition-colors hover:border-cta"
        >
          <span className="text-[11px] font-bold tracking-wider text-cta uppercase">
            {flipped ? "Respuesta / Significado" : "Toca para voltear"}
          </span>
          <p className="mt-3 font-display text-2xl font-bold text-text">
            {flipped ? current.back : current.front}
          </p>
        </button>

        <div className="flex w-full flex-wrap items-center justify-between gap-3">
          <button
            type="button"
            onClick={() => {
              setFlipped(false);
              setIndex((prev) => (prev - 1 + cards.length) % cards.length);
            }}
            className="rounded-xl border border-border bg-surface px-4 py-2.5 text-sm font-semibold text-text hover:border-text2"
          >
            Anterior
          </button>

          <button
            type="button"
            onClick={() => setFlipped((prev) => !prev)}
            className="rounded-xl bg-cta px-5 py-2.5 text-sm font-semibold text-cta-text hover:opacity-95"
          >
            {flipped ? "Ver anverso" : "Voltear tarjeta"}
          </button>

          <button
            type="button"
            onClick={() => {
              setFlipped(false);
              setIndex((prev) => (prev + 1) % cards.length);
            }}
            className="rounded-xl border border-border bg-surface px-4 py-2.5 text-sm font-semibold text-text hover:border-text2"
          >
            Siguiente
          </button>
        </div>
      </Card>
    </div>
  );
}