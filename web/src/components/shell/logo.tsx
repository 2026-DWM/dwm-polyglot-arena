import { es } from "@/i18n/es";
import { cn } from "@/lib/cn";

export function Logo({ className }: { className?: string }) {
  return (
    <span className={cn("inline-flex shrink-0 items-center gap-2.5 whitespace-nowrap", className)}>
      <span className="grid size-8 shrink-0 place-items-center rounded-[9px] bg-pink text-on-pastel">
        <svg
          width="18"
          height="18"
          viewBox="0 0 24 24"
          fill="none"
          stroke="currentColor"
          strokeWidth="1.9"
          strokeLinecap="round"
          strokeLinejoin="round"
          aria-hidden="true"
        >
          <circle cx="12" cy="12" r="9" />
          <ellipse cx="12" cy="12" rx="4.2" ry="9" />
          <path d="M3.6 9h16.8" />
          <path d="M3.6 15h16.8" />
        </svg>
      </span>
      <span className="font-display text-lg font-bold tracking-[-0.02em] text-white">
        {es.brand || "Polyglot Arena"}
      </span>
    </span>
  );
}