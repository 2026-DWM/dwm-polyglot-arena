---
id: mod-flashcards
titulo: Módulo Flashcards y repetición espaciada
estado: borrador
depende_de: [modelo-datos, idiomas]
---

# Flashcards y SRS

**Qué hace.** Presenta tarjetas y decide cuándo debe volver a verse cada una según el rendimiento del usuario.

## Tarjeta
Anverso (carácter, palabra o frase) y reverso (lectura, significado, notas, ejemplos). Puede incluir texto en la lengua objetivo, lectura auxiliar (romaji, pinyin, transliteración), traducción, imagen opcional y metadatos (etiquetas y **tipo**: carácter/símbolo, vocabulario, frase, gramática). El catálogo de tipos concretos depende del idioma ([idiomas](../01-dominio/idiomas.md)).

## Reglas
- **FLC-R01** Cada tarjeta, **para cada usuario**, tiene estado propio: *nueva*, *en aprendizaje*, *en repaso* o *dominada*.
- **FLC-R02** Tras ver una tarjeta, el usuario valora su recuerdo: *otra vez / difícil / bien / fácil*.
- **FLC-R03** La próxima fecha de repaso la calcula un algoritmo tipo SM-2 o similar: buen recuerdo alarga el intervalo; fallo lo reinicia o acorta; cada tarjeta tiene su factor de facilidad. El algoritmo va tras una interfaz sustituible ([D-05](../07-decisiones/decisiones.md)).
- **FLC-R04** Una tarjeta es **dominada** cuando su intervalo supera un umbral configurable (p. ej. 21 días) sin fallos recientes.
- **FLC-R05** Límite diario de tarjetas nuevas; orden: vencidas primero, luego nuevas.
- **FLC-R06** El estado SRS pertenece al usuario, **no** al mazo.
- **FLC-R07** Pronunciación por síntesis de voz del navegador; sin voz disponible, se informa y la tarjeta sigue usable.
- **FLC-R08** Un error repetido en [Actividades](./actividades.md) marca la tarjeta como débil y afecta a su SRS.
- **FLC-R09** Cada repaso genera un Registro de Repaso inmutable y un evento de actividad.

## Conexiones
Alimenta [Gamificación](./gamificacion.md) (XP, racha), [Dashboards](./dashboards.md) (acierto, dominio) y el mapa (una lección se completa al aprender sus tarjetas).
