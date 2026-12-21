import type { LucideIcon } from "lucide-react";
import { Card } from "@/components/ui/card";
import { cn } from "@/lib/cn";

export type StatChipTone = "pink" | "yellow" | "cta" | "border";

type StatCardProps = {
  icon: LucideIcon;
  tone: StatChipTone;
  value: string;
  label: string;
  className?: string;
};

const chipTones: Record<StatChipTone, string> = {
  pink: "bg-pink text-on-pastel border-transparent",
  yellow: "bg-yellow text-on-pastel border-transparent",
  cta: "bg-cta text-cta-text border-transparent",
  border: "bg-transparent text-text border-border",
};

/**
 * Tarjeta de estadística del moodboard: icono en «chip» de 40 px, valor grande y etiqueta.
 */
export function StatCard({ icon: Icon, tone, value, label, className }: StatCardProps) {
  return (
    <Card className={cn("flex items-center gap-4 p-5 max-[860px]:p-4", className)}>
      <span
        aria-hidden="true"
        className={cn(
          "grid size-10 flex-none place-items-center rounded-md border",
          chipTones[tone],
        )}
      >
        <Icon size={20} strokeWidth={1.6} />
      </span>
      <div className="min-w-0">
        <p className="font-display text-[24px] leading-tight font-bold text-text">{value}</p>
        <p className="text-[13px] font-semibold text-text2">{label}</p>
      </div>
    </Card>
  );
}
