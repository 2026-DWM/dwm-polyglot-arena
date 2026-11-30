---
id: pantallas
titulo: Pantallas y navegación
estado: borrador
depende_de: [roles, cursos-niveles]
---

# Pantallas y navegación

| Pantalla | Acceso | Contenido |
|---|---|---|
| **Pantalla principal** | Todos | **Cursos ofertados** (catálogo filtrable por idioma); si hay sesión, acceso rápido a repasos pendientes y a sus cursos. |
| **Detalle de curso** | Todos | Descripción, niveles, autor, botón de inscripción. |
| **Examen inicial** | Usuario+ | Prueba de colocación tras inscribirse ([examenes](../03-modulos/examenes.md)). |
| **Mi perfil** | Usuario+ | Datos de cuenta, estadísticas, medallas y **Mis cursos**. |
| **Mis cursos** | Usuario+ (dentro de Mi perfil) | Cursos inscritos, nivel actual y progreso; acceso al mapa de cada uno. |
| **Mapa de lecciones** | Usuario+ | Nodos del curso ([gamificacion](../03-modulos/gamificacion.md)). |
| **Sesión de estudio** | Usuario+ | Repaso o lección nueva. |
| **Actividades** | Usuario+ | Lienzo de trazos, emparejamiento, construcción de frases. |
| **Examen de nivel** | Usuario+ | Prueba cronometrada. |
| **Dashboards** | Usuario+ | Ver [dashboards](../03-modulos/dashboards.md). |
| **Editor** | Profesor, Administrador | Cursos, lecciones, mazos, tarjetas. |
| **Repositorio comunitario** | Todos (clonar: Usuario+) | Búsqueda y fichas de mazos. |
| **Ajustes** | Usuario+ | Tema claro/oscuro, idioma de interfaz, meta diaria, zona horaria ([ajustes-y-tema](./ajustes-y-tema.md)). |
| **Administración** | Administrador | Moderación, catálogo oficial, idiomas, medallas, cuentas. |

## Reglas
- **UI-R01** *Mi perfil* contiene *Mis cursos*; la pantalla principal contiene los *cursos ofertados*.
- **UI-R02** Las opciones no permitidas por rol se ocultan, pero la autorización real está en la API ([ROL-R01](../01-dominio/roles-y-permisos.md)).
- **UI-R03** Todas las pantallas funcionan en tema claro y oscuro y en pantallas pequeñas/táctiles.
