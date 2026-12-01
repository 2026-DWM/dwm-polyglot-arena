---
id: mod-dashboards
titulo: Módulo Dashboards
estado: borrador
depende_de: [mod-gamificacion, mod-flashcards]
---

# Dashboards

## Dashboards por rol
| Dashboard | Audiencia | Contenido |
|---|---|---|
| **Del estudiante** | Usuario, Profesor, Administrador (propio) | Todo lo de abajo, referido al usuario autenticado. |
| **De contenido** | Profesor | Uso de sus cursos y mazos: inscritos, clones, valoraciones, tarjetas más falladas. |
| **De plataforma** | Administrador | Actividad global, reportes pendientes, contenido más usado. *(Alcance por confirmar: [P-06](../07-decisiones/pendientes.md))* |

## Dashboard del estudiante
- **Resumen:** nivel de jugador, XP, racha actual y mejor racha.
- **Rendimiento:** acierto global y por tipo de contenido.
- **Tiempo invertido:** día, semana y total.
- **Dominio:** elementos dominados vs. en aprendizaje.
- **Carga futura:** previsión de repasos.
- **Puntos débiles:** elementos con más fallos.
- **Calendario de actividad.**
- **Por curso:** unidad actual y avance de cada curso inscrito.

## Tarjetas de estadística (moodboard)
El [moodboard](../04-interfaz/prototipos/moodboard-claro.html) define cuatro tarjetas de resumen: **racha** (días), **créditos acumulados**, **lecciones completadas** y **precisión media**. Son el núcleo del resumen; el resto de paneles no tiene prototipo.

## Reglas
- **DSH-R01** Los datos se derivan del historial; el dashboard no inventa información.
- **DSH-R02** Filtros por rango de fechas, idioma y curso.
- **DSH-R03** Debe cargar rápido; con historial extenso usa datos resumidos.
- **DSH-R04** Un usuario solo ve **sus** datos; un Profesor solo ve las métricas agregadas de **su** contenido, sin datos personales de los alumnos.
- **DSH-R05** Los gráficos funcionan en tema claro y oscuro ([ajustes-y-tema](../04-interfaz/ajustes-y-tema.md)).
