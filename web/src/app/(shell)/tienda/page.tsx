"use client";

import { CreditCard, Frame, Moon, Snowflake, type LucideIcon } from "lucide-react";
import { useState } from "react";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { Pill } from "@/components/ui/pill";
import { es } from "@/i18n/es";
import { useProfile, usePurchaseItem, useStore, useUser } from "@/lib/api/hooks";
import { formatNumber } from "@/lib/format";

const itemIcons: Record<string, LucideIcon> = {
  snowflake: Snowflake,
  frame: Frame,
  moon: Moon,
};

export default function TiendaPage() {
  const { data: user } = useUser();
  const { data: profile } = useProfile();
  const { data: items, isLoading, error } = useStore();
  const purchase = usePurchaseItem();
  const [feedback, setFeedback] = useState<string | null>(null);

  async function handleBuy(itemId: string) {
    setFeedback(null);
    const res = await purchase.mutateAsync(itemId);
    setFeedback(es.store.purchased(res.item.name));
  }

  return (
    <div className="mx-auto max-w-[960px] px-10 pt-8 pb-16 max-[860px]:px-4 max-[860px]:pt-5">
      <div className="mb-6 flex flex-wrap items-center justify-between gap-4">
        <div>
          <p className="text-[15px] text-text2">{es.store.subtitle}</p>
          {profile ? (
            <p className="mt-1 text-[13px] font-semibold text-text2">
              {es.store.freezesCount(profile.streakFreezes)}
            </p>
          ) : null}
        </div>
        {user ? (
          <Pill tone="pink" icon={CreditCard}>
            {es.store.availableCredits}: {formatNumber(user.credits)}
          </Pill>
        ) : null}
      </div>

      {feedback ? (
        <Card tone="yellow" className="mb-5 p-4">
          <p className="text-sm font-semibold">{feedback}</p>
        </Card>
      ) : null}

      {purchase.error ? (
        <Card className="mb-5 border-error p-4">
          <p className="text-sm font-semibold text-error">{purchase.error.message}</p>
        </Card>
      ) : null}

      {isLoading ? <p className="text-text2">{es.common.loading}</p> : null}

      {error ? (
        <Card>
          <h2 className="text-lg font-bold">{es.common.errorTitle}</h2>
          <p className="mt-1 text-sm text-text2">{es.common.apiOfflineHint}</p>
        </Card>
      ) : null}

      {items ? (
        <div className="grid grid-cols-3 gap-5 max-[1100px]:grid-cols-2 max-[520px]:grid-cols-1">
          {items.map((item) => {
            const Icon = itemIcons[item.icon] ?? Snowflake;
            const canAfford = (user?.credits ?? 0) >= item.priceCredits;
            return (
              <Card key={item.id} className="flex flex-col justify-between gap-5">
                <div>
                  <span
                    aria-hidden="true"
                    className="grid size-10 place-items-center rounded-md border border-border bg-bg text-text"
                  >
                    <Icon size={20} strokeWidth={1.6} />
                  </span>
                  <h2 className="mt-4 text-lg font-bold text-text">{item.name}</h2>
                  <p className="mt-1.5 text-sm text-text2">{item.description}</p>
                </div>

                <div className="flex flex-col gap-3">
                  <div className="flex items-center gap-1.5 text-[15px] font-semibold text-text">
                    <CreditCard size={18} strokeWidth={1.6} aria-hidden="true" />
                    <span>{formatNumber(item.priceCredits)}</span>
                  </div>
                  <Button
                    disabled={item.owned || !canAfford || purchase.isPending}
                    onClick={() => handleBuy(item.id)}
                    className="w-full"
                  >
                    {item.owned
                      ? es.store.owned
                      : !canAfford
                        ? es.store.noCredits
                        : es.store.buy}
                  </Button>
                </div>
              </Card>
            );
          })}
        </div>
      ) : null}
    </div>
  );
}
