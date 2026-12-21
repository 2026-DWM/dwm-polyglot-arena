"use client";

import { usePathname } from "next/navigation";
import {
  createContext,
  useContext,
  useEffect,
  useMemo,
  useRef,
  useState,
  type ReactNode,
  type RefObject,
} from "react";
import type { LangCode } from "@/lib/api/types";
import { parsePath } from "./routes";

type ShellState = {
  drawerOpen: boolean;
  setDrawerOpen: (open: boolean) => void;
  /** Botón de hamburguesa, para devolverle el foco al cerrar el menú. */
  burgerRef: RefObject<HTMLButtonElement | null>;
  /** Último curso visitado: se usa en rutas que no llevan idioma. */
  lastLang: LangCode;
  setLastLang: (lang: LangCode) => void;
};

const ShellContext = createContext<ShellState | null>(null);

const DEFAULT_LANG: LangCode = "en";

export function ShellProvider({ children }: { children: ReactNode }) {
  const [drawerOpen, setDrawerOpen] = useState(false);
  const [lastLang, setLastLang] = useState<LangCode>(DEFAULT_LANG);
  useEffect(() => {
    try {
      const saved = window.localStorage.getItem("polyglot_lang") as LangCode | null;
      if (saved) setLastLang(saved);
    } catch {}
  }, []);
  const burgerRef = useRef<HTMLButtonElement | null>(null);
  const value = useMemo(
    () => ({ drawerOpen, setDrawerOpen, burgerRef, lastLang, setLastLang }),
    [drawerOpen, lastLang],
  );
  return <ShellContext.Provider value={value}>{children}</ShellContext.Provider>;
}

export function useShell(): ShellState {
  const value = useContext(ShellContext);
  if (!value) throw new Error("useShell debe usarse dentro de ShellProvider");
  return value;
}

/** Idioma del curso actual: el de la URL si lo hay y, si no, el último visitado. */
export function useCurrentLang(): LangCode {
  const { lang } = parsePath(usePathname());
  const { lastLang, setLastLang } = useShell();
  useEffect(() => {
    if (lang) setLastLang(lang);
  }, [lang, setLastLang]);
  return lang ?? lastLang;
}
