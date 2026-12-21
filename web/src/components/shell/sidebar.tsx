"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import { useEffect, useRef, useState } from "react";
import {
  BookOpen,
  Check,
  ChevronDown,
  Globe,
  GraduationCap,
  Languages,
  Layers,
  Lightbulb,
  ShoppingBag,
  Trophy,
  User,
  Settings,
  X,
} from "lucide-react";
import { Logo } from "./logo";
import { cn } from "@/lib/cn";
import type { LangCode } from "@/lib/api/types";
import { useShell } from "./shell-context";
import { useProfile } from "@/lib/api/hooks";

const LANG_CODES = ["ar", "en", "es", "fr", "it", "ja", "ru", "zh"] as const;

const SIDEBAR_LANG_OPTIONS = [
  { code: "ar", label: "Árabe", native: "العربية" },
  { code: "en", label: "Inglés", native: "English" },
  { code: "es", label: "Español", native: "Español" },
  { code: "fr", label: "Francés", native: "Français" },
  { code: "it", label: "Italiano", native: "Italiano" },
  { code: "ja", label: "Japonés", native: "日本語" },
  { code: "ru", label: "Ruso", native: "Русский" },
  { code: "zh", label: "Chino", native: "中文" },
] as const;

type SidebarProps = {
  open?: boolean;
  onClose?: () => void;
};

