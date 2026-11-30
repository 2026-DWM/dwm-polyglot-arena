---
id: roles
titulo: Roles y permisos
estado: borrador
depende_de: [glosario]
---

# Roles y permisos

Tres roles ([D-01](../07-decisiones/decisiones.md)). Cada cuenta tiene **un** rol; los roles superiores incluyen las capacidades de los inferiores (Administrador ⊃ Profesor ⊃ Usuario).

## Perfiles

| Perfil | Descripción | Necesidades clave |
|---|---|---|
| **Visitante** (sin rol) | Sin sesión. | Conocer la plataforma, ver cursos ofertados, registrarse. |
| **Usuario** | Aprende. Perfil principal. | Inscribirse en cursos, estudiar, practicar, examinarse, ver progreso. |
| **Profesor** | Crea contenido. | Editor cómodo, control de visibilidad, ver uso de su contenido. |
| **Administrador** | Gobierna la plataforma. | Catálogo oficial, idiomas, medallas, moderación, gestión de cuentas. |

## Matriz de permisos

| Capacidad | Visitante | Usuario | Profesor | Administrador |
|---|:-:|:-:|:-:|:-:|
| Ver pantalla principal y cursos ofertados | ✔ | ✔ | ✔ | ✔ |
| Explorar mazos públicos (solo lectura) | ✔ | ✔ | ✔ | ✔ |
| Registrarse / iniciar sesión | ✔ | — | — | — |
| Inscribirse en un curso, hacer examen inicial | — | ✔ | ✔ | ✔ |
| Estudiar, practicar, examinarse | — | ✔ | ✔ | ✔ |
| Ver su dashboard y su perfil («Mis cursos») | — | ✔ | ✔ | ✔ |
| Cambiar sus ajustes (tema, idioma de interfaz…) | — | ✔ | ✔ | ✔ |
| Clonar un mazo público a su biblioteca | — | ✔ | ✔ | ✔ |
| Crear mazos **privados** propios | — | ✔ (*) | ✔ | ✔ |
| Crear/editar cursos, lecciones y mazos; publicarlos | — | — | ✔ | ✔ |
| Ver estadísticas de uso de su contenido | — | — | ✔ | ✔ |
| Reportar contenido | — | ✔ | ✔ | ✔ |
| Ocultar/retirar contenido, resolver reportes | — | — | — | ✔ |
| Gestionar catálogo oficial, idiomas, medallas, cuentas | — | — | — | ✔ |

(*) Provisional, ver [P-03](../07-decisiones/pendientes.md).

## Reglas
- **ROL-R01** Toda autorización se decide en el servidor ([api](../05-arquitectura/api.md)); la UI solo oculta opciones.
- **ROL-R02** Un recurso solo lo edita su autor o un Administrador.
- **ROL-R03** Los mazos oficiales pertenecen a una cuenta de sistema.
- **ROL-R04** Solo el Administrador asigna el rol Profesor ([P-04](../07-decisiones/pendientes.md) sobre el proceso).
