"use client";

import { Flame } from "lucide-react";
import { useCurrentLang } from "@/components/shell/shell-context";
import { Card } from "@/components/ui/card";
import { Pill } from "@/components/ui/pill";
import { es } from "@/i18n/es";
import { useRanking } from "@/lib/api/hooks";
import { cn } from "@/lib/cn";
import { formatNumber } from "@/lib/format";

export default function RankingPage() {
  const lang = useCurrentLang();
  const { data: entries, isLoading, error } = useRanking(lang);

  return (
    <div className="mx-auto max-w-[820px] px-10 pt-8 pb-16 max-[860px]:px-4 max-[860px]:pt-5">
      <p className="mb-5 text-[15px] text-text2">{es.ranking.subtitle}</p>

      {isLoading ? <p className="text-text2">{es.common.loading}</p> : null}

      {error ? (
        <Card>
          <h2 className="text-lg font-bold">{es.common.errorTitle}</h2>
          <p className="mt-1 text-sm text-text2">{es.common.apiOfflineHint}</p>
        </Card>
      ) : null}

      {entries && entries.length > 0 ? (
        <Card padded={false} className="overflow-hidden">
          <div className="grid grid-cols-[56px_minmax(0,1fr)_120px_110px] items-center gap-3 border-b border-border px-6 py-3 text-[13px] font-semibold text-text2 max-[520px]:grid-cols-[44px_minmax(0,1fr)_88px] max-[520px]:px-4">
            <span>#</span>
            <span>{es.ranking.alias}</span>
            <span className="text-right">{es.ranking.weeklyXp}</span>
            <span className="text-right max-[520px]:hidden">{es.ranking.streak}</span>
          </div>
          <ul className="divide-y divide-border">
            {entries.map((entry) => (
              <li
                key={entry.alias}
                className={cn(
                  "grid grid-cols-[56px_minmax(0,1fr)_120px_110px] items-center gap-3 px-6 py-3.5 max-[520px]:grid-cols-[44px_minmax(0,1fr)_88px] max-[520px]:px-4",
                  entry.isCurrentUser && "bg-pink/25",
                )}
              >
                <span className="font-display text-base font-bold text-text">
                  {entry.position}
                </span>
                <span className="flex min-w-0 items-center gap-2 truncate text-[15px] font-medium text-text">
                  <span className="truncate">{entry.alias}</span>
                  {entry.isCurrentUser ? (
                    <span className="rounded-full bg-pink px-2.5 py-0.5 text-[12px] font-semibold text-on-pastel">
                      {es.ranking.you}
                    </span>
                  ) : null}
                </span>
                <span className="text-right font-display text-[15px] font-bold text-text">
                  {formatNumber(entry.weeklyXp)} XP
                </span>
                <span className="flex justify-end max-[520px]:hidden">
                  <Pill tone="yellow" icon={Flame} className="h-7 px-2.5 text-[13px]">
                    {entry.streakDays}
                  </Pill>
                </span>
              </li>
            ))}
          </ul>
        </Card>
      ) : null}

      {entries && entries.length === 0 ? (
        <Card>
          <p className="text-sm text-text2">{es.ranking.empty}</p>
        </Card>
      ) : null}
    </div>
  );
}
