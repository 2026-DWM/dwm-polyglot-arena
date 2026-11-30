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
| **P-07** | Blazor WebAssembly vs. Server. | Decidir en diseño técnico. |
| **P-08** | ¿Qué significa en las notas «Repo estático / Generación automática… 2 tipos»? ¿Solo orígenes de contenido o también de exámenes? | Ambos usan los dos orígenes. |
| **P-09** | ¿Cómo se identifican y nombran los niveles dentro de un curso? | Numerados, con nombre descriptivo opcional. |

## Riesgos

| Tema | Riesgo | Mitigación |
|---|---|---|
| Algoritmo SRS | SM-2 clásico vs. variante moderna. | SM-2 simplificado tras interfaz ([D-05](./decisiones.md)). |
| Trazo | Reconocimiento automático complejo. | Autoevaluación guiada. |
| Contenido | Ocho idiomas multiplican el contenido necesario. | Semilla reducida y generación automática ([P-02](#preguntas-abiertas-requieren-respuesta-del-autor)). |
| Escrituras | RTL y formas contextuales (árabe), variantes (chino). | Requisitos RTL desde el inicio ([IDI-R04](../01-dominio/idiomas.md)). |
| Moderación | Contenido inapropiado o con derechos. | Reportes, retirada manual, términos de uso. |
| Voz | Disponibilidad de voces por navegador e idioma. | Degradación elegante. |
