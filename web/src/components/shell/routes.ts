import {
  ChartColumn,
  Languages,
  Lightbulb,
  Route,
  ShoppingBag,
  SlidersHorizontal,
  User,
  type LucideIcon,
} from "lucide-react";
import { isLangCode, type LangCode } from "@/lib/api/types";
import type { es } from "@/i18n/es";

/** Secciones reales (excluye la etiqueta `label` del grupo de navegación). */
export type NavSectionId = Exclude<keyof typeof es.nav, "label">;

type Section = {
  slug: string;
  /** Si la ruta lleva el idioma del curso: /[lang]/<slug>. */
  perLang: boolean;
  icon: LucideIcon;
};

export const sections: Record<NavSectionId, Section> = {
  activities: { slug: "actividades", perLang: true, icon: Route },
  translate: { slug: "traducir", perLang: false, icon: Languages },
  dailyProblem: { slug: "problema-del-dia", perLang: true, icon: Lightbulb },
  ranking: { slug: "ranking", perLang: true, icon: ChartColumn },
  store: { slug: "tienda", perLang: false, icon: ShoppingBag },
  profile: { slug: "perfil", perLang: false, icon: User },
  settings: { slug: "ajustes", perLang: false, icon: SlidersHorizontal },
};

/** Orden del menú; `separator` marca la línea antes de las secciones de cuenta. */
export const navOrder: Array<NavSectionId | "separator"> = [
  "activities",
  "translate",
  "dailyProblem",
  "ranking",
  "store",
  "separator",
  "profile",
  "settings",
];

export function sectionHref(id: NavSectionId, lang: LangCode): string {
  const { slug, perLang } = sections[id];
  return perLang ? `/${lang}/${slug}` : `/${slug}`;
}

export function parsePath(pathname: string): {
  lang: LangCode | null;
  section: NavSectionId | null;
} {
  const [first, second] = pathname.split("/").filter(Boolean);
  const lang = first && isLangCode(first) ? first : null;
  const slug = lang ? second : first;
  const section = (Object.keys(sections) as NavSectionId[]).find(
    (id) => sections[id].slug === slug,
  );
  return { lang, section: section ?? null };
}

/** Misma sección en otro idioma; las secciones sin idioma se quedan como están. */
export function pathForLang(pathname: string, lang: LangCode): string {
  const parsed = parsePath(pathname);
  if (!parsed.section || !sections[parsed.section].perLang) return pathname;
  return sectionHref(parsed.section, lang);
}
