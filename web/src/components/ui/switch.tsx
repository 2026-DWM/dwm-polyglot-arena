"use client";

import { cn } from "@/lib/cn";

type SwitchProps = {
  checked: boolean;
  onChange: (checked: boolean) => void;
  label: string;
  description?: string;
  disabled?: boolean;
  id?: string;
};

/**
 * Interruptor del sistema de diseño: 44×26 px, encendido en CTA, superficie plana.
 * El área pulsable alcanza 44 px de alto (DIS-R04).
 */
export function Switch({ checked, onChange, label, description, disabled, id }: SwitchProps) {
  return (
    <div className="flex min-h-11 items-center justify-between gap-4">
      <div className="min-w-0">
        <label
          htmlFor={id}
          className={cn(
            "block text-[15px] font-medium text-text",
            disabled && "text-disabled-text",
          )}
        >
          {label}
        </label>
        {description ? <p className="text-[13px] text-text2">{description}</p> : null}
      </div>
      <button
        id={id}
        type="button"
        role="switch"
        aria-checked={checked}
        aria-label={label}
        disabled={disabled}
        onClick={() => onChange(!checked)}
        className={cn(
          "relative inline-flex h-[26px] w-11 flex-none cursor-pointer items-center rounded-full border border-border transition-colors",
          checked ? "border-cta bg-cta" : "bg-track",
          disabled && "cursor-not-allowed bg-disabled-bg",
        )}
      >
        <span
          aria-hidden="true"
          className={cn(
            "inline-block size-5 rounded-full bg-surface transition-transform",
            checked ? "translate-x-[20px]" : "translate-x-[2px]",
          )}
        />
      </button>
    </div>
  );
}
