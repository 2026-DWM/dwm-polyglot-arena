import { notFound } from "next/navigation";
import { Suspense, type ReactNode } from "react";
import { LANG_CODES, isLangCode } from "@/lib/api/types";

export function generateStaticParams() {
  return LANG_CODES.map((lang) => ({ lang }));
}

type LangParams = { params: Promise<{ lang: string }> };

/** Valida el idioma de la URL; un código desconocido devuelve 404. */
async function LangGuard({ children, params }: LangParams & { children: ReactNode }) {
  const { lang } = await params;
  if (!isLangCode(lang)) notFound();
  return children;
}

export default function LangLayout({ children, params }: LangParams & { children: ReactNode }) {
  // `params` se lee dentro de Suspense para no bloquear la navegación instantánea.
  return (
    <Suspense fallback={null}>
      <LangGuard params={params}>{children}</LangGuard>
    </Suspense>
  );
}
