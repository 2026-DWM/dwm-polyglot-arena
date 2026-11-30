---
id: modulos
titulo: Mapa de módulos
estado: borrador
depende_de: [glosario]
---

# Módulos

| Módulo | Documento | Prefijo de reglas |
|---|---|---|
| Flashcards y SRS | [flashcards-srs](./flashcards-srs.md) | `FLC` |
| Actividades | [actividades](./actividades.md) | `ACT` |
| Exámenes | [examenes](./examenes.md) | `EXA` |
| Gamificación y progresión | [gamificacion](./gamificacion.md) | `GAM` |
| Dashboards | [dashboards](./dashboards.md) | `DSH` |
| Contenido y comunidad | [contenido-y-comunidad](./contenido-y-comunidad.md) | `CON` |

## Relaciones

```
Contenido y comunidad ──mazos, cursos, lecciones──► Flashcards/SRS
                                                        │ tarjetas
                          Actividades ◄─────────────────┤
                          Exámenes   ◄──────────────────┘
                              │ eventos de actividad (todos los módulos emiten)
                              ▼
                        Gamificación ──► Dashboards
```

## Principio de integración
Flashcards, Actividades, Exámenes y Contenido **emiten eventos de actividad** (tarjeta repasada, partida jugada, examen superado, mazo creado). **Gamificación** los interpreta (XP, rachas, medallas, desbloqueos) y **Dashboards** los resume. Los módulos productores no conocen a los consumidores.
