"use client";

import { ChevronsUpDown, X } from "lucide-react";
import Link from "next/link";
import { usePathname } from "next/navigation";
import { useEffect, useRef } from "react";
import { es } from "@/i18n/es";
import { useCourses } from "@/lib/api/hooks";
import { cn } from "@/lib/cn";
import { CourseBadge } from "./course-badge";
import { Logo } from "./logo";
import { navOrder, parsePath, sectionHref, sections } from "./routes";
import { useCurrentLang, useShell } from "./shell-context";

/** Ancho a partir del cual el sidebar es fijo; por debajo es un panel lateral. */
const DESKTOP_QUERY = "(min-width: 861px)";

export function Sidebar() {
  const { drawerOpen, setDrawerOpen, burgerRef } = useShell();
  const lang = useCurrentLang();
  const pathname = usePathname();
  const { section: activeSection } = parsePath(pathname);
  const { data: courses } = useCourses();
  const course = courses?.find((item) => item.code === lang);
  const closeRef = useRef<HTMLButtonElement>(null);
  const wasOpen = useRef(false);

  // Foco: al abrir va al botón de cerrar; al cerrar vuelve a la hamburguesa.
  useEffect(() => {
    if (drawerOpen) closeRef.current?.focus();
    else if (wasOpen.current) burgerRef.current?.focus();
    wasOpen.current = drawerOpen;
  }, [drawerOpen, burgerRef]);

  // Con el panel abierto: Esc lo cierra y el fondo no hace scroll.
  useEffect(() => {
    if (!drawerOpen) return;
    const onKeyDown = (event: KeyboardEvent) => {
      if (event.key === "Escape") setDrawerOpen(false);
    };
    document.addEventListener("keydown", onKeyDown);
    const previousOverflow = document.documentElement.style.overflow;
    document.documentElement.style.overflow = "hidden";
    return () => {
      document.removeEventListener("keydown", onKeyDown);
      document.documentElement.style.overflow = previousOverflow;
    };
  }, [drawerOpen, setDrawerOpen]);

  // Al ensanchar la ventana el sidebar pasa a ser fijo: se cierra el panel.
  useEffect(() => {
    const query = window.matchMedia(DESKTOP_QUERY);
    const onChange = (event: MediaQueryListEvent) => {
      if (event.matches) setDrawerOpen(false);
    };
    query.addEventListener("change", onChange);
    return () => query.removeEventListener("change", onChange);
  }, [setDrawerOpen]);

  return (
    <>
      <aside
        id="sidebar"
        aria-label={es.shell.mainMenu}
        data-open={drawerOpen}
        className={cn(
          "fixed inset-y-0 left-0 z-10 flex w-[252px] flex-col border-r border-sb-border bg-sidebar px-4 py-6 text-sb-text",
          // ≤860px: panel lateral alineado con la columna del contenido.
          "max-[860px]:left-[max(0px,calc(50%-var(--maxw)/2))] max-[860px]:z-20 max-[860px]:w-[min(86vw,300px)]",
          "max-[860px]:invisible max-[860px]:-translate-x-full max-[860px]:overflow-y-auto",
          "max-[860px]:pt-[calc(16px+env(safe-area-inset-top))] max-[860px]:pb-[calc(16px+env(safe-area-inset-bottom))]",
          // Visible al instante al abrir (para poder enfocar) y oculto tras deslizarse al cerrar.
          "max-[860px]:[transition:transform_220ms,visibility_0s_linear_220ms] max-[860px]:data-[open=true]:[transition:transform_220ms,visibility_0s]",
          "max-[860px]:data-[open=true]:visible max-[860px]:data-[open=true]:translate-x-0",
        )}
      >
        <div className="flex items-center justify-between px-2.5 pt-1 pb-7 max-[860px]:px-1.5 max-[860px]:pt-0 max-[860px]:pb-6">
          <Logo />
          <button
            ref={closeRef}
            type="button"
            aria-label={es.shell.closeMenu}
            onClick={() => setDrawerOpen(false)}
            className="hidden size-11 place-items-center rounded-md border border-sb-border text-sb-text focus-visible:outline-sb-text max-[860px]:grid"
          >
            <X size={22} strokeWidth={1.6} aria-hidden="true" />
          </button>
        </div>

        <button
          type="button"
          disabled
          aria-haspopup="dialog"
          aria-label={es.shell.changeCourse}
          className={cn(
            "mb-5 flex min-h-14 w-full items-center gap-3 rounded-md border border-[color-mix(in_srgb,var(--sb-text)_22%,transparent)] bg-transparent px-3 py-2 text-left text-sb-text transition-colors",
            "focus-visible:outline-sb-text focus-visible:outline-offset-2",
            "enabled:cursor-pointer enabled:hover:border-[color-mix(in_srgb,var(--sb-text)_40%,transparent)] enabled:hover:bg-sb-hover",
            "disabled:cursor-not-allowed disabled:opacity-50",
          )}
        >
          <CourseBadge code={course?.badge ?? ""} />
          <span>
            <small className="block text-xs leading-tight text-sb-muted">
              {es.shell.currentCourse}
            </small>
            <b className="block text-[15px] leading-[1.3] font-semibold">{course?.name ?? ""}</b>
          </span>
          <ChevronsUpDown
            size={18}
            strokeWidth={1.6}
            aria-hidden="true"
            className="ml-auto flex-none text-sb-muted"
          />
        </button>

        <nav aria-label={es.nav.label}>
          <ul className="flex list-none flex-col gap-1">
            {navOrder.map((entry, index) => {
              if (entry === "separator") {
                return (
                  <li
                    key={`separator-${index}`}
                    role="presentation"
                    className="mx-1 my-2.5 h-px bg-sb-border opacity-60"
                  />
                );
              }
              const Icon = sections[entry].icon;
              const active = activeSection === entry;
              return (
                <li key={entry}>
                  <Link
                    href={sectionHref(entry, lang)}
                    aria-current={active ? "page" : undefined}
                    onClick={() => setDrawerOpen(false)}
                    className={cn(
                      "flex h-11 items-center gap-3.5 rounded-md px-3 text-[15px] font-medium text-sb-muted no-underline transition-colors",
                      "focus-visible:-outline-offset-2 focus-visible:outline-sb-text",
                      "not-aria-[current=page]:hover:bg-sb-hover not-aria-[current=page]:hover:text-sb-text",
                      "not-aria-[current=page]:active:bg-[color-mix(in_srgb,var(--sb-text)_14%,transparent)] not-aria-[current=page]:active:text-sb-text",
                      "aria-[current=page]:bg-pink aria-[current=page]:font-semibold aria-[current=page]:text-on-pastel",
                      "max-[860px]:min-h-12",
                    )}
                  >
                    <Icon size={20} strokeWidth={1.6} aria-hidden="true" className="flex-none" />
                    <span>{es.nav[entry]}</span>
                  </Link>
                </li>
              );
            })}
          </ul>
        </nav>
      </aside>

      <div
        aria-hidden="true"
        onClick={() => setDrawerOpen(false)}
        data-open={drawerOpen}
        className={cn(
          "fixed inset-0 z-[19] invisible bg-black/45 opacity-0 transition-[opacity,visibility] duration-200",
          "data-[open=true]:visible data-[open=true]:opacity-100 min-[861px]:hidden",
        )}
      />
    </>
  );
}
