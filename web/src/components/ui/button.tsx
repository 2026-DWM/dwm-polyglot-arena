import type { ButtonHTMLAttributes } from "react";
import { cn } from "@/lib/cn";

export type ButtonVariant = "primary" | "secondary";

export type ButtonProps = ButtonHTMLAttributes<HTMLButtonElement> & {
  variant?: ButtonVariant;
};

const base =
  "inline-flex h-11 min-w-11 items-center justify-center gap-2 rounded-md border border-transparent px-5 text-[15px] font-semibold transition-colors " +
  "disabled:cursor-not-allowed disabled:border-transparent disabled:bg-disabled-bg disabled:text-disabled-text";

const variants: Record<ButtonVariant, string> = {
  primary: "bg-cta text-cta-text enabled:hover:bg-cta-hover enabled:active:bg-cta-press",
  secondary:
    "border-border bg-transparent text-text enabled:hover:border-text2 enabled:hover:bg-[color-mix(in_srgb,var(--text)_6%,transparent)] " +
    "enabled:active:border-text2 enabled:active:bg-[color-mix(in_srgb,var(--text)_12%,transparent)]",
};

export function Button({ variant = "primary", className, type = "button", ...props }: ButtonProps) {
  return <button type={type} className={cn(base, variants[variant], className)} {...props} />;
}
