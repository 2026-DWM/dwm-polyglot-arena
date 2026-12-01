"use client";

import { useEffect, useRef, type ReactNode, type RefObject } from "react";
import { cn } from "@/lib/cn";

type DialogProps = {
  open: boolean;
  /** Se llama al cerrarse por Esc o por clic en el fondo. */
  onClose: () => void;
  /** Elemento que recibe el foco al abrir; por defecto, el primer elemento enfocable. */
  initialFocus?: RefObject<HTMLElement | null>;
  role?: "dialog" | "alertdialog";
  labelledBy: string;
  describedBy?: string;
  className?: string;
  children: ReactNode;
};

/**
 * Diálogo modal sobre `<dialog>` nativo: el navegador aporta la trampa de foco, el fondo inerte,
 * Esc para cerrar y la devolución del foco a quien lo abrió.
 */
export function Dialog({
  open,
  onClose,
  initialFocus,
  role = "dialog",
  labelledBy,
  describedBy,
  className,
  children,
}: DialogProps) {
  const ref = useRef<HTMLDialogElement>(null);

  useEffect(() => {
    const dialog = ref.current;
    if (!dialog) return;
    if (open && !dialog.open) {
      dialog.showModal();
      initialFocus?.current?.focus();
    } else if (!open && dialog.open) {
      dialog.close();
    }
  }, [open, initialFocus]);

  return (
    <dialog
      ref={ref}
      role={role}
      aria-labelledby={labelledBy}
      aria-describedby={describedBy}
      onClose={onClose}
      // El clic sobre el propio <dialog> (fuera de su contenido) es un clic en el fondo.
      onClick={(event) => {
        if (event.target === event.currentTarget) onClose();
      }}
      className={cn("m-0 border border-border bg-surface p-0 text-text", className)}
    >
      {children}
    </dialog>
  );
}
