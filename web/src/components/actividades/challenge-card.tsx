import { Lightbulb } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { es } from "@/i18n/es";
import type { DailyChallenge } from "@/lib/api/types";

/** Problema del día. El reto aún no existe: el botón está desactivado. */
export function ChallengeCard({ challenge }: { challenge: DailyChallenge }) {
  return (
    <Card tone="yellow" className="max-[860px]:order-3">
      <div className="max-[860px]:hidden">
        <span className="inline-flex items-center gap-1.5 text-[13px] font-semibold">
          <Lightbulb size={18} strokeWidth={1.6} aria-hidden="true" />
          {es.home.dailyProblem}
        </span>
        <h3 className="mt-2.5 mb-1.5 text-lg font-bold">{challenge.title}</h3>
        <p className="mb-[18px] text-sm opacity-85">
          {es.home.dailyProblemInfo(challenge.minutes, challenge.rewardXp)}
        </p>
        <Button variant="inverse" disabled className="w-full">
          {es.home.dailyProblemStart}
        </Button>
      </div>

      <div className="hidden items-center gap-3.5 max-[860px]:flex">
        <span className="grid size-10 flex-none place-items-center rounded-[11px] bg-on-pastel text-yellow">
          <Lightbulb size={20} strokeWidth={1.6} aria-hidden="true" />
        </span>
        <div>
          <h3 className="text-[15px] font-bold">{es.home.dailyProblem}</h3>
          <p className="text-[13px] opacity-85">
            {es.home.dailyProblemInfoShort(challenge.minutes, challenge.rewardXp)}
          </p>
        </div>
        <Button variant="inverse" disabled className="ml-auto flex-none rounded-[11px] px-3.5">
          {es.home.dailyProblemStartShort}
        </Button>
      </div>
    </Card>
  );
}
