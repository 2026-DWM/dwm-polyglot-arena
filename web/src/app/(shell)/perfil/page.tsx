"use client";

import {
  Award,
  Brain,
  CalendarCheck,
  CheckCircle2,
  CreditCard,
  Flame,
  Route,
  Sparkles,
  Target,
  type LucideIcon,
} from "lucide-react";
import Link from "next/link";
import { ProfileAuthActions, useAuthState } from "@/components/shell/auth-controls";
import { CourseBadge } from "@/components/shell/course-badge";
import { Card } from "@/components/ui/card";
import { ProgressBar } from "@/components/ui/progress-bar";
import { StatCard } from "@/components/ui/stat-card";
import { es } from "@/i18n/es";
import { useProfile } from "@/lib/api/hooks";
import { cn } from "@/lib/cn";
import { formatNumber } from "@/lib/format";

const badgeIcons: Record<string, LucideIcon> = {
  sparkles: Sparkles,
  flame: Flame,
  "calendar-check": CalendarCheck,
  route: Route,
  brain: Brain,
  award: Award,
};

function AuthenticatedPerfil() {
  const { data: profile, isLoading, error } = useProfile();

  return (
    <div className="mx-auto max-w-[1040px] px-10 pt-8 pb-16 max-[860px]:px-4 max-[860px]:pt-5">
      {isLoading ? <p className="text-text2">{es.common.loading}</p> : null}

      {error ? (
        <Card>
          <h2 className="text-lg font-bold">{es.common.errorTitle}</h2>
          <p className="mt-1 text-sm text-text2">{es.common.apiOfflineHint}</p>
        </Card>
      ) : null}

      {profile ? (
        <div className="flex flex-col gap-8">
          <section aria-label={es.profile.statsTitle}>
            <div className="mb-4 flex flex-wrap items-center justify-between gap-3">
              <div>
                <h2 className="text-[20px] font-bold">{profile.user.name}</h2>
                <span className="text-sm text-text2">
                  @{profile.user.alias ?? profile.user.name.toLowerCase()} · {profile.user.role ?? "Usuario"} ·{" "}
                  {formatNumber(profile.totalXp)} XP
                </span>
              </div>
              <ProfileAuthActions />
            </div>
            <div className="grid grid-cols-4 gap-4 max-[1100px]:grid-cols-2 max-[520px]:grid-cols-1">
              <StatCard
                icon={Flame}
                tone="yellow"
                value={`${profile.summaryCards.streakDays}`}
                label={es.profile.statStreak}
              />
              <StatCard
                icon={CreditCard}
                tone="pink"
                value={formatNumber(profile.summaryCards.totalCredits)}
                label={es.profile.statCredits}
              />
              <StatCard
                icon={CheckCircle2}
                tone="cta"
                value={`${profile.summaryCards.lessonsCompleted}`}
                label={es.profile.statLessons}
              />
              <StatCard
                icon={Target}
                tone="border"
                value={`${profile.summaryCards.accuracyPercent}%`}
                label={es.profile.statAccuracy}
              />
            </div>
          </section>

          <section aria-label={es.profile.myCourses}>
            <h2 className="mb-4 text-[20px] font-bold">{es.profile.myCourses}</h2>
            {profile.myCourses.length === 0 ? (
              <Card>
                <p className="text-sm text-text2">{es.profile.noCourses}</p>
              </Card>
            ) : (
              <div className="grid grid-cols-2 gap-4 max-[860px]:grid-cols-1">
                {profile.myCourses.map((course) => (
                  <Card key={course.code} className="flex items-center gap-4">
                    <CourseBadge code={course.badge} />
                    <div className="min-w-0 flex-1">
                      <h3 className="text-base font-bold text-text">{course.name}</h3>
                      <p className="text-[13px] text-text2">
                        {course.level ?? "Principiante"} · {course.progressPercent ?? 0}%
                      </p>
                      <ProgressBar
                        value={course.progressPercent ?? 0}
                        max={100}
                        tone="cta"
                        size="sm"
                        label={course.name}
                        className="mt-2"
                      />
                    </div>
                    <Link
                      href={`/${course.code}/actividades`}
                      className="inline-flex h-11 flex-none items-center rounded-md border border-border px-4 text-[14px] font-semibold text-text no-underline transition-colors hover:border-text2"
                    >
                      {es.profile.goToCourse}
                    </Link>
                  </Card>
                ))}
              </div>
            )}
          </section>

          <section aria-label={es.profile.badges}>
            <h2 className="mb-4 text-[20px] font-bold">{es.profile.badges}</h2>
            <div className="grid grid-cols-3 gap-4 max-[1100px]:grid-cols-2 max-[520px]:grid-cols-1">
              {profile.badges.map((badge) => {
                const Icon = badgeIcons[badge.icon] ?? Award;
                return (
                  <Card
                    key={badge.id}
                    className={cn(
                      "flex items-start gap-3.5",
                      !badge.unlocked && "opacity-75",
                    )}
                  >
                    <span
                      aria-hidden="true"
                      className={cn(
                        "grid size-10 flex-none place-items-center rounded-md border",
                        badge.unlocked
                          ? "border-transparent bg-yellow text-on-pastel"
                          : "border-locked-border bg-locked text-locked-ico",
                      )}
                    >
                      <Icon size={20} strokeWidth={1.6} />
                    </span>
                    <div className="min-w-0">
                      <h3 className="text-[15px] font-bold text-text">{badge.name}</h3>
                      <p className="mt-0.5 text-[13px] text-text2">{badge.description}</p>
                      <p className="mt-2 text-[12px] font-semibold text-text2">
                        {badge.unlocked ? es.profile.unlocked : es.profile.locked} · +
                        {formatNumber(badge.rewardCredits)} créditos
                      </p>
                    </div>
                  </Card>
                );
              })}
            </div>
          </section>
        </div>
      ) : null}
    </div>
  );
}

export default function PerfilPage() {
  const authState = useAuthState();

  if (authState !== "authenticated") {
    return (
      <div className="mx-auto max-w-[620px] px-10 pt-8 pb-16 max-[860px]:px-4 max-[860px]:pt-5">
        <Card className="flex flex-col gap-4">
          <h2 className="text-[22px] font-bold text-text">
            {authState === "checking" ? "Comprobando sesión..." : "No has iniciado sesión"}
          </h2>
          <p className="text-[15px] text-text2">
            Inicia sesión con tu cuenta o crea una nueva para ver tu perfil, racha y resultados.
          </p>
          {authState === "guest" ? (
            <div>
              <ProfileAuthActions />
            </div>
          ) : null}
        </Card>
      </div>
    );
  }

  return <AuthenticatedPerfil />;
}