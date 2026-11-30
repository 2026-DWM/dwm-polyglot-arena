---
id: cursos-niveles
titulo: Cursos, niveles, rutas y lecciones
estado: borrador
depende_de: [glosario, idiomas]
---

# Cursos, niveles y lecciones

## Jerarquía
```
Idioma ──1:N──► Curso ──1:N──► Nivel (1, 2, 3…) ──1:N──► Lección ──N:M──► Tarjeta
```
Un **curso** es lo que se ofrece en la pantalla principal y lo que el usuario cursa. La **ruta** es el recorrido ordenado (grafo de lecciones) de un curso.

## Reglas
- **CUR-R01** Los niveles se identifican por **número** (`Nivel 1`, `Nivel 2`…), con un nombre descriptivo opcional por curso. Prohibido A1–C2 ([glosario](./glosario.md)).
- **CUR-R02** Un usuario puede estar inscrito en varios cursos a la vez; cada inscripción tiene progreso independiente. Se listan en *Mi perfil → Mis cursos*.
- **CUR-R03** Al inscribirse en un curso se ofrece el **examen inicial** ([examenes](../03-modulos/examenes.md)); su resultado fija el nivel de partida. Es opcional: se puede empezar en el Nivel 1.
- **CUR-R04** Un curso lo publica un Profesor o el Administrador. Solo los cursos *publicados* aparecen en la oferta.
- **CUR-R05** Cada curso pertenece a un único idioma.
- **CUR-R06** Un nivel se supera con su **examen de nivel**; superar el examen desbloquea el nivel siguiente ([gamificacion](../03-modulos/gamificacion.md), reglas de mapa).
- **CUR-R07** Una lección se completa al aprender sus tarjetas y terminar sus actividades.
- **CUR-R08** Un curso se compone de contenido de [repositorio estático](../03-modulos/contenido-y-comunidad.md) y puede enriquecerse con generación automática.

## Estados de la inscripción
`Inscrito` → `En curso` → `Completado` (todos los niveles superados). Se puede `Abandonar` conservando el historial.
