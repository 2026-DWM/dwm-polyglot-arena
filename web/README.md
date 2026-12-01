# Tilde · web

Frontend de Tilde (v0, esqueleto de interfaz): Next.js (App Router), TypeScript estricto, Tailwind CSS, lucide-react y TanStack Query. Los datos son simulados (`src/mocks`) y se acceden solo a través de `src/lib/api`.

## Requisitos

Node.js 22 o superior y npm.

## Scripts

| Comando                           | Qué hace                                        |
| --------------------------------- | ----------------------------------------------- |
| `npm run dev`                     | Servidor de desarrollo en http://localhost:3000 |
| `npm run build`                   | Compilación de producción                       |
| `npm run lint`                    | ESLint                                          |
| `npm run typecheck`               | Comprobación de tipos                           |
| `npm run format` / `format:check` | Prettier                                        |

## Estructura

```
src/
├── app/
│   ├── (shell)/                 Rutas con sidebar y barra superior
│   │   ├── [lang]/              actividades · problema-del-dia · ranking
│   │   └── traducir · tienda · perfil · ajustes
│   ├── layout.tsx · providers.tsx · globals.css   Fuentes, TanStack Query y tokens de diseño
├── components/
│   ├── ui/                      Button, Pill, Card, ProgressRing, ProgressBar, Dialog
│   ├── shell/                   Sidebar, barra superior, selector de idioma
│   └── actividades/             Pantalla de Actividades
├── i18n/es.ts                   Todos los textos de interfaz
├── lib/api/                     Acceso a datos (hoy mocks) y hooks de TanStack Query
└── mocks/                       Datos simulados tipados
```

## Convenciones

- El idioma va explícito en la URL: `/[lang]/actividades`. Cambiar de curso navega a la misma sección en otro idioma.
- **XP y créditos son magnitudes distintas**: tienen tipos distintos (`Xp`, `Credits`) y no se mezclan.
- Los botones sin funcionalidad aún están **desactivados** (`disabled`), no ocultos.
- Los tokens de diseño viven en `src/app/globals.css` (claro y oscuro según `prefers-color-scheme`). La referencia visual está en `/design`.
- `cacheComponents` está desactivado a propósito: choca con TanStack Query, que lee el reloj al renderizar.
