---
id: pendientes
titulo: Preguntas abiertas y riesgos
estado: borrador
depende_de: [decisiones]
---

# Pendientes

## Preguntas abiertas (requieren respuesta del autor)

| ID | Pregunta | Suposición provisional |
|---|---|---|
| **P-01** | ¿«Generación automática» es por **reglas** a partir de tarjetas, o incluye **IA generativa**? | Por reglas. |
| **P-02** | ¿Qué contenido semilla se carga en la v1 para los 8 idiomas? | Japonés completo (kana + vocabulario básico); el resto, un curso mínimo por idioma. |
| **P-03** | ¿Puede un Usuario crear mazos privados propios o solo consumir/clonar? | Sí puede crear privados; publicar requiere Profesor. |
| **P-04** | ¿Cómo se obtiene el rol Profesor (solicitud, asignación del Administrador)? | Asigna el Administrador. |
| **P-05** | Chino: ¿simplificado, tradicional o ambos? | Simplificado. |
| **P-06** | ¿Alcance del dashboard de Profesor y de Administrador? | Métricas agregadas, sin datos personales. |
| **P-07** | ~~Blazor WebAssembly vs. Server.~~ **Resuelto:** el frontend es Next.js ([D-16](./decisiones.md)). | — |
| **P-08** | ¿Qué significa en las notas «Repo estático / Generación automática… 2 tipos»? ¿Solo orígenes de contenido o también de exámenes? | Ambos usan los dos orígenes. |
| **P-09** | ¿Cómo se identifican las unidades y el «nivel» del curso? | Unidades numeradas con título; nivel del curso descriptivo («Intermedio»). |
| **P-10** | Los prototipos muestran «Nivel intermedio» (etiqueta) y «Nivel 72 %» (barra). ¿Es el nivel del curso, o el nivel de jugador por XP? | Nivel descriptivo del curso; el porcentaje es el avance en él. |
| **P-11** | Los prototipos usan la marca **Tilde**; el repositorio se llama Polyglot Arena. ¿Cuál es el nombre del producto? | Los textos de UI usan «Tilde». |
| **P-12** | ¿Se muestra al usuario un nivel de jugador por XP? No aparece en los prototipos. | No se muestra en la v1. |
| **P-13** | ¿Cómo se ganan los créditos y qué se compra en la Tienda? | Créditos por logros y retos; la Tienda ofrece cosméticos y «congelar racha». |
| **P-14** | ¿Qué mide el Ranking, con qué ámbito (global, amigos, semanal) y con qué privacidad? | Semanal por XP, con alias visible y opción de ocultarse. |
| **P-15** | ¿Qué es «Traducir»? Solo aparece en el menú. | Herramienta de consulta de traducción, sin XP. |
| **P-16** | ¿Dónde se acceden repaso de flashcards, exámenes, dashboards, editor, repositorio y administración? No están en el menú. | Repaso y exámenes desde la ruta; dashboards desde Mi perfil; editor, repositorio y administración por rol. |
| **P-17** | Incoherencias entre variantes: Inicio oscuro titula «Actividades / Unidad 3 · Inglés profesional» y «1.240 puntos»; claro y móvil dicen «Hola, Marta» y «1.240»; el moodboard la llamaba «gemas»; ahora son **créditos** ([D-17](./decisiones.md)). | Se toma la variante clara/móvil, con «créditos». |
| **P-18** | La entrada **Actividades** del menú es la ruta de lecciones, pero «Actividades» es también el módulo de minijuegos. ¿Se renombra una de las dos? | Renombrar la entrada del menú a «Ruta» o «Aprender». |
| **P-19** | ¿Qué hace exactamente el «Modo concentración»? | Oculta racha, créditos y ranking durante las sesiones. |
| **P-20** | En v0 todos los nodos de la ruta están desactivados. ¿Deben mostrarse con el estilo gris de «desactivado» (perdiendo el color de completado/activo/hito) o conservar el color de su estado? | Conservan el color de su estado: comunica el progreso; solo el cursor y la interacción están desactivados. |
| **P-21** | La especificación dice que Logros vive en Mi perfil, pero Mi perfil aún no tiene diseño. ¿Qué más contiene? | Datos de cuenta, estadísticas, Mis cursos y Logros. |
| **P-22** | El HTML oscuro de escritorio titula «Actividades / Unidad 3 · Curso de Inglés»; el claro y el móvil dicen «Hola, Marta». ¿Cuál es el definitivo? | «Hola, Marta» (mayoría). |
| **P-23** | Sin MAUI, ¿hay app móvil futura (PWA, nativa)? | La web responsive basta de momento. |

## Riesgos

| Tema | Riesgo | Mitigación |
|---|---|---|
| Algoritmo SRS | SM-2 clásico vs. variante moderna. | SM-2 simplificado tras interfaz ([D-05](./decisiones.md)). |
| Trazo | Reconocimiento automático complejo. | Autoevaluación guiada. |
| Contenido | Ocho idiomas multiplican el contenido necesario. | Semilla reducida y generación automática ([P-02](#preguntas-abiertas-requieren-respuesta-del-autor)). |
| Escrituras | RTL y formas contextuales (árabe), variantes (chino). | Requisitos RTL desde el inicio ([IDI-R04](../01-dominio/idiomas.md)). |
| Moderación | Contenido inapropiado o con derechos. | Reportes, retirada manual, términos de uso. |
| Voz | Disponibilidad de voces por navegador e idioma. | Degradación elegante. |