export function Sidebar({ open = false, onClose }: SidebarProps) {
  const pathname = usePathname() || "/";
  
  const segments = pathname.split("/").filter(Boolean);
  const { lastLang, setLastLang } = useShell();
  const { data: profile } = useProfile();
  const myCourses = Array.isArray((profile as { myCourses?: Array<{ code: string; name?: string; level?: string; progressPercent?: number }> } | undefined)?.myCourses)
    ? (profile as { myCourses: Array<{ code: string; name?: string; level?: string; progressPercent?: number }> }).myCourses
    : [];
  const [mounted, setMounted] = useState(false);
  const [savedLang, setSavedLang] = useState<string | null>(null);

  useEffect(() => {
    setMounted(true);
    try {
      setSavedLang(window.localStorage.getItem("polyglot_lang"));
    } catch {}
  }, []);

  const fallbackLang = (mounted ? savedLang : null) ?? lastLang ?? myCourses[0]?.code ?? "en";
  const activeLang = LANG_CODES.includes(segments[0] as (typeof LANG_CODES)[number])
    ? segments[0]
    : fallbackLang;
  const enrolledMap = new Map(myCourses.map((c) => [c.code, c]));
  const enrolledCodes = new Set<string>(myCourses.map((c) => c.code));

  const isAcceso = pathname === "/acceso" || pathname.startsWith("/acceso/");
  const activitiesHref = `/${activeLang}/actividades`;
  const flashcardsHref = `/${activeLang}/flashcards`;

  const navItems = [
    { label: "Actividades", href: activitiesHref, icon: BookOpen },
    { label: "Flashcards", href: flashcardsHref, icon: Layers },
    { label: "Traducir", href: "/traducir", icon: Languages },
    { label: "Problema del día", href: `/${activeLang}/problema-del-dia`, icon: Lightbulb },
    { label: "Ranking", href: `/${activeLang}/ranking`, icon: Trophy },
    { label: "Tienda", href: "/tienda", icon: ShoppingBag },
  ] as const;
const [langMenuOpen, setLangMenuOpen] = useState(false);
  const langMenuRef = useRef<HTMLDivElement | null>(null);
  const currentLangMeta =
    SIDEBAR_LANG_OPTIONS.find((item) => item.code === activeLang) ?? SIDEBAR_LANG_OPTIONS[1];

  useEffect(() => {
    if (!langMenuOpen) return;
    const onDocClick = (e: MouseEvent) => {
      if (langMenuRef.current && !langMenuRef.current.contains(e.target as Node)) {
        setLangMenuOpen(false);
      }
    };
    const onKeyDown = (e: KeyboardEvent) => {
      if (e.key === "Escape") setLangMenuOpen(false);
    };
    document.addEventListener("mousedown", onDocClick);
    document.addEventListener("keydown", onKeyDown);
    return () => {
      document.removeEventListener("mousedown", onDocClick);
      document.removeEventListener("keydown", onKeyDown);
    };
  }, [langMenuOpen]);

  const handleSelectSidebarLang = (nextLang: string) => {
    setLangMenuOpen(false);
    try {
      window.localStorage.setItem("polyglot_lang", nextLang);
      document.cookie = `polyglot_lang=${nextLang}; path=/; max-age=2592000`;
      setLastLang(nextLang as LangCode);
    } catch {}
    if (onClose) onClose();
    const target = enrolledCodes.has(nextLang)
      ? `/${nextLang}/actividades`
      : `/empezar?lang=${nextLang}&mode=1`;
    window.location.href = target;
  };

  const content = (
    <aside className="flex h-dvh w-[252px] shrink-0 flex-col bg-sidebar text-sidebar-text min-[861px]:fixed min-[861px]:inset-y-0 min-[861px]:left-0 min-[861px]:z-30">
      <div className="flex items-center justify-between px-5 pt-6 pb-4">
        <Link
          href="/"
          onClick={onClose}
          className="inline-flex shrink-0 items-center whitespace-nowrap focus:outline-none"
        >
          <Logo className="shrink-0 whitespace-nowrap" />
        </Link>
        {onClose && (
          <button
            type="button"
            onClick={onClose}
            aria-label="Cerrar menú"
            className="rounded-lg p-1.5 text-white/70 hover:bg-white/10 hover:text-white min-[861px]:hidden"
          >
            <X size={18} />
          </button>
        )}
      </div>

      {!isAcceso && (
        <div className="flex flex-1 flex-col overflow-y-auto pb-12">
          <div ref={langMenuRef} className="relative px-3 pt-1 pb-3">
            <button
              type="button"
              onClick={() => setLangMenuOpen((prev) => !prev)}
              aria-expanded={langMenuOpen}
              aria-haspopup="listbox"
              className={cn(
                "group flex w-full items-center justify-between gap-2.5 rounded-2xl border px-3.5 py-2.5 text-left transition-all",
                langMenuOpen
                  ? "border-white/30 bg-white/14 shadow-md"
                  : "border-white/12 bg-white/7 hover:border-white/25 hover:bg-white/11"
              )}
            >
              <div className="flex min-w-0 items-center gap-2.5">
                <span className="flex h-8 w-8 shrink-0 items-center justify-center rounded-xl bg-white/12 text-white">
                  <Globe size={16} strokeWidth={1.9} aria-hidden="true" />
                </span>
                <div className="min-w-0">
                  <div className="text-[10px] font-semibold tracking-widest text-white/55 uppercase">
                    Idioma
                  </div>
                  <div className="truncate text-sm font-bold text-white">
                    {currentLangMeta.label}
                  </div>
                </div>
              </div>
              <div className="flex shrink-0 items-center gap-1.5">
                <span className="rounded-md bg-white/10 px-1.5 py-0.5 text-[10px] font-bold text-white/80 uppercase">
                  {activeLang}
                </span>
                <ChevronDown
                  size={15}
                  className={cn(
                    "text-white/70 transition-transform duration-200",
                    langMenuOpen && "rotate-180 text-white"
                  )}
                  aria-hidden="true"
                />
              </div>
            </button>

            {langMenuOpen && (
              <div
                  role="listbox"
                  aria-label="Seleccionar idioma"
                  className="absolute right-3 left-3 z-40 mt-2 max-h-[360px] overflow-y-auto rounded-2xl border border-white/15 bg-[#1d1433] p-1.5 shadow-2xl ring-1 ring-black/40"
                >
                  {myCourses.length > 0 && (
                    <div className="mb-1 border-b border-white/10 px-2.5 py-1.5">
                      <div className="text-[10px] font-semibold tracking-wider text-white/50 uppercase">
                        Mis cursos ({myCourses.length})
                      </div>
                      <div className="mt-1 flex flex-wrap gap-1">
                        {myCourses.map((c) => (
                          <span
                            key={c.code}
                            className="inline-flex items-center gap-1 rounded-md bg-emerald-400/15 px-1.5 py-0.5 text-[10px] font-semibold text-emerald-300"
                          >
                            <GraduationCap size={10} aria-hidden="true" />
                            <span>{c.code.toUpperCase()}</span>
                            {typeof c.progressPercent === "number" && (
                              <span className="text-emerald-200/80">{c.progressPercent}%</span>
                            )}
                          </span>
                        ))}
                      </div>
                    </div>
                  )}
                {SIDEBAR_LANG_OPTIONS.map((item) => {
                  const isCurrent = item.code === activeLang;
                  return (
                    <button
                      key={item.code}
                      type="button"
                      role="option"
                      aria-selected={isCurrent}
                      onClick={() => handleSelectSidebarLang(item.code)}
                      className={cn(
                        "flex w-full items-center justify-between rounded-xl px-3 py-2 text-left text-sm transition-colors",
                        isCurrent
                          ? "bg-white/16 font-bold text-white"
                          : "font-medium text-white/80 hover:bg-white/9 hover:text-white"
                      )}
                    >
                      <span className="flex items-center gap-2">
                        <span>{item.label}</span>
                        <span className="text-xs text-white/45">{item.native}</span>
                      </span>
                      {isCurrent && <Check size={15} className="text-emerald-300" aria-hidden="true" />}
                    </button>
                  );
                })}
              </div>
            )}
          </div>

          <nav className="space-y-1 px-3 py-2" aria-label={"Principal"}>
            {navItems.map(({ label, href, icon: Icon }) => {
              const active = pathname === href || pathname?.startsWith(`${href}/`);
              return (
                <Link
                  key={href}
                  href={href}
                  onClick={onClose}
                  className={cn(
                    "flex items-center gap-3 rounded-xl px-3.5 py-2.5 text-sm font-medium transition-colors",
                    active
                      ? "bg-white/12 text-white"
                      : "text-white/75 hover:bg-white/8 hover:text-white"
                  )}
                >
                  <Icon size={18} strokeWidth={1.8} aria-hidden="true" />
                  <span>{label}</span>
                </Link>
              );
            })}

            <div className="mt-5 space-y-1 border-t border-white/10 pt-4">
              <Link
                href="/perfil"
                onClick={onClose}
                className="flex items-center gap-3 rounded-xl px-3.5 py-2.5 text-sm font-medium text-white/75 transition-colors hover:bg-white/8 hover:text-white"
              >
                <User size={18} strokeWidth={1.8} aria-hidden="true" />
                <span>{"Mi perfil"}</span>
              </Link>
              <Link
                href="/ajustes"
                onClick={onClose}
                className="flex items-center gap-3 rounded-xl px-3.5 py-2.5 text-sm font-medium text-white/75 transition-colors hover:bg-white/8 hover:text-white"
              >
                <Settings size={18} strokeWidth={1.8} aria-hidden="true" />
                <span>{"Ajustes"}</span>
              </Link>
            </div>
          </nav>
        </div>
      )}
    </aside>
  );

  if (onClose) {
    return open ? (
      <div className="fixed inset-0 z-40 flex min-[861px]:hidden">
        <div className="fixed inset-0 bg-black/50" onClick={onClose} />
        <div className="relative z-10">{content}</div>
      </div>
    ) : null;
  }

  return <div className="hidden min-[861px]:block">{content}</div>;
}