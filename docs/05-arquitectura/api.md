---
id: arq-api
titulo: Capa de servicios (API REST)
estado: borrador
depende_de: [arq-general, roles]
---

# Capa de servicios — `/api` (ASP.NET Core Web API)

## Estado en v0
Minimal API en .NET LTS con `GET /health`, OpenAPI en `/openapi/v1.json` y CORS explícito solo para `http://localhost:3000`. Sin base de datos ni autenticación. Ver `api/README.md`.

## Responsabilidades (objetivo)
- Exponer recursos coherentes y versionables: usuarios, cursos, inscripciones, mazos, tarjetas, lecciones, repasos, actividades, exámenes, medallas, estadísticas, comunidad.
- Aplicar **todas** las reglas de negocio: SRS, desbloqueos, XP, rachas, medallas, generación automática de contenido, permisos.
- Autenticar y autorizar por **rol** (Usuario/Profesor/Administrador) y por propiedad del recurso ([roles-y-permisos](../01-dominio/roles-y-permisos.md)).
- Validar entradas y devolver errores uniformes.
- Paginación, filtrado y ordenación en listados.

## Organización interna
- **Controladores:** adaptan HTTP a casos de uso, sin lógica de negocio.
- **Servicios de dominio/aplicación:** SRS, generación de contenido, exámenes, gamificación, analíticas, contenido, comunidad.
- **DTO:** modelos de la API, distintos de las entidades.

## Transversal
Autenticación por tokens, registro de eventos/errores, manejo centralizado de excepciones, configuración por entorno, CORS acotado al cliente.
