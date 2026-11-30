---
id: pantallas
titulo: Pantallas y navegación
estado: borrador
depende_de: [roles, cursos-niveles, sistema-de-diseno, prototipos]
---

# Pantallas y navegación

> **Fuente de verdad: los [prototipos HTML](./prototipos/README.md)** ([D-11](../07-decisiones/decisiones.md)). Lo que no tiene prototipo se marca *(sin prototipo)* y es una propuesta previa.

## Navegación principal (barra lateral)
Orden exacto en los prototipos, con un separador antes de las dos últimas entradas:

| # | Entrada | Estado en prototipos |
|---|---|---|
| 1 | **Actividades** | Prototipada: es la pantalla de **Inicio** (ruta de aprendizaje). |
| 2 | **Traducir** | Solo en el menú ([P-15](../07-decisiones/pendientes.md)). |
| 3 | **Problema del día** | En el menú y como tarjeta en Inicio. |
| 4 | **Ranking** | Solo en el menú. |
| 5 | **Logros** | Solo en el menú. |
| 6 | **Tienda** | Solo en el menú. |
| — | *separador* | |
| 7 | **Mi perfil** | Solo en el menú. |
| 8 | **Ajustes** | Solo en el menú. |

- **UI-R01** La entrada activa se marca con fondo rosa pastel (`aria-current="page"`).
- **UI-R02** Escritorio (≥ 861 px): barra lateral fija de 252 px. Por debajo: menú hamburguesa con panel lateral y fondo oscurecido; se cierra con ✕, con clic fuera o con Esc.
- **UI-R03** No aparecen en el menú: repaso de flashcards, Exámenes, Dashboards, Editor, Repositorio ni Administración ([P-16](../07-decisiones/pendientes.md)).

## Pantalla: Inicio (ruta de aprendizaje) — prototipada
Prototipos: [claro](./prototipos/inicio-claro.html) · [oscuro](./prototipos/inicio-oscuro.html) · [móvil claro](./prototipos/inicio-mobile-claro.html) · [móvil oscuro](./prototipos/inicio-mobile-oscuro.html).

**Cabecera:** saludo «Hola, {nombre}» y subtítulo con la siguiente lección y su duración («Hoy toca negociar plazos. Son unos 8 minutos.»); a la derecha, píldora amarilla de **racha** («12 días») y píldora rosa de **gemas** («1.240»).

**Columna principal:** tarjeta de **unidad** («Unidad 3: En la oficina», descripción, píldora «4 de 7») y debajo la **ruta** en zigzag de nodos: `completado` (rosa, ✓), `activo` (índigo, ▶, con anillo), `bloqueado` (gris, candado) e `hito` (amarillo, estrella, algo mayor: «Hito: examen de unidad»).

**Columna derecha** (por debajo de 1100 px pasa arriba, apilada):
1. **Meta diaria:** anillo de progreso en XP («30 de 50 XP») y «Te faltan 20 XP».
2. **Problema del día:** tarjeta amarilla con título («Ordena la frase correcta»), descripción («3 minutos, +15 XP») y botón.
3. Botón primario **Continuar**.

**Móvil** (máx. 430 px): barra superior con hamburguesa, logo y píldoras; saludo; tarjetas de unidad, meta y problema del día apiladas y compactas; ruta; y barra **«Continuar» fija** abajo, respetando la zona segura del dispositivo.

- **UI-R04** «Continuar» lleva a la lección `activa`.
- **UI-R05** Los nodos `bloqueados` están desactivados y no son pulsables.
- **UI-R06** Los nodos tienen nombre accesible (`aria-label`); los iconos son decorativos.
- **UI-R07** Incoherencias entre variantes del prototipo: [P-17](../07-decisiones/pendientes.md).

## Pantalla: Moodboard — prototipada
Prototipos: [claro](./prototipos/moodboard-claro.html) · [oscuro](./prototipos/moodboard-oscuro.html). No es una pantalla del producto: documenta colores, tipografía, componentes y estados. Ver [sistema-de-diseno](./sistema-de-diseno.md).

## Pantallas sin prototipo (propuesta previa)
| Pantalla | Acceso | Contenido |
|---|---|---|
| **Mi perfil** | Usuario+ | Datos de cuenta, estadísticas, medallas y **Mis cursos**. |
| **Sesión de estudio / repaso** | Usuario+ | Tarjetas y SRS. |
| **Minijuegos** | Usuario+ | Trazos, emparejamiento, construcción de frases ([actividades](../03-modulos/actividades.md)). |
| **Examen de unidad** | Usuario+ | Prueba cronometrada del hito. |
| **Dashboards** | Usuario+ | [dashboards](../03-modulos/dashboards.md). |
| **Editor** | Profesor, Administrador | Cursos, unidades, lecciones, mazos, tarjetas. |
| **Repositorio comunitario** | Todos (clonar: Usuario+) | Búsqueda y fichas de mazos. |
| **Ranking, Logros, Tienda, Traducir** | Usuario+ | Definidas solo como entrada de menú ([gamificacion](../03-modulos/gamificacion.md)). |
| **Ajustes** | Usuario+ | [ajustes-y-tema](./ajustes-y-tema.md). |
| **Administración** | Administrador | Moderación, catálogo oficial, idiomas, medallas, cuentas. |

## Aparcado
Catálogo de cursos (pública) y examen inicial: ver [aparcado](../07-decisiones/aparcado.md).

## Reglas generales
- **UI-R08** Las opciones no permitidas por rol se ocultan, pero la autorización real está en la API ([ROL-R01](../01-dominio/roles-y-permisos.md)).
- **UI-R09** Todas las pantallas funcionan en tema claro y oscuro y en pantallas pequeñas y táctiles.
