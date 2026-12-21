import { Check, Lock, Play, Star, type LucideIcon } from "lucide-react";
import Link from "next/link";
import { es } from "@/i18n/es";
import type { LangCode, LessonNode, NodeState } from "@/lib/api/types";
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

function Node({
  node,
  lang,
  unitNumber,
  milestoneUnlocked,
}: {
  node: LessonNode;
  lang: LangCode;
  unitNumber: number;
  milestoneUnlocked: boolean;
}) {
  const Icon = icons[node.state];
  const size = node.state === "milestone" ? 30 : 26;
  const baseClass = cn(
    "grid size-[68px] place-items-center rounded-full border border-transparent transition-opacity max-[860px]:size-16",
    nodeStyles[node.state],
  );

  // CUR-R07 / UI-R05: solo los nodos completados, activo o hito desbloqueado son navegables.
  if (node.state === "done" || node.state === "active") {
      const statusBadge = (state: string) => {
    if (state === "done" || state === "completed") return "Completada";
    if (state === "locked") return "Bloqueada";
    return null;
  };
  return (
      <Link
        href={node.state === "done" ? "#" : `/${lang}/estudiar/${node.id}`}
        aria-label={node.title}
        className={cn(baseClass, "hover:opacity-90")}
      >
        <Icon size={size} strokeWidth={1.6} aria-hidden="true" />
      </Link>
    );
  }

  if (node.state === "milestone" && milestoneUnlocked) {
      const statusBadge = (state: string) => {
    if (state === "done" || state === "completed") return "Completada";
    if (state === "locked") return "Bloqueada";
    return null;
  };
  return (
      <Link
        href={`/${lang}/examen/${unitNumber}`}
        aria-label={node.title}
        className={cn(baseClass, "hover:opacity-90")}
      >
        <Icon size={size} strokeWidth={1.6} aria-hidden="true" />
      </Link>
    );
  }

    const statusBadge = (state: string) => {
    if (state === "done" || state === "completed") return "Completada";
    if (state === "locked") return "Bloqueada";
    return null;
  };
  return (
    <button
      type="button"
      disabled
      aria-label={node.title}
      className={cn(baseClass, "cursor-not-allowed")}
    >
      <Icon size={size} strokeWidth={1.6} aria-hidden="true" />
    </button>
  );
}

export function RoutePath({
  nodes,
  lang,
  unitNumber,
}: {
  nodes: LessonNode[];
  lang: LangCode;
  unitNumber: number;
}) {
  const milestoneUnlocked = nodes
    .filter((n) => n.state !== "milestone" && !n.isMilestone)
    .every((n) => n.state === "done");

    const statusBadge = (state: string) => {
    if (state === "done" || state === "completed") return "Completada";
    if (state === "locked") return "Bloqueada";
    return null;
  };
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
          <Node
            node={node}
            lang={lang}
            unitNumber={unitNumber}
            milestoneUnlocked={milestoneUnlocked}
          />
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
