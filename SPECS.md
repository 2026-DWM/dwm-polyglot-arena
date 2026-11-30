# Polyglot Arena — Especificaciones (resumen ejecutivo)

> Versión 0.2 · Proyecto académico — Máster en Ingeniería Informática (DWM)
> Este archivo es un **resumen**. La especificación detallada vive en [`docs/`](./docs/README.md), organizada como árbol con índice. Ante cualquier duda, manda `docs/`.

## Qué es
Plataforma web gamificada de aprendizaje de idiomas por **cursos**. Combina flashcards con repetición espaciada, actividades de práctica, exámenes (inicial y de nivel), progresión estilo RPG y dashboards de progreso. Stack: Blazor + Blazorise, ASP.NET Core, EF Core, SQL Server.

## Puntos clave
- **Roles:** Usuario, Profesor, Administrador (el visitante es solo «sin sesión»). → [roles](./docs/01-dominio/roles-y-permisos.md)
- **Idiomas:** inglés, francés, español, italiano, japonés, chino, ruso y árabe. → [idiomas](./docs/01-dominio/idiomas.md)
- **Niveles:** numerados por curso; **no** se usan A1/A2… ni medallas de metal (plata, cobre…). → [glosario](./docs/01-dominio/glosario.md)
- **Módulos:** Flashcards, Actividades, Exámenes, Gamificación, Dashboards, Contenido y comunidad. → [módulos](./docs/03-modulos/README.md)
- **Contenido:** dos orígenes, repositorio estático y generación automática. → [contenido](./docs/03-modulos/contenido-y-comunidad.md)
- **Flujo de curso:** pantalla principal con cursos ofertados → inscripción → examen inicial → mapa; «Mis cursos» en «Mi perfil». → [flujos](./docs/02-flujos/flujos-de-usuario.md)
- **Interfaz:** tema claro y oscuro. → [ajustes](./docs/04-interfaz/ajustes-y-tema.md)
- **Arquitectura:** tres capas; reglas de negocio solo en la API; diseño reutilizable en MAUI. → [arquitectura](./docs/05-arquitectura/vision-general.md)

## Estado
Hay preguntas abiertas que requieren respuesta del autor: [`docs/07-decisiones/pendientes.md`](./docs/07-decisiones/pendientes.md).
