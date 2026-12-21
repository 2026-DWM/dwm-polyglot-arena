"use client";

import Link from "next/link";
import { useRouter, useSearchParams } from "next/navigation";
import { useShell } from "@/components/shell/shell-context";
import { useEffect, useState } from "react";
import { useCourses, useStartCourse } from "@/lib/api/hooks";
import type { LangCode } from "@/lib/api/types";
import { cn } from "@/lib/cn";

const FALLBACK_COURSES: Array<{ code: LangCode; name: string }> = [
  { code: "ar", name: "Árabe" },
  { code: "en", name: "Inglés" },
  { code: "es", name: "Español" },
  { code: "fr", name: "Francés" },
  { code: "it", name: "Italiano" },
  { code: "ja", name: "Japonés" },
  { code: "ru", name: "Ruso" },
  { code: "zh", name: "Chino" },
];

export default function EmpezarPage() {
  const { data: courses } = useCourses();
  const startCourse = useStartCourse();
  const { setLastLang } = useShell();
  const router = useRouter();
  const searchParams = useSearchParams();
  const onlyModeChoice = searchParams.get("mode") === "1";
  const paramLang = searchParams.get("lang") as LangCode | null;
  const [selectedLang, setSelectedLang] = useState<LangCode>(paramLang || "en");
  useEffect(() => {
    if (!selectedLang) return;
    try {
      window.localStorage.setItem("polyglot_lang", selectedLang);
      document.cookie = `polyglot_lang=${selectedLang}; path=/; max-age=2592000`;
    } catch {}
    setLastLang(selectedLang);
  }, [selectedLang, setLastLang]);
  const [submitting, setSubmitting] = useState(false);

  useEffect(() => {
    if (paramLang) {
      setSelectedLang(paramLang);
    }
  }, [paramLang]);

  const list = courses && courses.length > 0 ? courses : FALLBACK_COURSES;
  const activeCourse = list.find((c) => c.code === selectedLang) ?? list[0];

  function persistLang(code: LangCode) {
    try {
      window.localStorage.setItem("polyglot_lang", code);
      document.cookie = `polyglot_lang=${code}; path=/; max-age=2592000`;
    } catch {
      // Ignorar restricciones de almacenamiento
    }
  }

  async function enrollAndNavigate(destination: string) {
    if (submitting) return;
    setSubmitting(true);
    persistLang(activeCourse.code);
    try {
      await startCourse.mutateAsync(activeCourse.code);
    } catch {
      // Permitir continuar si el curso ya estaba iniciado o la API responde con aviso
    } finally {
      setSubmitting(false);
    }
    router.push(destination);
  }

  return (
    <div className="mx-auto max-w-[920px] space-y-6 px-8 pt-7 pb-16 max-[860px]:px-4">
      <div>
        <h1 className="font-display text-[32px] font-bold tracking-tight text-text">
          Te damos la bienvenida
        </h1>
        <p className="mt-1 text-[15px] text-text2">
          Configura tu punto de partida antes de entrar a las actividades.
        </p>
      </div>

      <section className="rounded-2xl border border-border bg-surface p-6 shadow-2xs">
        <div className="flex flex-wrap items-center justify-between gap-2">
          <div>
            <span className="inline-flex rounded-full bg-cta/12 px-3 py-0.5 text-xs font-bold text-cta uppercase">
              Paso 1 · Idioma
            </span>
            <h2 className="mt-2 font-display text-[22px] font-bold text-text">
              ¿Con qué idioma quieres empezar?
            </h2>
          </div>
          <span className="rounded-full border border-border bg-bg px-3 py-1 text-xs font-semibold text-text2">
            {activeCourse.name} · A1–C2
          </span>
        </div>

        <div className="mt-4 grid grid-cols-4 gap-3 max-[900px]:grid-cols-2 max-[520px]:grid-cols-1">
          {list.map((course) => {
            const picked = course.code === activeCourse.code;
            return (
              <button
                key={course.code}
                type="button"
                onClick={() => {
                  setSelectedLang(course.code);
                  persistLang(course.code);
                }}
                className={cn(
                  "flex items-center justify-center rounded-xl border px-4 py-3.5 text-center text-sm font-bold transition-colors",
                  picked
                    ? "border-cta bg-cta/10 text-text ring-2 ring-cta/20"
                    : "border-border bg-bg/70 text-text hover:border-text2"
                )}
              >
                {course.name}
              </button>
            );
          })}
        </div>
      </section>

      <section className="rounded-2xl border border-border bg-surface p-6 shadow-2xs">
        <span className="inline-flex rounded-full bg-cta/12 px-3 py-0.5 text-xs font-bold text-cta uppercase">
          {onlyModeChoice ? "Confirmar curso" : "Primeros pasos"}
        </span>
        <h2 className="mt-2 font-display text-[24px] font-bold text-text">
          ¿Cómo quieres empezar?
        </h2>
        <p className="mt-1 text-sm text-text2">
          Elige si prefieres hacer el examen inicial de nivel o empezar directamente en A1 · Unidad 1.
        </p>

        <div className="mt-3 inline-flex items-center gap-2 rounded-full border border-border bg-bg px-3 py-1 text-xs font-semibold text-text">
          <span className="h-2 w-2 rounded-full bg-emerald-500" />
          {activeCourse.name} · A1–C2
        </div>

        <div className="mt-5 grid grid-cols-2 gap-4 max-[700px]:grid-cols-1">
          <div className="flex flex-col justify-between rounded-2xl border border-cta/50 bg-indigo-50/40 p-5">
            <div>
              <div className="flex items-center justify-between gap-2">
                <span className="text-sm font-bold text-text">Hacer examen inicial</span>
                <span className="rounded-full bg-cta px-2.5 py-0.5 text-[11px] font-semibold text-cta-text">
                  Recomendado
                </span>
              </div>
              <p className="mt-2 text-sm text-text2">
                Comprueba tu nivel actual en pocos minutos y empieza en la unidad que mejor se adapte a ti.
              </p>
            </div>
            <button
              type="button"
              disabled={submitting}
              onClick={() => void enrollAndNavigate(`/${activeCourse.code}/examen-inicial`)}
              className="mt-5 h-11 w-full rounded-xl bg-cta text-sm font-semibold text-cta-text hover:opacity-95 disabled:opacity-60"
            >
              {submitting ? "Guardando..." : "Comenzar prueba"}
            </button>
          </div>

          <div className="flex flex-col justify-between rounded-2xl border border-border bg-amber-50/35 p-5">
            <div>
              <div className="flex items-center justify-between gap-2">
                <span className="text-sm font-bold text-text">Empezar en A1 · Unidad 1</span>
                <span className="rounded-full bg-amber-200/80 px-2.5 py-0.5 text-[11px] font-semibold text-text">
                  Desde cero
                </span>
              </div>
              <p className="mt-2 text-sm text-text2">
                Accede directamente a la primera unidad con vocabulario y bases esenciales.
              </p>
            </div>
            <button
              type="button"
              disabled={submitting}
              onClick={() => void enrollAndNavigate(`/${activeCourse.code}/actividades`)}
              className="mt-5 h-11 w-full rounded-xl border border-border bg-surface text-sm font-semibold text-text hover:border-cta disabled:opacity-60"
            >
              {submitting ? "Guardando..." : "Ir a Unidad 1"}
            </button>
          </div>
        </div>

        <div className="mt-5 border-t border-border pt-4">
          <Link href="/acceso" className="text-sm font-medium text-text2 underline hover:text-text">
            Volver al acceso
          </Link>
        </div>
      </section>
    </div>
  );
}