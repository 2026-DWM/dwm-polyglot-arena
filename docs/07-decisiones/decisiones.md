---
id: decisiones
titulo: Registro de decisiones
estado: borrador
depende_de: []
---

# Registro de decisiones

| ID | Decisión | Detalle |
|---|---|---|
| **D-01** | Roles: **Usuario, Profesor, Administrador**. Visitante = sin sesión. | Sustituye a Visitante/Estudiante/Creador/Moderador. [roles-y-permisos](../01-dominio/roles-y-permisos.md) |
| **D-02** | **No** se usan niveles MCER (A1, A2…) ni rangos metálicos (plata, cobre…). Unidades numeradas con título; nivel del curso descriptivo; medallas sin jerarquía. | [glosario](../01-dominio/glosario.md) |
| **D-03** | Ocho idiomas: inglés, francés, español, italiano, japonés, chino, ruso, árabe. Idioma = datos. | [idiomas](../01-dominio/idiomas.md) |
| **D-04** | Dos orígenes de contenido: **repositorio estático** y **generación automática**. | [contenido-y-comunidad](../03-modulos/contenido-y-comunidad.md) |
| **D-05** | SRS tipo SM-2 simplificado tras una interfaz sustituible. | [flashcards-srs](../03-modulos/flashcards-srs.md) |
| **D-06** | Módulos: Flashcards, Actividades, Exámenes, Gamificación, Dashboards, Contenido y comunidad. El modo examen sale de Actividades. | [modulos](../03-modulos/README.md) |
| **D-07** | Tema de interfaz claro y oscuro. | [ajustes-y-tema](../04-interfaz/ajustes-y-tema.md) |
| **D-08** | «Mis cursos» dentro de «Mi perfil». *(El flujo catálogo → inscripción → examen inicial queda aparcado, D-15.)* | [flujos-de-usuario](../02-flujos/flujos-de-usuario.md) |
| **D-09** | Evaluación de trazo: autoevaluación guiada en la versión inicial. | [actividades](../03-modulos/actividades.md) |
| **D-10** | Arquitectura en tres capas; reglas de negocio solo en la API. | [vision-general](../05-arquitectura/vision-general.md) |
| **D-11** | **Los prototipos HTML son la fuente de verdad** de la interfaz; ante conflicto con otro documento, manda el HTML. | [prototipos](../04-interfaz/prototipos/README.md) |
| **D-12** | Estructura Curso → **Unidad** → Lección; cada unidad termina en un **hito: examen de unidad**. Sustituye a «Nivel» como agrupación. | [cursos-y-niveles](../01-dominio/cursos-y-niveles.md) |
| **D-13** | Economía de **créditos** y **Tienda**, **Ranking**, **Problema del día** y **Traducir** forman parte de la navegación principal. | [gamificacion](../03-modulos/gamificacion.md) |
| **D-14** | Sistema de diseño plano (sin sombras, bordes de 1px), acentos pastel rosa y amarillo sobre índigo, en tema claro y oscuro. | [sistema-de-diseno](../04-interfaz/sistema-de-diseno.md) |
| **D-15** | **Aparcados**: catálogo de cursos con inscripción y examen inicial. Todo curso empieza en la Unidad 1. | [aparcado](./aparcado.md) |
| **D-16** | **Stack:** frontend Next.js (App Router, TypeScript estricto, Tailwind, TanStack Query) en `/web` y API ASP.NET Core en `/api`, proyectos separados con despliegue separado. **Sustituye a Blazor + Blazorise** y a MAUI. | [vision-general](../05-arquitectura/vision-general.md) |
| **D-17** | La moneda se llama **créditos** (no gemas), con icono de tarjeta de crédito. **XP y créditos son magnitudes distintas** y no se mezclan. | [gamificacion](../03-modulos/gamificacion.md) |
| **D-18** | **Logros vive dentro de Mi perfil**; el sidebar tiene siete apartados. | [pantallas](../04-interfaz/pantallas.md) |
| **D-19** | El idioma va explícito en la URL (`/[lang]/…`) y el sidebar incluye un selector de curso con panel y confirmación. | [pantallas](../04-interfaz/pantallas.md) |
| **D-20** | En v0 todo botón o acción sin funcionalidad se muestra desactivado, no oculto. | [presentacion](../05-arquitectura/presentacion.md) |
