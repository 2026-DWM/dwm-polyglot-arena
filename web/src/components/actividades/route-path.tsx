import { Check, Lock, Play, Star, type LucideIcon } from "lucide-react";
import { es } from "@/i18n/es";
import type { LessonNode, NodeState } from "@/lib/api/types";
import { cn } from "@/lib/cn";

const icons: Record<NodeState, LucideIcon> = {
  done: Check,
  active: Play,
  locked: Lock,
  milestone: Star,
};

const nodeStyles: Record<NodeState, string> = {
  done: "bg-pink text-on-pastel",
  active: "bg-cta text-cta-text shadow-[0_0_0_4px_var(--bg),0_0_0_5px_var(--cta)]",
  milestone: "size-[76px] bg-yellow text-on-pastel max-[860px]:size-[72px]",
  locked: "border-locked-border bg-locked text-locked-ico",
};

/** Desplazamiento en zigzag según la posición (4n+1, 4n+2, 4n+3, 4n+4). */
const zigzag = [
  "",
  "-translate-x-[44px] max-[860px]:-translate-x-[30px]",
  "-translate-x-[72px] max-[860px]:-translate-x-[52px]",
  "-translate-x-[44px] max-[860px]:-translate-x-[30px]",
];

/**
 * Los nodos aún no abren lecciones, así que están desactivados (`disabled`). Conservan el color de
 * su estado —completado, activo, hito o bloqueado— porque es lo que comunica el progreso.
 */
function Node({ node }: { node: LessonNode }) {
  const Icon = icons[node.state];
  const size = node.state === "milestone" ? 30 : 26;
  return (
    <button
      type="button"
      disabled
      aria-label={node.title}
      className={cn(
        "grid size-[68px] cursor-not-allowed place-items-center rounded-full border border-transparent max-[860px]:size-16",
        nodeStyles[node.state],
      )}
    >
      <Icon size={size} strokeWidth={1.6} aria-hidden="true" />
    </button>
  );
}

export function RoutePath({ nodes }: { nodes: LessonNode[] }) {
  return (
    <ol
      aria-label={es.home.route}
      className="flex list-none flex-col items-center gap-7 pt-10 pb-2 max-[860px]:order-4 max-[860px]:gap-6 max-[860px]:pt-7"
    >
      {nodes.map((node, index) => (
        <li
          key={node.id}
          className={cn(
            "flex w-[140px] flex-col items-center gap-2 max-[860px]:w-[150px] max-[860px]:gap-1.5",
            zigzag[index % 4],
          )}
        >
          <Node node={node} />
          <span
            className={cn(
              "text-center text-[13px] leading-[1.3] font-medium text-text2",
              node.state === "active" && "font-semibold text-text",
            )}
          >
            {node.title}
          </span>
        </li>
      ))}
    </ol>
  );
}
