"use client";

import { ArrowLeftRight } from "lucide-react";
import { useState, type FormEvent } from "react";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { es } from "@/i18n/es";
import { api } from "@/lib/api";
import { useCourses } from "@/lib/api/hooks";
import type { LangCode, TranslateResponse } from "@/lib/api/types";

export default function TraducirPage() {
  const { data: courses } = useCourses();
  const [sourceLang, setSourceLang] = useState<LangCode>("en");
  const [targetLang, setTargetLang] = useState<LangCode>("es");
  const [text, setText] = useState("");
  const [result, setResult] = useState<TranslateResponse | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [pending, setPending] = useState(false);

  const targetDir = courses?.find((c) => c.code === targetLang)?.direction;

  async function handleSubmit(event: FormEvent) {
    event.preventDefault();
    if (!text.trim()) return;
    setPending(true);
    setError(null);
    try {
      const response = await api.translate(text, sourceLang, targetLang);
      setResult(response);
    } catch (err) {
      setError(err instanceof Error ? err.message : es.common.apiOfflineHint);
    } finally {
      setPending(false);
    }
  }

  function swapLanguages() {
    setSourceLang(targetLang);
    setTargetLang(sourceLang);
    setResult(null);
  }

  return (
    <div className="mx-auto max-w-[780px] px-10 pt-8 pb-16 max-[860px]:px-4 max-[860px]:pt-5">
      <p className="mb-5 text-[15px] text-text2">{es.translate.subtitle}</p>

      <Card>
        <form onSubmit={handleSubmit} className="flex flex-col gap-4">
          <div className="grid grid-cols-[minmax(0,1fr)_44px_minmax(0,1fr)] items-end gap-3 max-[520px]:grid-cols-1">
            <div>
              <label
                htmlFor="translate-source"
                className="mb-1.5 block text-[13px] font-semibold text-text2"
              >
                {es.translate.source}
              </label>
              <select
                id="translate-source"
                value={sourceLang}
                onChange={(e) => setSourceLang(e.target.value as LangCode)}
                className="h-11 w-full rounded-md border border-border bg-surface px-3 text-[15px] text-text focus-visible:border-cta"
              >
                {courses?.map((c) => (
                  <option key={c.code} value={c.code}>
                    {c.name}
                  </option>
                ))}
              </select>
            </div>

            <button
              type="button"
              aria-label="Intercambiar idiomas"
              onClick={swapLanguages}
              className="grid size-11 place-items-center rounded-md border border-border bg-surface text-text transition-colors hover:border-text2 max-[520px]:justify-self-center"
            >
              <ArrowLeftRight size={18} strokeWidth={1.6} aria-hidden="true" />
            </button>

            <div>
              <label
                htmlFor="translate-target"
                className="mb-1.5 block text-[13px] font-semibold text-text2"
              >
                {es.translate.target}
              </label>
              <select
                id="translate-target"
                value={targetLang}
                onChange={(e) => setTargetLang(e.target.value as LangCode)}
                className="h-11 w-full rounded-md border border-border bg-surface px-3 text-[15px] text-text focus-visible:border-cta"
              >
                {courses?.map((c) => (
                  <option key={c.code} value={c.code}>
                    {c.name}
                  </option>
                ))}
              </select>
            </div>
          </div>

          <Input
            value={text}
            onChange={(e) => setText(e.target.value)}
            placeholder={es.translate.inputPlaceholder}
            aria-label={es.translate.inputPlaceholder}
            error={error ?? undefined}
          />

          <div>
            <Button type="submit" disabled={!text.trim() || pending}>
              {es.translate.action}
            </Button>
          </div>
        </form>
      </Card>

      {result ? (
        <Card className="mt-5">
          <h2 className="text-[13px] font-semibold text-text2">{es.translate.result}</h2>
          {result.translation ? (
            <div dir={targetDir === "rtl" ? "rtl" : undefined} className="mt-2">
              <p className="font-display text-[28px] font-bold text-text">{result.translation}</p>
              {result.auxiliaryReading ? (
                <p className="mt-1 text-[15px] text-text2">{result.auxiliaryReading}</p>
              ) : null}
              {result.exampleSentence ? (
                <div className="mt-4 rounded-md border border-border bg-bg p-4">
                  <p className="text-[13px] font-semibold text-text2">{es.translate.example}</p>
                  <p className="mt-1 text-[15px] text-text">{result.exampleSentence}</p>
                  {result.exampleTranslation ? (
                    <p className="mt-0.5 text-sm text-text2">{result.exampleTranslation}</p>
                  ) : null}
                </div>
              ) : null}
            </div>
          ) : (
            <p className="mt-2 text-[15px] text-text2">{es.translate.notFound}</p>
          )}
        </Card>
      ) : null}
    </div>
  );
}
