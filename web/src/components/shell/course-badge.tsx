import { cn } from "@/lib/cn";

/** Código del idioma («EN») en un recuadro; `line` es la variante de cursos sin empezar. */
export function CourseBadge({
  code,
  line = false,
  className,
}: {
  code: string;
  line?: boolean;
  className?: string;
}) {
  return (
    <span
      className={cn(
        "grid size-9 flex-none place-items-center rounded-[10px] font-display text-[13px] font-bold tracking-[0.02em]",
        line ? "border border-border bg-transparent text-text" : "bg-yellow text-on-pastel",
        className,
      )}
    >
      {code}
    </span>
  );
}
