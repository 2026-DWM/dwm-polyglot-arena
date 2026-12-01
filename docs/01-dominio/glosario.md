---
id: glosario
titulo: Glosario y términos prohibidos
estado: borrador
depende_de: []
---

# Glosario

## Términos prohibidos (no usar en UI, código, datos ni documentación)

| No usar | Usar en su lugar | Motivo |
|---|---|---|
| Niveles MCER: **A1, A2, B1, B2, C1, C2** | Unidades numeradas con título (`Unidad 3: En la oficina`) y niveles descriptivos del curso («Intermedio») | Decisión [D-02](../07-decisiones/decisiones.md): no se usa la escala MCER. |
| Rangos metálicos: **bronce, plata, oro, cobre**… | Medallas sin jerarquía de metal (nombre + icono propio) | Decisión [D-02](../07-decisiones/decisiones.md). |
| Rol «Estudiante», «Creador», «Moderador» como roles | `Usuario`, `Profesor`, `Administrador` | Decisión [D-01](../07-decisiones/decisiones.md). |

## Términos

| Término | Definición |
|---|---|
| **Visitante** | Persona sin sesión. No es un rol: es la ausencia de uno. Solo ve páginas públicas. |
| **Usuario** | Rol base. Persona registrada que aprende. |
| **Profesor** | Rol que crea y publica cursos, mazos y lecciones. |
| **Administrador** | Rol que gestiona catálogo oficial, idiomas, medallas y moderación. |
| **Idioma** | Lengua objetivo soportada. Ver [idiomas](./idiomas.md). |
| **Curso** | Oferta formativa de un idioma: conjunto ordenado de unidades.  |
| **Unidad** | Agrupación temática y numerada de lecciones dentro de un curso; termina en un hito (examen de unidad). |
| **Nivel del curso** | Etiqueta descriptiva de dificultad (p. ej. «Intermedio»); no es MCER ni controla el desbloqueo. |
| **Hito** | Último nodo de una unidad: su examen. |
| **Lección** | Nodo de la ruta: tarjetas + actividades. |
| **Créditos** | Moneda virtual del usuario (icono de tarjeta de crédito); se gasta en la Tienda. **No es XP**: son magnitudes distintas y no se mezclan. |
| **Problema del día** | Reto diario corto que da XP extra. |
| **Meta diaria** | Objetivo diario de XP. |
| **Tilde** | Nombre de marca que aparece en los prototipos HTML ([P-11](../07-decisiones/pendientes.md)). |
| **Mazo** | Colección de tarjetas. |
| **Tarjeta (flashcard)** | Unidad mínima de contenido (anverso/reverso). |
| **SRS** | Repetición espaciada: calcula cuándo repasar cada tarjeta. |
| **Actividad** | Minijuego de práctica (trazo, emparejamiento, construcción de frases). |
| **Examen inicial** | Prueba de colocación al empezar un curso. **Aparcado** ([aparcado](../07-decisiones/aparcado.md)). |
| **Examen de unidad** | Prueba cronometrada (hito) que desbloquea la siguiente unidad. |
| **Mis cursos** | Sección de «Mi perfil» con los cursos en los que el usuario está inscrito. |
| **Repositorio estático** | Origen de contenido curado y almacenado. Ver [contenido-y-comunidad](../03-modulos/contenido-y-comunidad.md). |
| **Generación automática** | Origen de contenido derivado por reglas a partir de tarjetas (preguntas, actividades). |
| **Evento de actividad** | Hecho emitido por un módulo (tarjeta repasada, partida jugada…) que consume Gamificación y Dashboards. |
| **XP** | Puntos de experiencia. |
| **Racha** | Días consecutivos con actividad mínima. |
