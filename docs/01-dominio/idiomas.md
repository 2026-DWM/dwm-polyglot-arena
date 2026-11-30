---
id: idiomas
titulo: Idiomas soportados
estado: borrador
depende_de: [glosario]
---

# Idiomas

Ocho idiomas en el catálogo ([D-03](../07-decisiones/decisiones.md)). El idioma es una **dimensión de primer nivel** del modelo: mazos, cursos y rutas pertenecen a uno.

| Idioma | Escritura | Dirección | Trazo manuscrito relevante | Notas |
|---|---|---|:-:|---|
| Inglés | Latina | LTR | No | |
| Francés | Latina | LTR | No | Diacríticos. |
| Español | Latina | LTR | No | Diacríticos. Idioma de la interfaz por defecto. |
| Italiano | Latina | LTR | No | |
| Japonés | Hiragana, katakana, kanji | LTR | **Sí** | Lectura (furigana/romaji). Idioma de referencia inicial. |
| Chino | Hanzi | LTR | **Sí** | Pinyin como lectura. Variante simplificada/tradicional: [P-05](../07-decisiones/pendientes.md). |
| Ruso | Cirílica | LTR | Parcial | Transliteración. |
| Árabe | Árabe | **RTL** | **Sí** | Formas contextuales; la UI debe soportar RTL. |

## Reglas
- **IDI-R00** *(Aparcado)* Cada idioma ofrecerá un **examen inicial** propio ([aparcado](../07-decisiones/aparcado.md), A-02). No se implementa todavía.
- **IDI-R01** Añadir un idioma = alta de datos (código, nombre, escritura, dirección, voz) + contenido. Sin cambios de código.
- **IDI-R02** Cada idioma declara qué actividades aplican (p. ej., el lienzo de trazos solo en escrituras no latinas).
- **IDI-R03** Cada idioma declara su lectura auxiliar (romaji, pinyin, transliteración) usada en las tarjetas.
- **IDI-R04** La UI debe soportar texto RTL en los componentes que muestran contenido del idioma.
- **IDI-R05** La pronunciación usa la voz del navegador; si falta voz para el idioma, se avisa y la tarjeta sigue usable ([flashcards-srs](../03-modulos/flashcards-srs.md)).
- **IDI-R06** El idioma de la **interfaz** (español por defecto) es independiente del idioma que se aprende.
