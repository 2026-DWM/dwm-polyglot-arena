"use client";

import { ChevronsUpDown, X } from "lucide-react";
import { usePathname, useRouter } from "next/navigation";
import { useRef, useState } from "react";
import { Button } from "@/components/ui/button";
import { Dialog } from "@/components/ui/dialog";
import { ProgressBar } from "@/components/ui/progress-bar";
import { es } from "@/i18n/es";
import { useCourses, useStartCourse } from "@/lib/api/hooks";
import type { Course, LangCode } from "@/lib/api/types";
import { cn } from "@/lib/cn";
import { CourseBadge } from "./course-badge";
import { pathForLang } from "./routes";
import { useCurrentLang, useShell } from "./shell-context";

function CourseCard({
  course,
  current,
  onSelect,
  buttonRef,
}: {
  course: Course;
  current: boolean;
  onSelect: (code: LangCode) => void;
  buttonRef?: React.Ref<HTMLButtonElement>;
}) {
  return (
    <button
      ref={buttonRef}
      type="button"
      aria-current={current}
      onClick={() => onSelect(course.code)}
      className={cn(
        "flex w-full cursor-pointer items-center gap-3 rounded-md border bg-bg p-3 text-left transition-colors",
        "hover:border-text2 focus-visible:outline-offset-2",
        current ? "border-cta" : "border-border",
      )}
    >
      <CourseBadge code={course.badge} line={!course.started} />
      <span className="min-w-0 flex-1">
        <b className="block text-[15px] font-semibold">{course.name}</b>
        <small className="text-[13px] text-text2">
          {course.started
            ? es.courseSwitcher.levelProgress(course.level ?? "", course.progressPercent ?? 0)
            : es.courseSwitcher.notStarted}
        </small>
        {course.started ? (
          <ProgressBar
            size="sm"
            value={course.progressPercent ?? 0}
            max={100}
            label={course.name}
            className="mt-1.5"
          />
        ) : null}
      </span>
      {current ? (
        <span className="flex-none rounded-full bg-cta px-2.5 py-[3px] text-xs font-semibold text-cta-text">
          {es.courseSwitcher.current}
        </span>
      ) : !course.started ? (
        <span className="flex-none rounded-full border border-border px-2.5 py-[3px] text-xs font-semibold text-text2">
          {es.courseSwitcher.isNew}
        </span>
      ) : null}
    </button>
  );
}

