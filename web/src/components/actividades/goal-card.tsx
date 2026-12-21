import { Card } from "@/components/ui/card";
import { ProgressRing } from "@/components/ui/progress-ring";
import { es } from "@/i18n/es";
import type { DailyGoal } from "@/lib/api/types";

/** Meta diaria en XP. Escritorio: anillo grande con texto; móvil: versión compacta en una fila. */
export function GoalCard({ goal }: { goal: DailyGoal }) {
  const missing = Math.max(0, goal.target - goal.current);
  const label = es.home.dailyGoalRing(goal.current, goal.target);
  return (
    <Card className="max-[860px]:order-2">
      <div className="max-[860px]:hidden">
        <h3 className="text-base font-bold">{es.home.dailyGoal}</h3>
        <div className="mt-4 flex items-center gap-5">
          <ProgressRing value={goal.current} max={goal.target} size={104} label={label}>
            <div className="font-display text-[22px] leading-none font-extrabold">
              {goal.current}
              <small className="mt-[3px] block font-sans text-[11px] font-medium text-text2">
                {es.home.xpOf(goal.target)}
              </small>
            </div>
          </ProgressRing>
          <p className="text-sm text-text2">
            {missing > 0 ? (
              <>
                <b className="font-semibold text-text">{es.home.xpMissing(missing)}</b>{" "}
                {es.home.xpMissingHint}
              </>
            ) : (
              <b className="font-semibold text-text">{es.home.dailyGoalDone}</b>
            )}
          </p>
        </div>
      </div>

      <div className="hidden items-center gap-4 max-[860px]:flex">
        <ProgressRing value={goal.current} max={goal.target} size={68} label={label}>
          <span className="font-display text-[17px] font-extrabold">{goal.current}</span>
        </ProgressRing>
        <div>
          <h3 className="text-[15px] font-bold">{es.home.dailyGoal}</h3>
          <p className="mt-0.5 text-[13px] text-text2">
            {missing > 0
              ? `${es.home.xpProgress(goal.current, goal.target)} ${es.home.xpMissingShort(missing)}`
              : es.home.dailyGoalDone}
          </p>
        </div>
      </div>
    </Card>
  );
}
