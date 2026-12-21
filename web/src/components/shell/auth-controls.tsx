"use client";

import { useQueryClient } from "@tanstack/react-query";
import { LogIn, LogOut } from "lucide-react";
import Link from "next/link";
import { usePathname, useRouter } from "next/navigation";
import { useEffect, useState } from "react";
import { AUTH_EVENT, authApi, clearAuthToken, getAuthToken } from "@/lib/api/auth";

export type AuthState = "checking" | "authenticated" | "guest";

let validatedToken: string | null = null;
let validationPromise: Promise<boolean> | null = null;

function isPublicPath(pathname: string): boolean {
  return pathname === "/acceso" || pathname === "/traducir";
}

function resetValidation() {
  validatedToken = null;
  validationPromise = null;
}

async function verifyToken(token: string): Promise<boolean> {
  if (validatedToken === token) return true;
  if (!validationPromise) {
    validationPromise = authApi
      .getSession()
      .then((res) => {
        if (res.authenticated && getAuthToken() === token) {
          validatedToken = token;
          return true;
        }
        return false;
      })
      .catch(() => false)
      .finally(() => {
        validationPromise = null;
      });
  }
  return validationPromise;
}

export function useAuthState(): AuthState {
  const [state, setState] = useState<AuthState>("checking");
  const queryClient = useQueryClient();

  useEffect(() => {
    let active = true;

    async function sync() {
      const token = getAuthToken();
      if (!token) {
        resetValidation();
        if (active) setState("guest");
        return;
      }
      if (validatedToken === token) {
        if (active) setState("authenticated");
        return;
      }
      if (active) setState("checking");
      const ok = await verifyToken(token);
      if (!active) return;
      if (ok) {
        setState("authenticated");
      } else {
        resetValidation();
        clearAuthToken();
        queryClient.clear();
        setState("guest");
      }
    }

    void sync();
    window.addEventListener(AUTH_EVENT, sync);
    window.addEventListener("storage", sync);
    return () => {
      active = false;
      window.removeEventListener(AUTH_EVENT, sync);
      window.removeEventListener("storage", sync);
    };
  }, [queryClient]);

  return state;
}

function ConfirmLogoutModal({
  open,
  pending,
  onCancel,
  onConfirm,
}: {
  open: boolean;
  pending: boolean;
  onCancel: () => void;
  onConfirm: () => void;
}) {
  if (!open) return null;

  return (
    <div
      className="fixed inset-0 z-50 flex items-center justify-center bg-black/50 p-4"
      role="dialog"
      aria-modal="true"
      aria-labelledby="logout-modal-title"
    >
      <div className="w-full max-w-sm rounded-2xl border border-border bg-surface p-6 shadow-xl">
        <h2 id="logout-modal-title" className="font-display text-lg font-bold text-text">
          ¿Quieres cerrar sesión?
        </h2>
        <p className="mt-2 text-sm text-text2">
          Tendrás que volver a iniciar sesión para acceder a tus cursos y progreso.
        </p>
        <div className="mt-5 flex justify-end gap-2">
          <button
            type="button"
            disabled={pending}
            onClick={onCancel}
            className="inline-flex h-10 items-center rounded-md border border-border bg-surface px-4 text-sm font-semibold text-text hover:bg-bg"
          >
            Cancelar
          </button>
          <button
            type="button"
            disabled={pending}
            onClick={onConfirm}
            className="inline-flex h-10 items-center rounded-md bg-rose-600 px-4 text-sm font-semibold text-white hover:bg-rose-700 disabled:opacity-60"
          >
            {pending ? "Cerrando..." : "Cerrar sesión"}
          </button>
        </div>
      </div>
    </div>
  );
}

export function AuthControls() {
  const state = useAuthState();
  const queryClient = useQueryClient();
  const router = useRouter();
  const pathname = usePathname();
  const [pending, setPending] = useState(false);
  const [confirmOpen, setConfirmOpen] = useState(false);

  useEffect(() => {
    if (state === "guest" && !isPublicPath(pathname)) {
      router.replace("/acceso");
    }
  }, [state, pathname, router]);

  if (state === "checking") return null;

  async function handleLogout() {
    setPending(true);
    resetValidation();
    await authApi.logout();
    queryClient.clear();
    setPending(false);
    router.replace("/acceso");
  }

  if (state === "authenticated") {
    return (
      <>
        <button
          type="button"
          disabled={pending}
          onClick={() => setConfirmOpen(true)}
          className="inline-flex h-9 items-center gap-1.5 rounded-md border border-border bg-surface px-3 text-[13px] font-semibold text-text transition-colors hover:border-text2 max-[860px]:h-8 max-[860px]:px-2.5"
        >
          <LogOut size={15} strokeWidth={1.7} aria-hidden="true" />
          <span>Salir</span>
        </button>
        <ConfirmLogoutModal
          open={confirmOpen}
          pending={pending}
          onCancel={() => setConfirmOpen(false)}
          onConfirm={async () => {
            setConfirmOpen(false);
            await handleLogout();
          }}
        />
      </>
    );
  }

  if (pathname?.startsWith("/acceso")) return null;

  return (
    <Link
      href="/acceso"
      className="inline-flex h-9 items-center gap-1.5 rounded-md bg-cta px-3.5 text-[13px] font-semibold text-cta-text transition-opacity hover:opacity-95"
    >
      <LogIn size={15} strokeWidth={1.7} aria-hidden="true" />
      <span>Entrar</span>
    </Link>
  );
}

export function ProfileAuthActions() {
  const state = useAuthState();
  const queryClient = useQueryClient();
  const router = useRouter();
  const pathname = usePathname();
  const [pending, setPending] = useState(false);
  const [confirmOpen, setConfirmOpen] = useState(false);

  if (pathname?.startsWith("/acceso")) return null;
  if (state !== "authenticated") return null;

  async function handleLogout() {
    setPending(true);
    resetValidation();
    await authApi.logout();
    queryClient.clear();
    setPending(false);
    router.replace("/acceso");
  }

  return (
    <>
      <div className="flex flex-wrap items-center gap-2">
        <button
          type="button"
          disabled={pending}
          onClick={() => setConfirmOpen(true)}
          className="inline-flex h-10 items-center gap-1.5 rounded-md border border-border bg-surface px-4 text-[14px] font-semibold text-text transition-colors hover:border-rose-500 hover:text-rose-700"
        >
          <LogOut size={16} strokeWidth={1.6} aria-hidden="true" />
          <span>Cerrar sesión</span>
        </button>
      </div>
      <ConfirmLogoutModal
        open={confirmOpen}
        pending={pending}
        onCancel={() => setConfirmOpen(false)}
        onConfirm={async () => {
          setConfirmOpen(false);
          await handleLogout();
        }}
      />
    </>
  );
}