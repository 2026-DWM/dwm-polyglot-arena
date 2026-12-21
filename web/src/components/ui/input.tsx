import type { ComponentProps } from "react";
import { cn } from "@/lib/cn";

type InputProps = ComponentProps<"input"> & {
  error?: string;
};

/**
 * Campo de texto del sistema de diseño: alto 44 px, radio 12 px, borde 1 px, foco en CTA.
 */
export function Input({ error, className, ...props }: InputProps) {
  return (
    <div className="w-full">
      <input
        className={cn(
          "h-11 w-full rounded-md border border-border bg-surface px-3.5 text-[15px] text-text placeholder:text-text2",
          "transition-colors hover:border-text2 focus-visible:border-cta focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-cta",
          "disabled:cursor-not-allowed disabled:border-transparent disabled:bg-disabled-bg disabled:text-disabled-text",
          error && "border-error focus-visible:border-error focus-visible:outline-error",
          className,
        )}
        aria-invalid={error ? true : undefined}
        {...props}
      />
      {error ? <p className="mt-1.5 text-[13px] font-medium text-error">{error}</p> : null}
    </div>
  );
}
