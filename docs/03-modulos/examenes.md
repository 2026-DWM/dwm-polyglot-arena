---
id: mod-examenes
titulo: Módulo Exámenes
estado: borrador
depende_de: [cursos-niveles, mod-flashcards, prototipos]
---

# Exámenes

Secuencias de preguntas de tipos mixtos con límite de tiempo. Tipo vigente: **examen de unidad**. El examen inicial de colocación está [aparcado](../07-decisiones/aparcado.md) (A-02).

| Tipo | Cuándo | Efecto | Prototipo |
|---|---|---|---|
| **Examen de unidad** | Es el **hito** al final de cada unidad («Hito: examen de unidad») | Si se supera, desbloquea la unidad siguiente. | Nodo `hito` en *Inicio* |

## Reglas
- **EXA-R01** Las preguntas se obtienen de las tarjetas del curso (generación automática) y/o de un banco curado ([contenido-y-comunidad](./contenido-y-comunidad.md)).
- **EXA-R02** Cada examen tiene **límite de tiempo** y **umbral de aprobado**.
- **EXA-R04** *De unidad:* el nodo hito está **bloqueado** hasta completar todas las lecciones de la unidad ([CUR-R07](../01-dominio/cursos-y-niveles.md)). Superarlo desbloquea la unidad siguiente, concede XP y posible medalla.
- **EXA-R05** Un examen suspendido **no** resta XP ya ganada; impone un reintento tras una espera corta o tras repasar.
- **EXA-R06** Al suspender se muestra un resumen de puntos débiles.
- **EXA-R07** El resultado de cada intento se guarda y emite un evento de actividad.
- **EXA-R08** Corrección y cronómetro se validan **en el servidor**.
- **EXA-R09** Las unidades se nombran con número y título; el nivel del curso con palabras; nunca A1–C2.
