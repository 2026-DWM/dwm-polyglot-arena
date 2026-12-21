"use client";

import { useQueryClient } from "@tanstack/react-query";
import { api } from "@/lib/api";
import { queryKeys } from "@/lib/api/keys";
import { BookOpen, Compass, LogIn, Sparkles, UserPlus } from "lucide-react";
import Link from "next/link";
import { useRouter } from "next/navigation";
import { useState, type FormEvent } from "react";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { authApi } from "@/lib/api/auth";
import { cn } from "@/lib/cn";

type Mode = "login" | "register";

const inputClass =
  "h-11 w-full rounded-md border border-border bg-surface px-3 text-[15px] text-text focus-visible:border-cta";

export default function AccesoPage() {
  const router = useRouter();
  const queryClient = useQueryClient();

  const [mode, setMode] = useState<Mode>("login");
  const [name, setName] = useState("");
  const [alias, setAlias] = useState("");
  const [age, setAge] = useState("");
  const [identifier, setIdentifier] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [pending, setPending] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [infoMessage, setInfoMessage] = useState<string | null>(null);
  const [showPlacementChoice, setShowPlacementChoice] = useState(false);

  async function handleSubmit(e: FormEvent) {
    e.preventDefault();
    setPending(true);
    setError(null);
    setInfoMessage(null);
    try {
      if (mode === "login") {
        const res = await authApi.login(identifier, password);
        queryClient.clear();
        let targetLang: string | undefined;
        try {
          const profile = await queryClient.fetchQuery({
            queryKey: queryKeys.profile,
            queryFn: api.getProfile,
          });
          const courses = (profile as { myCourses?: Array<{ code: string }> } | undefined)?.myCourses;
          if (Array.isArray(courses) && courses.length > 0) {
            targetLang = courses[0].code;
          }
        } catch {}

        if (targetLang) {
          try {
            window.localStorage.setItem("polyglot_lang", targetLang);
            document.cookie = `polyglot_lang=${targetLang}; path=/; max-age=2592000`;
          } catch {}
          router.replace(`/${targetLang}/actividades`);
        } else if (res.user.needsPlacementChoice) {
          router.replace("/empezar");
        } else {
          router.replace("/perfil");
        }
      } else {
        const parsedAge = Number(age);
        if (!Number.isInteger(parsedAge) || parsedAge < 5 || parsedAge > 120) {
          setError("La edad es obligatoria y debe estar entre 5 y 120 años.");
          return;
        }
        await authApi.register(name, email, password, parsedAge, alias);
        queryClient.clear();
        setMode("login");
        setIdentifier(email);
        setPassword("");
        setInfoMessage("Cuenta creada; por favor, inicie sesión.");
      }
    } catch (err) {
      setError(
        err instanceof Error
          ? err.message
          : "No se pudo conectar con el servidor. Comprueba que la API esté en marcha.",
      );
    } finally {
      setPending(false);
    }
  }

  return (
    <div className={cn("mx-auto px-10 pt-8 pb-16 max-[860px]:px-4 max-[860px]:pt-5", showPlacementChoice ? "max-w-[760px]" : "max-w-[520px]")}>
      <div className="mb-6">
        <h2 className="font-display text-[30px] font-bold text-text max-[860px]:text-[26px]">
          {showPlacementChoice ? "Te damos la bienvenida" : "Acceso a tu cuenta"}
        </h2>
        <p className="mt-1.5 text-[15px] text-text2">
          {showPlacementChoice
            ? "Configura tu punto de partida antes de entrar a las actividades."
            : "Inicia sesión o regístrate para acceder a tu cuenta."}
        </p>
      </div>

      <Card className={cn("flex flex-col gap-6", showPlacementChoice && "p-7 max-[860px]:p-5")}>
        {showPlacementChoice ? (<div className="flex flex-col gap-3 py-4"><p className="text-sm text-text2">Configura tu idioma y punto de partida en <button type="button" onClick={() => router.push("/empezar")} className="font-semibold text-cta underline">Empezar</button>.</p></div>) : (
          <>
            <div role="tablist" className="grid grid-cols-2 gap-2">
              <button
                type="button"
                role="tab"
                aria-selected={mode === "login"}
                onClick={() => { setMode("login"); setError(null); }}
                className={cn(
                  "inline-flex h-11 items-center justify-center gap-2 rounded-md border text-sm font-semibold transition-colors",
                  mode === "login"
                    ? "border-cta bg-cta text-cta-text"
                    : "border-border bg-surface text-text hover:border-text2",
                )}
              >
                <LogIn size={16} aria-hidden="true" />
                Iniciar sesión
              </button>
              <button
                type="button"
                role="tab"
                aria-selected={mode === "register"}
                onClick={() => { setMode("register"); setError(null); setInfoMessage(null); }}
                className={cn(
                  "inline-flex h-11 items-center justify-center gap-2 rounded-md border text-sm font-semibold transition-colors",
                  mode === "register"
                    ? "border-cta bg-cta text-cta-text"
                    : "border-border bg-surface text-text hover:border-text2",
                )}
              >
                <UserPlus size={16} aria-hidden="true" />
                Crear cuenta
              </button>
            </div>

            {infoMessage ? (
              <p className="rounded-md border border-emerald-600 bg-emerald-50 px-3 py-2 text-sm font-semibold text-emerald-950">
                {infoMessage}
              </p>
            ) : null}

            <form onSubmit={handleSubmit} className="flex flex-col gap-4">
              {mode === "login" ? (
                <div>
                  <label htmlFor="auth-id" className="mb-1.5 block text-[13px] font-semibold text-text2">
                    Correo electrónico o alias
                  </label>
                  <input
                    id="auth-id"
                    type="text"
                    required
                    value={identifier}
                    onChange={(e) => setIdentifier(e.target.value)}
                    placeholder="marta@tilde.local o marta_l"
                    className={inputClass}
                  />
                </div>
              ) : (
                <>
                  <div>
                    <label htmlFor="auth-name" className="mb-1.5 block text-[13px] font-semibold text-text2">
                      Nombre
                    </label>
                    <input
                      id="auth-name"
                      type="text"
                      required
                      value={name}
                      onChange={(e) => setName(e.target.value)}
                      placeholder="Tu nombre"
                      className={inputClass}
                    />
                  </div>
                  <div>
                    <label htmlFor="auth-email" className="mb-1.5 block text-[13px] font-semibold text-text2">
                      Correo electrónico
                    </label>
                    <input
                      id="auth-email"
                      type="email"
                      required
                      value={email}
                      onChange={(e) => setEmail(e.target.value)}
                      placeholder="tu@correo.com"
                      className={inputClass}
                    />
                  </div>
                  <div>
                    <label htmlFor="auth-age" className="mb-1.5 block text-[13px] font-semibold text-text2">
                      Edad (obligatoria)
                    </label>
                    <input
                      id="auth-age"
                      type="number"
                      required
                      min={5}
                      max={120}
                      value={age}
                      onChange={(e) => setAge(e.target.value)}
                      placeholder="Ej. 22"
                      className={inputClass}
                    />
                  </div>
                  <div>
                    <label htmlFor="auth-alias" className="mb-1.5 block text-[13px] font-semibold text-text2">
                      Alias (opcional)
                    </label>
                    <input
                      id="auth-alias"
                      type="text"
                      value={alias}
                      onChange={(e) => setAlias(e.target.value)}
                      placeholder="paola_dev"
                      className={inputClass}
                    />
                  </div>
                </>
              )}

              <div>
                <label htmlFor="auth-pass" className="mb-1.5 block text-[13px] font-semibold text-text2">
                  Contraseña
                </label>
                <input
                  id="auth-pass"
                  type="password"
                  required
                  minLength={mode === "register" ? 6 : 1}
                  value={password}
                  onChange={(e) => setPassword(e.target.value)}
                  placeholder={mode === "register" ? "Mínimo 6 caracteres" : "Tu contraseña"}
                  className={inputClass}
                />
              </div>

              {error ? (
                <p className="rounded-md border border-rose-600 bg-rose-50 px-3 py-2 text-sm font-semibold text-rose-950">
                  {error}
                </p>
              ) : null}

              <Button type="submit" disabled={pending}>
                {pending
                  ? "Enviando..."
                  : mode === "login"
                    ? "Entrar"
                    : "Crear cuenta"}
              </Button>
            </form>

            <div className="text-center text-sm">
            </div>
          </>
        )}
      </Card>
    </div>
  );
}