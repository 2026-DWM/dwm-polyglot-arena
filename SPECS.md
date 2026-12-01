# Polyglot Arena — Especificaciones (resumen ejecutivo)

> Versión 0.2 · Proyecto académico — Máster en Ingeniería Informática (DWM)
> Este archivo es un **resumen**. La especificación detallada vive en [`docs/`](./docs/README.md), organizada como árbol con índice. Ante cualquier duda, manda `docs/`.

## Qué es
Plataforma web gamificada de aprendizaje de idiomas por **cursos**. Combina flashcards con repetición espaciada, actividades de práctica, exámenes de unidad, progresión estilo RPG y dashboards de progreso. Stack: frontend Next.js (`/web`) y API ASP.NET Core (`/api`) como proyectos separados; EF Core y SQL Server previstos.

## Puntos clave
- **Roles:** Usuario, Profesor, Administrador (el visitante es solo «sin sesión»). → [roles](./docs/01-dominio/roles-y-permisos.md)
- **Idiomas:** inglés, francés, español, italiano, japonés, chino, ruso y árabe. → [idiomas](./docs/01-dominio/idiomas.md)
- **Estructura:** curso → unidades → lecciones, con examen de unidad como hito; **no** se usan A1/A2… ni medallas de metal (plata, cobre…). → [glosario](./docs/01-dominio/glosario.md)
- **Módulos:** Flashcards, Actividades, Exámenes, Gamificación, Dashboards, Contenido y comunidad. → [módulos](./docs/03-modulos/README.md)
- **Contenido:** dos orígenes, repositorio estático y generación automática. → [contenido](./docs/03-modulos/contenido-y-comunidad.md)
- **Flujo:** registro → Inicio con la ruta de la Unidad 1 → Continuar; «Mis cursos» en «Mi perfil». Catálogo de cursos y examen inicial **aparcados**. → [flujos](./docs/02-flujos/flujos-de-usuario.md), [aparcado](./docs/07-decisiones/aparcado.md)
- **Interfaz:** los **prototipos HTML** son la fuente de verdad; tema claro y oscuro, sistema de diseño plano. → [prototipos](./docs/04-interfaz/prototipos/README.md), [diseño](./docs/04-interfaz/sistema-de-diseno.md), [pantallas](./docs/04-interfaz/pantallas.md)
- **Arquitectura:** frontend y API separados; reglas de negocio solo en la API. → [arquitectura](./docs/05-arquitectura/vision-general.md)

## Estado
Hay preguntas abiertas que requieren respuesta del autor: [`docs/07-decisiones/pendientes.md`](./docs/07-decisiones/pendientes.md).
