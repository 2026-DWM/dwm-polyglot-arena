---
id: aparcado
titulo: Funcionalidad aparcada
estado: borrador
depende_de: [decisiones, prototipos]
---

# Funcionalidad aparcada

Ideas **fuera del alcance vigente** por decisión del autor ([D-15](./decisiones.md)). No tienen prototipo y **no deben implementarse ni darse por existentes** hasta que se retomen. El contenido se conserva aquí como punto de partida.

## A-01 — Catálogo de cursos e inscripción
Pantalla pública con los **cursos ofertados**, filtrable por idioma, con detalle de curso y botón de inscripción; la veía también el visitante.

Propuesta previa:
- **CAT-R01** Solo los cursos *publicados* por un Profesor o Administrador se ofertan; un curso en *borrador* no aparece.
- **CAT-R02** El usuario elige un curso del catálogo y se inscribe; puede estar inscrito en varios.
- **CAT-R03** El visitante puede ver el catálogo sin sesión.

Hasta que se retome, la forma en que un usuario obtiene su curso **no está definida**; los prototipos muestran un único curso en curso («Inglés profesional»).

## A-02 — Examen inicial (colocación)
Prueba breve al empezar un curso que fija la unidad de partida.

**Decisión del autor (aparcada con el resto):** **cada idioma ofrece su propio examen inicial** (uno por idioma, no uno global). Cuando se retome, el examen inicial pertenece al Idioma y se elige al empezar un curso de ese idioma.

Propuesta previa:
- **EXI-R01** Opcional: no bloquea ni penaliza; se puede empezar en la Unidad 1.
- **EXI-R02** Asigna la unidad de partida más avanzada cuyo umbral se alcanza; las anteriores quedan completadas o saltadas.
- **EXI-R03** Cronometrado, corregido en el servidor, preguntas generadas desde las tarjetas del curso.
- **EXI-R04** Se guarda su resultado en la inscripción.
- **EXI-R05** Cada **idioma** ofrece un examen inicial propio; sus preguntas salen del contenido de ese idioma.

Hasta que se retome, **todo curso empieza en la Unidad 1**.

## Qué cambiaría al retomarlos
Pantallas (`pantallas.md`), flujos (nuevo F-01/F-02), `examenes.md`, `cursos-y-niveles.md`, `roles-y-permisos.md` (el visitante vería el catálogo), `modelo-de-datos.md` (resultado de examen inicial en Inscripción) y la hoja de ruta.
