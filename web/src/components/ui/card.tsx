import type { HTMLAttributes } from "react";
import { cn } from "@/lib/cn";

export type CardTone = "surface" | "yellow";

type CardProps = HTMLAttributes<HTMLDivElement> & {
  tone?: CardTone;
  /** `false` para que el llamador defina su propio relleno. */
  padded?: boolean;
};

const tones: Record<CardTone, string> = {
  surface: "border-border bg-surface",
  yellow: "border-yellow bg-yellow text-on-pastel",
};

export function Card({ tone = "surface", padded = true, className, ...props }: CardProps) {
  return (
    <div
      className={cn(
        "rounded-lg border max-[860px]:rounded-[14px]",
        padded && "p-6 max-[860px]:p-4",
        tones[tone],
        className,
      )}
      {...props}
    />
  );
}
