import { notFound } from "next/navigation";
import type { ReactNode } from "react";
import { LANG_CODES, isLangCode } from "@/lib/api/types";

export function generateStaticParams() {
  return LANG_CODES.map((lang) => ({ lang }));
}

export default async function LangLayout({
  children,
  params,
}: {
  children: ReactNode;
  params: Promise<{ lang: string }>;
}) {
  // Un idioma desconocido en la URL devuelve 404.
  const { lang } = await params;
  if (!isLangCode(lang)) notFound();
  return children;
}
