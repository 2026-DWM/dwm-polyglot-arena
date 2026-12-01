"use client";

import type { ReactNode } from "react";
import { Sidebar } from "./sidebar";
import { Topbar } from "./topbar";

/**
 * Estructura común: sidebar, barra superior y contenido.
 * ≥861px el sidebar es fijo; por debajo la columna se centra (430px, 560px desde 521px)
 * y el sidebar pasa a ser un panel lateral.
 */
export function AppShell({ children }: { children: ReactNode }) {
  return (
    <div className="min-h-screen">
      <Sidebar />
      <div className="min-h-screen min-[861px]:ml-[252px] max-[860px]:mx-auto max-[860px]:max-w-(--maxw) min-[431px]:max-[860px]:border-x min-[431px]:max-[860px]:border-border">
        <Topbar />
        <main>{children}</main>
      </div>
    </div>
  );
}
