import Link from "next/link";

const LANGUAGES = [
  { code: "EN", name: "Inglés", greeting: "Hello" },
  { code: "FR", name: "Francés", greeting: "Bonjour" },
  { code: "ES", name: "Español", greeting: "Hola" },
  { code: "IT", name: "Italiano", greeting: "Ciao" },
  { code: "JA", name: "Japonés", greeting: "こんにちは" },
  { code: "ZH", name: "Chino", greeting: "你好" },
  { code: "RU", name: "Ruso", greeting: "Привет" },
  { code: "AR", name: "Árabe", greeting: "مرحبا" },
];

export default function HomePage() {
  return (
    <main className="relative min-h-dvh overflow-hidden bg-gradient-to-br from-indigo-50 via-bg to-amber-50/70 text-text">
      <div className="pointer-events-none absolute -top-32 -left-24 h-96 w-96 rounded-full bg-cta/15 blur-3xl" />
      <div className="pointer-events-none absolute right-0 bottom-0 h-[28rem] w-[28rem] rounded-full bg-amber-300/25 blur-3xl" />

      <div className="relative mx-auto flex min-h-dvh max-w-6xl flex-col justify-between px-6 py-10">
        <header className="flex items-center justify-between">
          <div className="inline-flex items-center gap-2.5 rounded-full border border-border/80 bg-surface/85 px-4 py-1.5 shadow-xs backdrop-blur-sm">
            <span className="h-2.5 w-2.5 rounded-full bg-cta" />
            <span className="font-display text-base font-bold tracking-tight">Polyglot Arena</span>
          </div>
          <Link
            href="/acceso"
            className="inline-flex h-11 items-center justify-center rounded-full border border-border bg-surface/90 px-6 text-base font-semibold text-text transition-colors hover:border-cta hover:text-cta"
          >
            Entrar
          </Link>
        </header>

        <section className="grid items-center gap-12 py-12 lg:grid-cols-[1.1fr_0.9fr]">
          <div className="space-y-6">
            <span className="inline-flex items-center gap-2 rounded-full bg-cta/12 px-4 py-1.5 text-sm font-bold tracking-wide text-cta uppercase">
              Hasta 8 idiomas · A1–C2
            </span>

            <h1 className="font-display text-5xl leading-[1.06] font-extrabold tracking-tight text-text sm:text-6xl">
              Aprende hasta{" "}
              <span className="bg-gradient-to-r from-cta via-indigo-600 to-amber-600 bg-clip-text text-transparent">
                8 idiomas
              </span>{" "}
              de forma autónoma
            </h1>

            <p className="max-w-xl text-lg leading-relaxed text-text2 sm:text-xl">
              Únete a Polyglot Arena y disfruta de las ventajas del aprendizaje autónomo.
            </p>

            <div className="flex flex-wrap items-center gap-4 pt-1">
              <Link
                href="/acceso"
                className="inline-flex h-13 items-center justify-center rounded-xl bg-cta px-8 text-base font-semibold text-cta-text shadow-md shadow-cta/20 transition-transform hover:-translate-y-0.5"
              >
                Entrar
              </Link>
              <span className="text-base font-medium text-text2">
                Inicia sesión o crea tu cuenta
              </span>
            </div>

            <div className="flex flex-wrap gap-2.5 pt-3">
              {LANGUAGES.map((item) => (
                <span
                  key={item.code}
                  className="inline-flex items-center gap-2 rounded-full border border-border/80 bg-surface/85 px-3.5 py-1.5 text-sm font-medium text-text shadow-2xs backdrop-blur-xs"
                >
                  <span className="text-xs font-bold text-cta">{item.code}</span>
                  <span>{item.greeting}</span>
                </span>
              ))}
            </div>
          </div>

          <div className="relative">
            <div className="rounded-3xl border border-border/80 bg-surface/90 p-6 shadow-xl shadow-indigo-950/5 backdrop-blur-md sm:p-8">
              <div className="mb-5 flex items-center justify-between border-b border-border pb-4">
                <div>
                  <p className="text-xs font-semibold tracking-wider text-text2 uppercase">
                    Catálogo disponible
                  </p>
                  <p className="font-display text-xl font-bold text-text">
                    Elige tu próximo idioma
                  </p>
                </div>
                <span className="rounded-full bg-cta/12 px-3.5 py-1 text-sm font-semibold text-cta">
                  8 idiomas
                </span>
              </div>

              <div className="grid grid-cols-2 gap-3" dir="auto">
                {LANGUAGES.map((lang) => (
                  <div
                    key={lang.code}
                    className="flex items-center justify-between rounded-2xl border border-border/70 bg-bg/75 px-4 py-3.5 transition-colors hover:border-cta/50"
                  >
                    <div className="min-w-0">
                      <p className="truncate text-base font-semibold text-text">{lang.name}</p>
                      <p className="truncate text-sm text-text2">{lang.greeting}</p>
                    </div>
                    <span className="ml-2 shrink-0 rounded-md bg-surface px-2.5 py-1 text-xs font-semibold text-text2 ring-1 ring-border">
                      {lang.code}
                    </span>
                  </div>
                ))}
              </div>
            </div>
          </div>
        </section>

        <footer className="flex flex-wrap items-center justify-between gap-2 border-t border-border/60 pt-5 text-sm text-text2">
          <span>Polyglot Arena</span>
          <span>Vocabulario, comprensión y práctica guiada</span>
        </footer>
      </div>
    </main>
  );
}