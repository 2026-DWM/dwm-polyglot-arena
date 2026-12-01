# Documentación de Polyglot Arena

Índice maestro. Cada documento es **autocontenido**, corto y enlazado; léelo solo si lo necesitas.

> Versión 0.2 · Proyecto académico — Máster en Ingeniería Informática (DWM)
> Resumen ejecutivo en [`../SPECS.md`](../SPECS.md).

## Cómo usar esta documentación (agentes)

1. Empieza por el [glosario](./01-dominio/glosario.md): fija el vocabulario y los **términos prohibidos**.
2. Localiza el módulo o tema en la tabla de abajo y lee solo ese archivo y sus `depende_de`.
3. Cada archivo lleva *frontmatter* (`id`, `estado`, `depende_de`). Las reglas llevan **ID estable** (p. ej. `FLC-R03`): cítalas por ID en código, tests y commits.
4. **Los prototipos HTML mandan sobre cualquier documento** en lo visual y de interacción ([D-11](./07-decisiones/decisiones.md)). En el resto, manda el de numeración inferior y el [registro de decisiones](./07-decisiones/decisiones.md).
5. Si cambias una decisión, actualiza el documento afectado, el índice y el registro de decisiones.
6. Lo no resuelto vive en [pendientes](./07-decisiones/pendientes.md); no lo inventes, pregunta.

## Árbol

```
docs/
├── README.md                          ← este índice
├── 00-vision/
│   ├── vision.md                      Producto, problema, valor, objetivos
│   └── alcance.md                     Dentro / fuera de alcance
├── 01-dominio/
│   ├── glosario.md                    Vocabulario y términos prohibidos
│   ├── roles-y-permisos.md            Usuario · Profesor · Administrador
│   ├── idiomas.md                     8 idiomas y particularidades
│   ├── cursos-y-niveles.md            Cursos, niveles, rutas, lecciones
│   └── modelo-de-datos.md             Entidades y relaciones conceptuales
├── 02-flujos/
│   └── flujos-de-usuario.md           Recorridos principales (F-01…)
├── 03-modulos/
│   ├── README.md                      Mapa de módulos y eventos
│   ├── flashcards-srs.md              Módulo Flashcards
│   ├── actividades.md                 Módulo Actividades (minijuegos)
│   ├── examenes.md                    Módulo Exámenes (inicial y de nivel)
│   ├── gamificacion.md                XP, rachas, mapa, medallas
│   ├── dashboards.md                  Módulo Dashboards
│   └── contenido-y-comunidad.md       Orígenes de contenido, editor, repositorio
├── 04-interfaz/
│   ├── pantallas.md                   Pantallas y navegación
│   ├── sistema-de-diseno.md           Tokens, componentes, estados, breakpoints
│   ├── ajustes-y-tema.md              Ajustes, tema claro/oscuro
│   └── prototipos/                    FUENTE DE VERDAD de la UI (HTML)
│       ├── README.md                  Índice de prototipos
│       └── *.html                     inicio-{claro,oscuro,mobile-claro,mobile-oscuro}, moodboard-{claro,oscuro}
├── 05-arquitectura/
│   ├── vision-general.md              Tres capas
│   ├── presentacion.md                Next.js + Tailwind (frontend, /web)
│   ├── api.md                         ASP.NET Core
│   ├── datos.md                       EF Core + SQL Server
│   ├── reutilizacion-maui.md          (obsoleto) pautas para MAUI
│   └── solucion.md                    Proyectos de la solución
├── 06-calidad/
│   └── requisitos-no-funcionales.md
└── 07-decisiones/
    ├── decisiones.md                  Registro de decisiones (D-xx)
    ├── pendientes.md                  Preguntas abiertas y riesgos (P-xx)
    ├── aparcado.md                    Funcionalidad aparcada (A-xx)
    └── hoja-de-ruta.md                Iteraciones
```

## Tabla de consulta rápida

| Si necesitas… | Lee |
|---|---|
| Qué es el producto y para quién | [vision](./00-vision/vision.md), [alcance](./00-vision/alcance.md) |
| Qué puede hacer cada rol | [roles-y-permisos](./01-dominio/roles-y-permisos.md) |
| Idiomas, escrituras, voz | [idiomas](./01-dominio/idiomas.md) |
| Cómo se organizan cursos y niveles | [cursos-y-niveles](./01-dominio/cursos-y-niveles.md) |
| Algoritmo de repaso, tarjetas | [flashcards-srs](./03-modulos/flashcards-srs.md) |
| Minijuegos | [actividades](./03-modulos/actividades.md) |
| Examen de unidad | [examenes](./03-modulos/examenes.md) |
| Catálogo de cursos, examen inicial (**aparcado**) | [aparcado](./07-decisiones/aparcado.md) |
| XP, rachas, medallas, mapa | [gamificacion](./03-modulos/gamificacion.md) |
| Analíticas | [dashboards](./03-modulos/dashboards.md) |
| Crear/compartir contenido, generación automática | [contenido-y-comunidad](./03-modulos/contenido-y-comunidad.md) |
| Cómo debe verse la UI (**fuente de verdad**) | [prototipos](./04-interfaz/prototipos/README.md) |
| Pantallas, navegación, perfil | [pantallas](./04-interfaz/pantallas.md) |
| Colores, tipografía, componentes, breakpoints | [sistema-de-diseno](./04-interfaz/sistema-de-diseno.md) |
| Tema claro/oscuro y ajustes | [ajustes-y-tema](./04-interfaz/ajustes-y-tema.md) |
| Entidades de datos | [modelo-de-datos](./01-dominio/modelo-de-datos.md) |
| Capas, proyectos | [05-arquitectura](./05-arquitectura/vision-general.md) |
| Qué se decidió / qué falta | [decisiones](./07-decisiones/decisiones.md), [pendientes](./07-decisiones/pendientes.md) |

## Convenciones de los documentos

- Idioma: español. Nivel: **conceptual** (qué, no cómo se implementa).
- Frontmatter YAML: `id`, `titulo`, `estado` (`borrador` · `acordado`), `depende_de`.
- IDs estables: `<PREFIJO>-R<nn>` reglas, `F-<nn>` flujos, `D-<nn>` decisiones, `P-<nn>` pendientes. Los IDs no se reutilizan.
- Un tema = un archivo. Enlaces relativos. Sin duplicar contenido: se enlaza.
