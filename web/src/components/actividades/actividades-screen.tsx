"use client";

import { Button } from "@/components/ui/button";
import { es } from "@/i18n/es";
import { useDailyChallenge, useDailyGoal, useUnit } from "@/lib/api/hooks";
import { useCurrentLang } from "@/components/shell/shell-context";
import { ChallengeCard } from "./challenge-card";
import { GoalCard } from "./goal-card";
import { RoutePath } from "./route-path";
import { UnitCard } from "./unit-card";

/**
 * Pantalla de Actividades del curso actual.
 * ≥1101px: ruta a la izquierda y resumen a la derecha. 861–1100px: resumen apilado arriba.
 * ≤860px: una columna (unidad, meta, problema del día, ruta) con «Continuar» fijo abajo.
 */
export function ActividadesScreen() {
  const lang = useCurrentLang();
  const { data: unit } = useUnit(lang);
  const { data: goal } = useDailyGoal();
  const { data: challenge } = useDailyChallenge(lang);

  return (
    <>
      <div className="mx-auto grid max-w-[1080px] grid-cols-[minmax(0,1fr)_320px] gap-10 px-10 pt-8 pb-20 max-[1100px]:grid-cols-1 max-[1100px]:gap-7 max-[860px]:flex max-[860px]:flex-col max-[860px]:gap-3 max-[860px]:px-4 max-[860px]:pt-4 max-[860px]:pb-[calc(72px+24px+env(safe-area-inset-bottom))] min-[521px]:max-[860px]:px-6 min-[521px]:max-[860px]:pt-5">
        <section aria-label={es.home.route} className="max-[860px]:contents">
          {unit ? <UnitCard unit={unit} /> : null}
          {unit ? <RoutePath nodes={unit.nodes} /> : null}
        </section>

        <aside
          aria-label={es.home.summary}
          className="sticky top-24 flex flex-col gap-5 self-start max-[1100px]:static max-[1100px]:order-first max-[860px]:contents"
        >
          {goal ? <GoalCard goal={goal} /> : null}
          {challenge ? <ChallengeCard challenge={challenge} /> : null}
          <Button disabled className="w-full max-[860px]:hidden">
            {es.home.continue}
          </Button>
        </aside>
      </div>

      {/* Móvil: «Continuar» fijo al pie de la columna. */}
      <div className="fixed bottom-0 left-1/2 z-[6] hidden w-[min(100%,var(--maxw))] -translate-x-1/2 border-t border-border bg-bg px-4 pt-3 pb-[calc(12px+env(safe-area-inset-bottom))] max-[860px]:block">
        <Button disabled className="h-12 w-full">
          {es.home.continue}
        </Button>
      </div>
    </>
  );
}
