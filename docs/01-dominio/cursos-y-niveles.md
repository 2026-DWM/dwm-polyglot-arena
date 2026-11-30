---
id: cursos-niveles
titulo: Cursos, unidades y lecciones
estado: borrador
depende_de: [glosario, idiomas]
---

# Cursos, unidades y lecciones

> Fuente de verdad: los [prototipos HTML](../04-interfaz/prototipos/README.md). La pantalla *Inicio* muestra «Unidad 3: En la oficina · 4 de 7», una ruta de nodos y un «Hito: examen de unidad».

## Jerarquía
```
Idioma ──1:N──► Curso ──1:N──► Unidad ──1:N──► Lección ──N:M──► Tarjeta
                                  └── termina en un Hito: examen de unidad
```
- **Curso:** oferta formativa de un idioma (p. ej. «Inglés profesional»). Es lo que se cursa.
- **Unidad:** agrupación temática y ordenada de lecciones con **título** y **descripción** («Unidad 3: En la oficina — Comunica plazos y acuerdos con claridad»). Muestra su avance como «n de N».
- **Lección:** nodo de la ruta con nombre propio («Saludos formales», «Negociar plazos»).
- **Hito:** último nodo de la unidad; es su examen ([examenes](../03-modulos/examenes.md)).
- **Nivel del curso:** etiqueta **descriptiva** del curso (p. ej. «Intermedio»). No es una escala MCER ni afecta al desbloqueo.

## Estados de un nodo
`completado` · `activo` (el siguiente a realizar) · `bloqueado` · `hito` (examen de unidad).

## Reglas
- **CUR-R01** Las unidades se identifican por **número y título** (`Unidad 3: En la oficina`). El nivel del curso usa palabras descriptivas; prohibido A1–C2 ([glosario](./glosario.md)).
- **CUR-R02** Un usuario puede estar inscrito en varios cursos; cada inscripción tiene progreso independiente. Se listan en *Mi perfil*.
- **CUR-R03** Todo curso empieza en la **Unidad 1** (el examen inicial está [aparcado](../07-decisiones/aparcado.md)).
- **CUR-R04** Un curso lo publica un Profesor o el Administrador. Cómo llega un usuario a un curso (catálogo e inscripción) está [aparcado](../07-decisiones/aparcado.md).
- **CUR-R05** Cada curso pertenece a un único idioma.
- **CUR-R06** Una unidad se supera con su **examen de unidad** (el hito); superarlo desbloquea la unidad siguiente.
- **CUR-R07** Dentro de una unidad las lecciones se hacen **en orden**: solo hay un nodo `activo`; los posteriores están `bloqueados` hasta completar el anterior. El hito se desbloquea al completar todas las lecciones.
- **CUR-R08** Una lección se completa al aprender sus tarjetas y terminar sus actividades.
- **CUR-R09** Cada unidad indica la **duración estimada** de su siguiente lección («unos 8 minutos»).
- **CUR-R10** Un curso se compone de contenido de [repositorio estático](../03-modulos/contenido-y-comunidad.md) y puede enriquecerse con generación automática.

## Estados de la inscripción
`Inscrito` → `En curso` → `Completado` (todas las unidades superadas). Se puede `Abandonar` conservando el historial.
