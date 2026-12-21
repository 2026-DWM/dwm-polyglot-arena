import { HydrationBoundary } from "@tanstack/react-query";
import type { ReactNode } from "react";
import { AppShell } from "@/components/shell/app-shell";
import { ShellProvider } from "@/components/shell/shell-context";
import { ThemeSync } from "@/components/shell/theme-sync";
import { getDehydratedState } from "@/lib/api/prefetch";

/**
 * Los datos se precargan en el servidor y se deshidratan hacia el cliente: así el HTML del
 * servidor y la primera pasada del cliente parten de los mismos datos (sin errores de hidratación).
 */
export default async function ShellLayout({ children }: { children: ReactNode }) {
  const state = await getDehydratedState();
  return (
    <HydrationBoundary state={state}>
      <ShellProvider>
        <ThemeSync />
        <AppShell>{children}</AppShell>
      </ShellProvider>
    </HydrationBoundary>
  );
}
