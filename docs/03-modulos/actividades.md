---
id: mod-actividades
titulo: Módulo Actividades (práctica activa)
estado: borrador
depende_de: [mod-flashcards, idiomas]
---

# Actividades

Refuerzan lo estudiado con otra modalidad cognitiva. Cada partida registra aciertos, errores y tiempo.

## Tipos
**a) Lienzo de trazos** — solo en idiomas con escritura donde aplique ([IDI-R02](../01-dominio/idiomas.md)).
- Dibujo a mano alzada (ratón, táctil, lápiz) guiado por referencia (orden y dirección de trazos).
- Alcance inicial: práctica guiada y **autoevaluación**, sin reconocimiento automático.
- Funciones: borrar, rehacer, mostrar/ocultar guía, repetir.

**b) Emparejamiento** — dos columnas (carácter↔lectura, palabra↔significado); puntuación por aciertos, errores y tiempo.

**c) Construcción de frases** — reconstruir una frase ordenando fichas; se valida el orden y se explica el error si hay causa gramatical clara.

**d) Problema del día** — reto diario corto (~3 minutos) de construcción de frases u otro tipo, con **+15 XP** extra una vez al día. Visible en Inicio ([prototipo](../04-interfaz/prototipos/inicio-claro.html)) y en el menú.

**e) Traducir** — entrada del menú sin definición ([P-15](../07-decisiones/pendientes.md)).

> El modo examen cronometrado pasó al módulo [Exámenes](./examenes.md). La entrada **Actividades** del menú es la ruta de lecciones, no este módulo ([P-18](../07-decisiones/pendientes.md)).

## Reglas
- **ACT-R01** Las actividades se **generan automáticamente** a partir de las tarjetas de la lección o del mazo; no requieren contenido aparte ([contenido-y-comunidad](./contenido-y-comunidad.md), CON-R03).
- **ACT-R02** El rendimiento influye en el SRS ([FLC-R08](./flashcards-srs.md)).
- **ACT-R03** Cada partida emite un evento de actividad.
- **ACT-R04** Los componentes deben funcionar con entrada táctil y con texto RTL cuando aplique.
- **ACT-R05** Las actividades disponibles para un idioma las determina la configuración del idioma, no el código.
- **ACT-R06** El Problema del día se genera automáticamente cada día y su resultado emite un evento de actividad.
