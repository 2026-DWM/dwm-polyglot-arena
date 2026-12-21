"use client";

import Link from "next/link";
import { useAuthState } from "@/components/shell/auth-controls";
import { useCurrentLang } from "@/components/shell/shell-context";
import { Card } from "@/components/ui/card";
import { es } from "@/i18n/es";
import { useDailyChallenge, useDailyGoal, useUnit } from "@/lib/api/hooks";
import { ChallengeCard } from "./challenge-card";
import { GoalCard } from "./goal-card";
import { RoutePath } from "./route-path";
import { UnitCard } from "./unit-card";

function AuthenticatedActividades() {
  const lang = useCurrentLang();
  const { data: unit } = useUnit(lang);
  const { data: goal } = useDailyGoal();
  const { data: challenge } = useDailyChallenge(lang);

  return (
    <div className="mx-auto grid max-w-[1080px] grid-cols-[minmax(0,1fr)_320px] gap-10 px-10 pt-8 pb-20 max-[1100px]:grid-cols-1 max-[1100px]:gap-7 max-[860px]:flex max-[860px]:flex-col max-[860px]:gap-3 max-[860px]:px-4 max-[860px]:pt-4 max-[860px]:pb-16 min-[521px]:max-[860px]:px-6 min-[521px]:max-[860px]:pt-5">
      <section aria-label={es.home.route} className="max-[860px]:contents">
        {unit ? <UnitCard unit={unit} /> : null}
        {unit ? <RoutePath nodes={unit.nodes} lang={lang} unitNumber={unit.number} /> : null}
      </section>

      <aside
        aria-label={es.home.summary}
        className="sticky top-24 flex flex-col gap-5 self-start max-[1100px]:static max-[1100px]:order-first max-[860px]:contents"
      >
        {goal ? <GoalCard goal={goal} /> : null}
        {challenge ? <ChallengeCard challenge={challenge} lang={lang} /> : null}
      </aside>
    </div>
  );
}

export function ActividadesScreen() {
  const authState = useAuthState();

  if (authState !== "authenticated") {
    return (
      <div className="mx-auto max-w-[620px] px-10 pt-8 pb-16 max-[860px]:px-4 max-[860px]:pt-5">
        <Card className="flex flex-col gap-3">
          <p className="text-[15px] text-text2">
            {authState === "checking"
              ? "Comprobando tu sesión..."
              : "Inicia sesión para ver tus actividades y progreso."}
          </p>
          {authState === "guest" ? (
            <div>
              <Link
                href="/acceso"
                className="inline-flex h-11 items-center rounded-md bg-cta px-5 text-[15px] font-semibold text-cta-text no-underline transition-colors hover:bg-cta-hover"
              >
                Iniciar sesión
              </Link>
            </div>
          ) : null}
        </Card>
      </div>
    );
  }

  return <AuthenticatedActividades />;
}