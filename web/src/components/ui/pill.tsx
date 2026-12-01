import type { LucideIcon } from "lucide-react";
import type { ReactNode } from "react";
import { cn } from "@/lib/cn";

export type PillTone = "pink" | "yellow";

type PillProps = {
  tone: PillTone;
  icon?: LucideIcon;
  children: ReactNode;
  className?: string;
};

const tones: Record<PillTone, string> = {
  pink: "bg-pink",
  yellow: "bg-yellow",
};

/** Píldora sólida con texto oscuro de alto contraste. El icono es decorativo (20px). */
export function Pill({ tone, icon: Icon, children, className }: PillProps) {
  return (
    <span
      className={cn(
        "inline-flex h-[30px] items-center gap-[7px] rounded-full pr-3.5 pl-3 text-[15px] font-semibold text-on-pastel",
        tones[tone],
        className,
      )}
    >
      {Icon ? <Icon size={20} strokeWidth={1.6} aria-hidden="true" className="flex-none" /> : null}
      {children}
    </span>
  );
}
