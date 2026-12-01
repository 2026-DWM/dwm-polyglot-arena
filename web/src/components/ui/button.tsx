import type { ComponentProps } from "react";
import { cn } from "@/lib/cn";

/** `inverse`: oscuro sobre una tarjeta pastel (p. ej. la del Problema del día). */
export type ButtonVariant = "primary" | "secondary" | "inverse";

export type ButtonProps = ComponentProps<"button"> & {
  variant?: ButtonVariant;
};

const base =
  "inline-flex h-11 min-w-11 items-center justify-center gap-2 rounded-md border border-transparent px-5 text-[15px] font-semibold transition-colors " +
  "disabled:cursor-not-allowed disabled:border-transparent disabled:bg-disabled-bg disabled:text-disabled-text";

const variants: Record<ButtonVariant, string> = {
  inverse: "bg-on-pastel text-yellow enabled:hover:opacity-90",
  primary: "bg-cta text-cta-text enabled:hover:bg-cta-hover enabled:active:bg-cta-press",
  secondary:
    "border-border bg-transparent text-text enabled:hover:border-text2 enabled:hover:bg-[color-mix(in_srgb,var(--text)_6%,transparent)] " +
    "enabled:active:border-text2 enabled:active:bg-[color-mix(in_srgb,var(--text)_12%,transparent)]",
};

export function Button({ variant = "primary", className, type = "button", ...props }: ButtonProps) {
  return <button type={type} className={cn(base, variants[variant], className)} {...props} />;
}
