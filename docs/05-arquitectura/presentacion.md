---
id: arq-presentacion
titulo: Capa de presentación (Next.js)
estado: borrador
depende_de: [arq-general, pantallas, sistema-de-diseno]
---

# Capa de presentación — `/web`

Next.js (App Router), TypeScript estricto (sin `any`), Tailwind CSS, lucide-react y TanStack Query. Fuentes con `next/font`: Plus Jakarta Sans (títulos) e Inter (interfaz). Guía de uso en `web/README.md`.

## Responsabilidades
- Renderizar la interfaz y gestionar la interacción.
- Consumir la API; nunca la base de datos.
- Mantener estado de UI transitorio (menú lateral, panel de cursos).
- Respetar el [sistema de diseño](../04-interfaz/sistema-de-diseno.md) y los [prototipos](../04-interfaz/prototipos/README.md).

## Organización
- **Rutas:** `src/app`. El grupo `(shell)` aporta sidebar y barra superior.
- **Componentes:** `components/ui` (Button, Pill, Card, ProgressRing, ProgressBar, Dialog), `components/shell` y `components/actividades`.
- **Datos:** `src/lib/api` (acceso y hooks de TanStack Query) y `src/mocks` (datos simulados tipados).
- **Textos:** `src/i18n/es.ts`, único archivo de cadenas de interfaz.

## Reglas
- **PRE-R01** Los componentes solo acceden a datos mediante los hooks de `lib/api`; solo `lib/api` conoce los mocks, y se sustituirá por el cliente generado desde el OpenAPI.
- **PRE-R02** El idioma del curso va **explícito en la URL** (`/[lang]/actividades`, `/[lang]/problema-del-dia`, `/[lang]/ranking`); la API no depende de un estado oculto. Cambiar de curso navega a la misma sección en el otro idioma. Las secciones sin idioma son `/traducir`, `/tienda`, `/perfil` y `/ajustes`.
- **PRE-R03** **XP y créditos son magnitudes distintas**: tienen tipos distintos (`Xp`, `Credits`) y nunca se mezclan en tipos, campos ni interfaz.
- **PRE-R04** Todo botón o acción sin funcionalidad se muestra **desactivado** (`disabled`) con el estilo del sistema de diseño; no se oculta ni queda clicable sin efecto.
- **PRE-R05** Los textos de interfaz están en español y centralizados; sin librería de i18n de momento.
- **PRE-R06** Los componentes que muestran contenido de un idioma deben soportar RTL ([IDI-R04](../01-dominio/idiomas.md)).
- **PRE-R07** Accesibilidad: HTML semántico, `aria-current` en la navegación, `focus-visible`, respeto de `prefers-reduced-motion` y objetivos táctiles de 44 px como mínimo en móvil.
- **PRE-R08** Los datos se precargan en el servidor y se deshidratan hacia el cliente (TanStack Query) para evitar errores de hidratación. `cacheComponents` está desactivado a propósito.