/** Botón del sidebar con el curso actual y el panel para cambiar de curso o empezar uno nuevo. */
export function CourseSwitcher() {
  const router = useRouter();
  const pathname = usePathname();
  const lang = useCurrentLang();
  const { setLastLang, setDrawerOpen } = useShell();
  const { data: courses } = useCourses();
  const startCourse = useStartCourse();

  const [panelOpen, setPanelOpen] = useState(false);
  const [pending, setPending] = useState<LangCode | null>(null);
  const firstCardRef = useRef<HTMLButtonElement>(null);
  const confirmRef = useRef<HTMLButtonElement>(null);

  const current = courses?.find((course) => course.code === lang);
  const pendingCourse = courses?.find((course) => course.code === pending);
  const started = courses?.filter((course) => course.started) ?? [];
  const available = courses?.filter((course) => !course.started) ?? [];

  /** Cambia de curso y navega a la misma sección en el otro idioma. */
  function goToCourse(code: LangCode) {
    setLastLang(code);
    const target = pathForLang(pathname, code);
    if (target !== pathname) router.push(target);
    setPending(null);
    setPanelOpen(false);
    setDrawerOpen(false);
  }

  function handleSelect(code: LangCode) {
    const course = courses?.find((item) => item.code === code);
    if (!course) return;
    if (course.started) goToCourse(code);
    else setPending(code);
  }

  async function handleConfirm() {
    if (!pending) return;
    const code = pending;
    await startCourse.mutateAsync(code);
    goToCourse(code);
  }

  return (
    <>
      <button
        type="button"
        aria-haspopup="dialog"
        aria-label={es.shell.changeCourse}
        onClick={() => setPanelOpen(true)}
        className={cn(
          "mb-5 flex min-h-14 w-full cursor-pointer items-center gap-3 rounded-md border bg-transparent px-3 py-2 text-left text-sb-text transition-colors",
          "border-[color-mix(in_srgb,var(--sb-text)_22%,transparent)] hover:border-[color-mix(in_srgb,var(--sb-text)_40%,transparent)] hover:bg-sb-hover",
          "focus-visible:outline-sb-text focus-visible:outline-offset-2",
        )}
      >
        <CourseBadge code={current?.badge ?? ""} />
        <span>
          <small className="block text-xs leading-tight text-sb-muted">
            {es.shell.currentCourse}
          </small>
          <b className="block text-[15px] leading-[1.3] font-semibold">{current?.name ?? ""}</b>
        </span>
        <ChevronsUpDown
          size={18}
          strokeWidth={1.6}
          aria-hidden="true"
          className="ml-auto flex-none text-sb-muted"
        />
      </button>

      <Dialog
        open={panelOpen}
        onClose={() => setPanelOpen(false)}
        initialFocus={firstCardRef}
        labelledBy="course-panel-title"
        className={cn(
          "fixed top-[76px] left-[268px] max-h-[calc(100vh-100px)] w-[min(380px,calc(100vw-32px))] overflow-auto rounded-lg backdrop:bg-black/30",
          "max-[860px]:top-1/2 max-[860px]:left-1/2 max-[860px]:-translate-x-1/2 max-[860px]:-translate-y-1/2",
        )}
      >
        <div className="p-5">
          <div className="flex items-center justify-between gap-3">
            <h2 id="course-panel-title" className="text-[17px] font-bold">
              {es.courseSwitcher.title}
            </h2>
            <button
              type="button"
              aria-label={es.courseSwitcher.close}
              onClick={() => setPanelOpen(false)}
              className="grid size-9 cursor-pointer place-items-center rounded-[10px] text-text2 hover:text-text max-[860px]:size-11"
            >
              <X size={20} strokeWidth={1.6} aria-hidden="true" />
            </button>
          </div>
          <p className="mt-0.5 text-[13px] text-text2">{es.courseSwitcher.subtitle}</p>

          <p className="mt-[18px] mb-2 text-xs font-semibold text-text2">
            {es.courseSwitcher.started}
          </p>
          <div className="grid gap-2">
            {started.map((course, index) => (
              <CourseCard
                key={course.code}
                course={course}
                current={course.code === lang}
                onSelect={handleSelect}
                buttonRef={index === 0 ? firstCardRef : undefined}
              />
            ))}
          </div>

          <p className="mt-[18px] mb-2 text-xs font-semibold text-text2">
            {es.courseSwitcher.available}
          </p>
          <div className="grid gap-2">
            {available.map((course) => (
              <CourseCard
                key={course.code}
                course={course}
                current={false}
                onSelect={handleSelect}
              />
            ))}
          </div>
        </div>
      </Dialog>

      <Dialog
        open={pending !== null}
        onClose={() => setPending(null)}
        initialFocus={confirmRef}
        role="alertdialog"
        labelledBy="course-confirm-title"
        describedBy="course-confirm-body"
        className="fixed inset-0 m-auto w-[min(420px,calc(100%-32px))] rounded-lg backdrop:bg-black/50"
      >
        <div className="p-6">
          {pendingCourse ? (
            <CourseBadge code={pendingCourse.badge} className="mb-4 size-12 text-base" />
          ) : null}
          <h2 id="course-confirm-title" className="mb-2 text-xl font-extrabold">
            {pendingCourse ? es.courseSwitcher.confirmTitle(pendingCourse.name) : ""}
          </h2>
          <p id="course-confirm-body" className="mb-6 text-sm text-text2">
            {es.courseSwitcher.confirmBody(current?.name ?? "")}
          </p>
          <div className="flex flex-wrap justify-end gap-3">
            <Button variant="secondary" onClick={() => setPending(null)}>
              {es.courseSwitcher.cancel}
            </Button>
            <Button ref={confirmRef} onClick={handleConfirm} disabled={startCourse.isPending}>
              {es.courseSwitcher.confirm}
            </Button>
          </div>
        </div>
      </Dialog>
    </>
  );
}
