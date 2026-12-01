---
id: sistema-de-diseno
titulo: Sistema de diseño
estado: borrador
depende_de: [prototipos]
---

# Sistema de diseño

Fuente: [`moodboard-claro.html`](./prototipos/moodboard-claro.html) y [`moodboard-oscuro.html`](./prototipos/moodboard-oscuro.html) (versión 1.0 del moodboard). Marca mostrada: **Tilde** ([P-11](../07-decisiones/pendientes.md)).

**Principios:** superficies planas y mates, **sin sombras ni relieve**, bordes de 1 px, dos acentos pastel sobre un índigo sereno. El estado se comunica con color y borde. Los pasteles llevan siempre texto oscuro.

## Tokens de color

| Token | Rol | Claro | Oscuro |
|---|---|---|---|
| `--bg` | Fondo principal | `#FFFDFC` | `#16141F` |
| `--surface` | Superficies y tarjetas | `#FFFFFF` | `#221F2E` |
| `--border` | Bordes de 1 px | `#EAE5F0` | `#343045` |
| `--sidebar` | Barra lateral | `#2A1B3D` | `#1D1928` |
| `--sb-text` / `--sb-muted` / `--sb-hover` | Texto, texto atenuado y hover de la barra | `#FFFDFC` / `#BFB3CF` / `#3A2A50` | `#F5F3F7` / `#A8A1B5` / `#262236` |
| `--text` | Texto principal | `#2A1B3D` | `#F5F3F7` |
| `--text2` | Texto secundario | `#6B5E7A` | `#A8A1B5` |
| `--cta` | Acción principal | `#5E60CE` | `#5E60CE` |
| `--cta-text` | Texto sobre CTA | `#FFFFFF` | `#F5F3F7` |
| `--cta-hover` / `--cta-press` | Hover / pulsado | `#4F51B8` / `#4244A0` | `#6E70DA` / `#5254C0` |
| `--pink` | Acento pastel 1 | `#FC9FCC` | `#FC9FCC` |
| `--yellow` | Acento pastel 2 | `#FAFC9F` | `#FAFC9F` |
| `--on-pastel` | Texto sobre pasteles | `#2A1B3D` | `#16141F` |
| `--locked` / `--locked-border` / `--locked-ico` | Nodo bloqueado | `#EDE9F2` / `#DDD6E6` / `#9A8FAA` | `#2A2638` / `#343045` / `#7E7790` |
| `--track` | Fondo de barras y anillos | `#EAE5F0` | `#343045` |
| `--disabled-bg` / `--disabled-text` | Desactivado | `#EFEBF3` / `#9A8FAA` | `#2A2638` / `#7E7790` |
| `--error` | Error | `#B4233C` | `#FF8FA3` |

- **DIS-R01** Los pasteles y el CTA no cambian entre temas; cambian fondos, texto y bordes.
- **DIS-R02** Prohibido usar colores fijos fuera de los tokens ([TEM-R05](./ajustes-y-tema.md)).

## Forma y tipografía
- Radios: `--r-sm` 8 px · `--r-md` 12 px · `--r-lg` 16 px.
- **Plus Jakarta Sans** para títulos (H1 40/48·800, H2 28/34·700, H3 20/26·700); **Inter** para interfaz y texto (cuerpo 15/23·400, etiqueta 13·600).
- Iconos de trazo fino (1,6 px) en un solo color, `currentColor`.

## Componentes
| Componente | Especificación |
|---|---|
| Botón primario / secundario | Alto 44 px, radio 12 px, peso 600. Primario: relleno CTA. Secundario: transparente con borde. |
| Botón desactivado | Fondo y texto de `--disabled-*`, sin borde, cursor `not-allowed`. |
| Input | Alto 44 px, borde 1 px; estados reposo, hover, foco (borde CTA), error (`--error` + mensaje), desactivado. |
| Interruptor | 44×26 px; encendido en CTA. |
| Píldora (`pill`) | Alto 30 px, radio completo; rosa o amarilla; texto oscuro. |
| Tarjeta | Fondo `--surface`, borde 1 px, radio 16 px, relleno 24 px (16 px en móvil). |
| Barra de progreso | Alto 8 px, plana; relleno rosa (meta), amarillo (unidad) o CTA (nivel). |
| Anillo de progreso | Trazo rosa sobre `--track`; valor y unidad en el centro. |
| Tarjeta de estadística | Icono en «chip» de 40 px (rosa, amarillo, CTA o con borde), valor grande y etiqueta. |
| Elemento de barra lateral | Alto 44 px; estados reposo, hover, foco y activo (rosa). |
| Nodo de ruta | 68 px (hito 76 px): `completado` rosa, `activo` CTA con anillo, `bloqueado` gris, `hito` amarillo. |

## Estados
Cada componente interactivo define reposo, hover, pulsado, foco y desactivado.
- **DIS-R03** Foco visible siempre: contorno de 2 px en CTA con desplazamiento de 3 px (en barra lateral, contorno claro).
- **DIS-R04** Objetivos táctiles ≥ 44 px.
- **DIS-R05** Con `prefers-reduced-motion` se desactivan las transiciones.

## Puntos de ruptura
| Rango | Comportamiento |
|---|---|
| 0–520 px | Móvil: hamburguesa + panel lateral; barra «Continuar» fija. |
| 521–860 px | Tablet: mismo menú hamburguesa, contenido centrado. |
| 861–1100 px | Laptop: barra lateral fija; columna derecha apilada arriba. |
| 1101 px + | Escritorio: barra lateral + columna derecha de 320 px. |

## Componentes de muestra (copy del moodboard)
Etiquetas: «Racha de 12 días», «Nivel intermedio», «Nuevo», «Repaso». Interruptores: «Recordatorio diario», «Efectos de sonido», «Modo concentración». Estadísticas: racha (días), créditos acumulados, lecciones completadas, precisión media.
