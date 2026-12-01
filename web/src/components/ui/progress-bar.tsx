import { cn } from "@/lib/cn";

export type ProgressTone = "pink" | "yellow" | "cta";

type ProgressBarProps = {
  value: number;
  max: number;
  tone?: ProgressTone;
  /** Nombre accesible de la barra. */
  label: string;
  /** `sm` (6px) para barras dentro de tarjetas compactas. */
  size?: "md" | "sm";
  className?: string;
};

const fills: Record<ProgressTone, string> = {
  pink: "bg-pink",
  yellow: "bg-yellow",
  cta: "bg-cta",
};

export function ProgressBar({
  value,
  max,
  tone = "pink",
  label,
  size = "md",
  className,
}: ProgressBarProps) {
  const percent = max > 0 ? Math.min(100, Math.max(0, (value / max) * 100)) : 0;
  return (
    <div
      role="progressbar"
      aria-label={label}
      aria-valuemin={0}
      aria-valuemax={max}
      aria-valuenow={value}
      className={cn(
        "overflow-hidden rounded-full bg-track",
        size === "sm" ? "h-1.5" : "h-2",
        className,
      )}
    >
      <span
        className={cn("block h-full rounded-full", fills[tone])}
        style={{ width: `${percent}%` }}
      />
    </div>
  );
}
