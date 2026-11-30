---
id: mod-gamificacion
titulo: Módulo Gamificación y progresión
estado: borrador
depende_de: [cursos-niveles, mod-flashcards, mod-actividades, mod-examenes]
---

# Gamificación y progresión (estilo RPG)

## Mapa de lecciones
Camino visual con nodos (lecciones) agrupados en niveles. Estados: *bloqueado*, *disponible*, *en curso*, *completado*.
- **GAM-R01** El primer nodo del nivel de partida está disponible.
- **GAM-R02** Un nodo se desbloquea al completar su(s) predecesor(es).
- **GAM-R03** El paso de un nivel al siguiente exige superar su [examen de nivel](./examenes.md).

## XP y nivel de jugador
- **GAM-R04** XP por: repasar tarjetas, completar lecciones, ganar actividades, aprobar exámenes.
- **GAM-R05** La XP acumulada determina el **nivel de jugador**; cada nivel exige más XP.
- **GAM-R06** Límites o rendimientos decrecientes contra el «farmeo».
- **GAM-R07** *Nivel de jugador* (global) es distinto de *nivel de curso* (ver [glosario](../01-dominio/glosario.md)); en la UI se distinguen por nombre.

## Rachas
- **GAM-R08** Días consecutivos con actividad mínima (p. ej. meta diaria).
- **GAM-R09** Se pierde si se salta un día; «congelación» opcional.
- **GAM-R10** Los días se calculan con la zona horaria del usuario.

## Medallas
- **GAM-R11** Catálogo de medallas definido como datos (nombre, descripción, condición, icono); ej.: *primera lección*, *racha de 7 días*, *100 palabras dominadas*, *examen perfecto*.
- **GAM-R12** **Sin jerarquía de metales** (bronce/plata/oro/cobre…): cada medalla es única, con nombre e icono propios ([D-02](../07-decisiones/decisiones.md)).
- **GAM-R13** Se conceden automáticamente al cumplirse la condición, se notifican y guardan fecha.

## Conexiones
Consume eventos de Flashcards, Actividades, Exámenes y Contenido; produce datos para [Dashboards](./dashboards.md) y el perfil.
