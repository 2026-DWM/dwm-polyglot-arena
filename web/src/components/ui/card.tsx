import type { HTMLAttributes } from "react";
import { cn } from "@/lib/cn";

export type CardTone = "surface" | "yellow";

type CardProps = HTMLAttributes<HTMLDivElement> & { tone?: CardTone };

const tones: Record<CardTone, string> = {
  surface: "border-border bg-surface",
  yellow: "border-yellow bg-yellow text-on-pastel",
};

export function Card({ tone = "surface", className, ...props }: CardProps) {
  return (
    <div className={cn("rounded-lg border p-6 max-sm:p-4", tones[tone], className)} {...props} />
  );
}
