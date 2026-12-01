import { cn } from "@/lib/cn";

export type ProgressTone = "pink" | "yellow" | "cta";

type ProgressBarProps = {
  value: number;
  max: number;
  tone?: ProgressTone;
  /** Nombre accesible de la barra. */
  label: string;
  className?: string;
};

const fills: Record<ProgressTone, string> = {
  pink: "bg-pink",
  yellow: "bg-yellow",
  cta: "bg-cta",
};

export function ProgressBar({ value, max, tone = "pink", label, className }: ProgressBarProps) {
  const percent = max > 0 ? Math.min(100, Math.max(0, (value / max) * 100)) : 0;
  return (
    <div
      role="progressbar"
      aria-label={label}
      aria-valuemin={0}
      aria-valuemax={max}
      aria-valuenow={value}
      className={cn("h-2 overflow-hidden rounded-full bg-track", className)}
    >
      <span
        className={cn("block h-full rounded-full", fills[tone])}
        style={{ width: `${percent}%` }}
      />
    </div>
  );
}
