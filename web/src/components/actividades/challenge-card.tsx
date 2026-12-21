import { Lightbulb } from "lucide-react";
import Link from "next/link";
import { Card } from "@/components/ui/card";
import { es } from "@/i18n/es";
import type { DailyChallenge, LangCode } from "@/lib/api/types";

const inverseLink =
  "inline-flex h-11 min-w-11 items-center justify-center rounded-md bg-on-pastel px-5 text-[15px] font-semibold text-yellow no-underline transition-opacity hover:opacity-90";

/** Problema del día (tarjeta amarilla pastel). */
export function ChallengeCard({
  challenge,
  lang,
}: {
  challenge: DailyChallenge;
  lang: LangCode;
}) {
  const href = `/${lang}/problema-del-dia`;
  const buttonLabel = challenge.completedToday
    ? es.home.dailyProblemCompleted
    : es.home.dailyProblemStart;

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
        <Link href={href} className={`${inverseLink} w-full`}>
          {buttonLabel}
        </Link>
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
        <Link href={href} className={`${inverseLink} ml-auto flex-none rounded-[11px] px-3.5`}>
          {challenge.completedToday ? es.home.dailyProblemCompleted : es.home.dailyProblemStartShort}
        </Link>
      </div>
    </Card>
  );
}
