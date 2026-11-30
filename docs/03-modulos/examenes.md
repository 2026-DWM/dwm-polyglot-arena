---
id: mod-examenes
titulo: Módulo Exámenes
estado: borrador
depende_de: [cursos-niveles, mod-flashcards]
---

# Exámenes

Secuencias de preguntas de tipos mixtos con límite de tiempo. Dos tipos:

| Tipo | Cuándo | Efecto |
|---|---|---|
| **Examen inicial** | Al inscribirse en un curso (opcional) | Fija el nivel de partida. |
| **Examen de nivel** | Al completar las lecciones de un nivel | Si se supera, desbloquea el siguiente nivel. |

## Reglas
- **EXA-R01** Las preguntas se obtienen de las tarjetas del curso (generación automática) y/o de un banco curado ([contenido-y-comunidad](./contenido-y-comunidad.md)).
- **EXA-R02** Cada examen tiene **límite de tiempo** y **umbral de aprobado** definidos por nivel.
- **EXA-R03** *Inicial:* no bloquea ni penaliza; asigna nivel de partida según el mejor nivel cuyo umbral se alcanza. Se puede omitir.
- **EXA-R04** *De nivel:* superarlo desbloquea el nivel siguiente, concede XP y posible medalla ([gamificacion](./gamificacion.md)).
- **EXA-R05** Un examen suspendido **no** resta XP ya ganada; impone un reintento tras una espera corta o tras repasar.
- **EXA-R06** Al suspender se muestra un resumen de puntos débiles.
- **EXA-R07** El resultado de cada intento se guarda (Intento de Examen) y emite un evento de actividad.
- **EXA-R08** La corrección y el cronómetro se validan **en el servidor**; el cliente no decide el resultado.
- **EXA-R09** Los niveles se nombran con números ([CUR-R01](../01-dominio/cursos-y-niveles.md)); nunca A1–C2.
