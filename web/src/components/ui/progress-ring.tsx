import type { ReactNode } from "react";
import { cn } from "@/lib/cn";

type ProgressRingProps = {
  value: number;
  max: number;
  /** Lado en px. El trazo se escala (104px → 9px). */
  size?: number;
  /** Nombre accesible del anillo. */
  label: string;
  /** Contenido centrado (valor y unidad). */
  children?: ReactNode;
  className?: string;
};

export function ProgressRing({
  value,
  max,
  size = 104,
  label,
  children,
  className,
}: ProgressRingProps) {
  const stroke = (9 / 104) * size;
  const radius = size / 2 - stroke / 2 - (size / 104) * 0.5;
  const circumference = 2 * Math.PI * radius;
  const ratio = max > 0 ? Math.min(1, Math.max(0, value / max)) : 0;
  return (
    <div
      role="progressbar"
      aria-label={label}
      aria-valuemin={0}
      aria-valuemax={max}
      aria-valuenow={value}
      className={cn("relative flex-none", className)}
      style={{ width: size, height: size }}
    >
      <svg
        width={size}
        height={size}
        viewBox={`0 0 ${size} ${size}`}
        aria-hidden="true"
        className="-rotate-90"
      >
        <circle
          cx={size / 2}
          cy={size / 2}
          r={radius}
          fill="none"
          stroke="var(--track)"
          strokeWidth={stroke}
        />
        <circle
          cx={size / 2}
          cy={size / 2}
          r={radius}
          fill="none"
          stroke="var(--pink)"
          strokeWidth={stroke}
          strokeLinecap="round"
          strokeDasharray={circumference}
          strokeDashoffset={circumference * (1 - ratio)}
        />
      </svg>
      <div className="absolute inset-0 grid place-items-center text-center">{children}</div>
    </div>
  );
}
