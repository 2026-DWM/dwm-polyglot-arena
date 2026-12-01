import { Card } from "@/components/ui/card";
import { Pill } from "@/components/ui/pill";
import { es } from "@/i18n/es";
import type { Unit } from "@/lib/api/types";

export function UnitCard({ unit }: { unit: Unit }) {
  return (
    <Card
      padded={false}
      className="flex items-center justify-between gap-4 px-[22px] py-[18px] max-[860px]:order-1 max-[860px]:gap-3 max-[860px]:p-4"
    >
      <div>
        <h2 className="text-lg font-bold max-[860px]:text-base">
          {es.home.unitTitle(unit.number, unit.title)}
        </h2>
        <p className="text-sm text-text2 max-[860px]:text-[13px]">{unit.description}</p>
      </div>
      <Pill tone="pink" className="flex-none max-[860px]:h-8">
        {es.home.unitProgress(unit.completed, unit.total)}
      </Pill>
    </Card>
  );
}
