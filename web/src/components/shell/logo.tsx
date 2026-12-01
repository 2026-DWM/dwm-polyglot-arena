import { es } from "@/i18n/es";
import { cn } from "@/lib/cn";

export function Logo({ className }: { className?: string }) {
  return (
    <span className={cn("inline-flex items-center gap-2.5", className)}>
      <span className="grid size-8 place-items-center rounded-[9px] bg-pink text-on-pastel">
        <svg
          width="18"
          height="18"
          viewBox="0 0 24 24"
          fill="none"
          stroke="currentColor"
          strokeWidth="2"
          strokeLinecap="round"
          aria-hidden="true"
        >
          <path d="M3 14c2.5-6 5.5-6 9 0s6.5 6 9 0" />
        </svg>
      </span>
      <span className="font-display text-xl font-bold tracking-[-0.02em]">{es.brand}</span>
    </span>
  );
}
