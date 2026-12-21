"use client";

import { CreditCard, Flame, Menu } from "lucide-react";
import { usePathname } from "next/navigation";
import type { ReactNode } from "react";
import { Pill } from "@/components/ui/pill";
import { es } from "@/i18n/es";
import { useCourses, useUnit, useUser } from "@/lib/api/hooks";
import { formatNumber } from "@/lib/format";
import { AuthControls, useAuthState } from "./auth-controls";
import { Logo } from "./logo";
import { parsePath } from "./routes";
import { useCurrentLang, useShell } from "./shell-context";

type Heading = { title: string; subtitle?: string; subtitleShort?: string };

function Title({ heading, className }: { heading: Heading; className: string }): ReactNode {
  return <h1 className={className}>{heading.title}</h1>;
}

function HeadingMarkup({ heading, mode }: { heading: Heading; mode: "desktop" | "mobile" }) {
  if (mode === "desktop") {
    return (
      <div className="min-w-0 max-[860px]:hidden">
        <Title heading={heading} className="text-xl font-bold" />
        {heading.subtitle ? <p className="text-sm text-text2">{heading.subtitle}</p> : null}
      </div>
    );
  }

  return (
    <div className="hidden px-4 pt-5 pb-1 max-[860px]:block min-[521px]:max-[860px]:px-6">
      <Title heading={heading} className="text-[22px] font-extrabold" />
      {(heading.subtitleShort ?? heading.subtitle) ? (
        <p className="mt-0.5 text-sm text-text2">{heading.subtitleShort ?? heading.subtitle}</p>
      ) : null}
    </div>
  );
}

function AuthenticatedHeading({ mode }: { mode: "desktop" | "mobile" }) {
  const pathname = usePathname();
  const { section, lang: routeLang } = parsePath(pathname);
  const lang = useCurrentLang();
  const { data: user } = useUser();
  const { data: unit } = useUnit(lang);
  const { data: courses } = useCourses();

  let heading: Heading;
  if (pathname === "/acceso") {
    heading = { title: "Acceso a un aprendizaje autónomo" };
  } else if (section === "activities") {
    heading = {
      title: user ? es.home.greeting(user.name) : "",
      subtitle: unit ? es.home.today(unit.todayTopic, unit.estimatedMinutes) : undefined,
      subtitleShort: unit ? es.home.todayShort(unit.todayTopic, unit.estimatedMinutes) : undefined,
    };
  } else if (!section) {
    heading = { title: es.brand };
  } else {
    const courseName = courses?.find((course) => course.code === lang)?.name;
    heading = { title: es.nav[section], subtitle: routeLang ? courseName : undefined };
  }

  return <HeadingMarkup heading={heading} mode={mode} />;
}

function GuestHeading({ mode }: { mode: "desktop" | "mobile" }) {
  const pathname = usePathname();
  const { section, lang: routeLang } = parsePath(pathname);
  const lang = useCurrentLang();
  const { data: courses } = useCourses();

  let heading: Heading;
  if (pathname === "/acceso") {
    heading = { title: "Acceso a un aprendizaje autónomo" };
  } else if (!section) {
    heading = { title: es.brand };
  } else {
    const courseName = courses?.find((course) => course.code === lang)?.name;
    heading = { title: es.nav[section], subtitle: routeLang ? courseName : undefined };
  }

  return <HeadingMarkup heading={heading} mode={mode} />;
}

function Pills() {
  const { data: user } = useUser();
  if (!user) return null;
  return (
    <div className="flex flex-wrap gap-2.5 max-[860px]:gap-2">
      <Pill tone="yellow" icon={Flame} className="max-[860px]:h-8">
        <span className="max-[860px]:hidden">{es.shell.streak(user.streakDays)}</span>
        <span
          className="hidden max-[860px]:inline"
          aria-label={es.shell.streakLabel(user.streakDays)}
        >
          {es.shell.streakShort(user.streakDays)}
        </span>
      </Pill>
      <Pill tone="pink" icon={CreditCard} className="max-[860px]:h-8">
        <span className="sr-only">{es.shell.credits}: </span>
        <span title={es.shell.credits}>{formatNumber(user.credits)}</span>
      </Pill>
    </div>
  );
}

export function Topbar() {
  const pathname = usePathname();
  const { drawerOpen, setDrawerOpen, burgerRef } = useShell();
  const authState = useAuthState();

  return (
    <>
      <header className="sticky top-0 z-[5] flex items-center justify-between gap-4 border-b border-border bg-bg px-10 py-[18px] max-[860px]:px-4 max-[860px]:pt-[calc(12px+env(safe-area-inset-top))] max-[860px]:pb-3 min-[521px]:max-[860px]:px-6">
        <div className="flex min-w-0 items-center gap-3 max-[860px]:gap-2">
          <button
            ref={burgerRef}
            type="button"
            aria-label={es.shell.openMenu}
            aria-controls="sidebar"
            aria-expanded={drawerOpen}
            onClick={() => setDrawerOpen(!drawerOpen)}
            className="-ml-2 hidden size-11 flex-none cursor-pointer place-items-center rounded-md text-text max-[860px]:grid"
          >
            <Menu size={22} strokeWidth={1.6} aria-hidden="true" />
          </button>
          <span className="hidden max-[860px]:inline-flex">
            <Logo />
          </span>
          {authState === "authenticated" ? (
            <AuthenticatedHeading mode="desktop" />
          ) : (
            <GuestHeading mode="desktop" />
          )}
        </div>
        <div className="flex flex-wrap items-center justify-end gap-2.5 max-[860px]:gap-2">
          {authState === "authenticated" && !pathname?.startsWith("/acceso") && !pathname?.startsWith("/empezar") ? <Pills /> : null}
          {!pathname?.startsWith("/acceso") && !pathname?.startsWith("/empezar") && <AuthControls />}
        </div>
      </header>

      {authState === "authenticated" ? (
        <AuthenticatedHeading mode="mobile" />
      ) : (
        <GuestHeading mode="mobile" />
      )}
    </>
  );
}