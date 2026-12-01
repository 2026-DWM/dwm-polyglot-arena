---
id: arq-general
titulo: Arquitectura — visión general
estado: borrador
depende_de: []
---

# Arquitectura lógica

Frontend y backend son **proyectos independientes con despliegue separado** ([D-16](../07-decisiones/decisiones.md)). El frontend solo habla con la API, y solo la API habla con los datos.

```
┌──────────────────────────────────────────────────────────────┐
│  FRONTEND — /web · Next.js (App Router) + TypeScript         │
│  Tailwind · lucide-react · TanStack Query                    │
└───────────────────────────────┬──────────────────────────────┘
                                │  HTTP / JSON (REST + OpenAPI)
┌───────────────────────────────▼──────────────────────────────┐
│  API — /api · ASP.NET Core Web API (.NET LTS)                │
│  Endpoints · Lógica de negocio · Autenticación · Validación  │
└───────────────────────────────┬──────────────────────────────┘
                                │  Acceso a datos (previsto)
┌───────────────────────────────▼──────────────────────────────┐
│  DATOS — EF Core + SQL Server (previsto; sin BD en v0)       │
└──────────────────────────────────────────────────────────────┘
```

Detalle: [presentacion](./presentacion.md) · [api](./api.md) · [datos](./datos.md) · [solucion](./solucion.md).

## Reglas
- **ARQ-R01** El frontend nunca accede a la base de datos.
- **ARQ-R02** Ninguna regla crítica reside en el cliente.
- **ARQ-R03** Los módulos de negocio se comunican mediante eventos de actividad ([modulos](../03-modulos/README.md)).
- **ARQ-R04** El contrato entre frontend y API es el OpenAPI que publica la API; el cliente se generará a partir de él.
