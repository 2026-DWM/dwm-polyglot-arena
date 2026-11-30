---
id: mod-contenido
titulo: Módulo Contenido y comunidad
estado: borrador
depende_de: [roles, cursos-niveles, modelo-datos]
---

# Contenido y comunidad

## Orígenes de contenido
Hay **dos tipos** ([D-04](../07-decisiones/decisiones.md)):

| Origen | Qué es | Quién lo produce |
|---|---|---|
| **Repositorio estático** | Contenido curado y almacenado: cursos, lecciones, mazos, tarjetas, bancos de preguntas. | Administrador, Profesor, datos semilla. |
| **Generación automática** | Contenido derivado por reglas desde las tarjetas: preguntas de examen, parejas de emparejamiento, frases para construir, distractores. | El sistema, sin intervención humana. |

- **CON-R01** El repositorio estático es la fuente de verdad; lo generado **no** sustituye a las tarjetas.
- **CON-R02** El contenido generado se produce bajo demanda y no es editable; se puede regenerar.
- **CON-R03** Actividades y exámenes usan generación automática por defecto, y pueden complementarse con bancos curados.
- **CON-R04** «Generación automática» significa **por reglas**; el uso de IA generativa está pendiente ([P-01](../07-decisiones/pendientes.md)).

## Editor (Profesor / Administrador)
- **CON-R05** Crear, editar y eliminar cursos, unidades, lecciones, mazos y tarjetas; reordenar y etiquetar.
- **CON-R06** Agrupar tarjetas en lecciones y lecciones en unidades.
- **CON-R07** Importación en lote (p. ej. CSV): mejora deseable.
- **CON-R08** Vista previa tal como la verá el usuario.
- **CON-R09** Un curso en *borrador* no es visible para los usuarios; al *publicarse* sí.

## Visibilidad de mazos
- **CON-R10** Cada mazo es *privado*, *no listado* (por enlace) o *público*.

## Repositorio público
- **CON-R11** Búsqueda y filtrado por idioma, nivel, etiquetas, popularidad y novedad.
- **CON-R12** Ficha: descripción, autor, nº de tarjetas, valoraciones, nº de clones.

## Clonado
- **CON-R13** Clonar crea una **copia independiente** en la biblioteca del usuario.
- **CON-R14** Se conserva la referencia al original (atribución).
- **CON-R15** Ediciones posteriores no se propagan en ningún sentido.
- **CON-R16** El SRS del usuario empieza desde cero en la copia.

## Moderación
- **CON-R17** Cualquier usuario puede **reportar** contenido.
- **CON-R18** El Administrador puede ocultar o retirar mazos públicos.
- **CON-R19** Un mazo retirado sale del repositorio; las copias ya clonadas permanecen.
