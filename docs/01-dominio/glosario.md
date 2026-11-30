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
| Niveles MCER: **A1, A2, B1, B2, C1, C2** | `Nivel 1`, `Nivel 2`… (numerados dentro de cada curso) | Decisión [D-02](../07-decisiones/decisiones.md): no se usa la escala MCER. |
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
| **Curso** | Oferta formativa de un idioma: conjunto ordenado de niveles. Aparece en el catálogo de la pantalla principal. |
| **Nivel** | Agrupación numerada de lecciones dentro de un curso; se supera con un examen de nivel. |
| **Lección** | Nodo del mapa: tarjetas + actividades. |
| **Mazo** | Colección de tarjetas. |
| **Tarjeta (flashcard)** | Unidad mínima de contenido (anverso/reverso). |
| **SRS** | Repetición espaciada: calcula cuándo repasar cada tarjeta. |
| **Actividad** | Minijuego de práctica (trazo, emparejamiento, construcción de frases). |
| **Examen inicial** | Prueba de colocación al empezar un curso. |
| **Examen de nivel** | Prueba cronometrada que desbloquea el siguiente nivel. |
| **Mis cursos** | Sección de «Mi perfil» con los cursos en los que el usuario está inscrito. |
| **Repositorio estático** | Origen de contenido curado y almacenado. Ver [contenido-y-comunidad](../03-modulos/contenido-y-comunidad.md). |
| **Generación automática** | Origen de contenido derivado por reglas a partir de tarjetas (preguntas, actividades). |
| **Evento de actividad** | Hecho emitido por un módulo (tarjeta repasada, partida jugada…) que consume Gamificación y Dashboards. |
| **XP** | Puntos de experiencia. |
| **Racha** | Días consecutivos con actividad mínima. |
