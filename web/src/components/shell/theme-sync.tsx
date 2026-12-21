"use client";

import { useEffect } from "react";

export const THEME_STORAGE_KEY = "tilde_theme_mode";

export function applyThemeToDom(mode: string | null) {
  if (typeof document === "undefined") return;
  const root = document.documentElement;
  const prefersDark =
    typeof window !== "undefined" &&
    window.matchMedia &&
    window.matchMedia("(prefers-color-scheme: dark)").matches;

  if (mode === "Claro") {
    root.setAttribute("data-theme", "light");
    root.classList.remove("dark");
  } else if (mode === "Oscuro") {
    root.setAttribute("data-theme", "dark");
    root.classList.add("dark");
  } else {
    root.removeAttribute("data-theme");
    root.classList.toggle("dark", Boolean(prefersDark));
  }
}

export function ThemeSync() {
  useEffect(() => {
    const readAndApply = () => {
      try {
        const saved = window.localStorage.getItem(THEME_STORAGE_KEY);
        if (saved) applyThemeToDom(saved);
      } catch {}
    };

    readAndApply();
    window.addEventListener("storage", readAndApply);
    window.addEventListener("tilde-theme-change", readAndApply);
    return () => {
      window.removeEventListener("storage", readAndApply);
      window.removeEventListener("tilde-theme-change", readAndApply);
    };
  }, []);

  return null;
}