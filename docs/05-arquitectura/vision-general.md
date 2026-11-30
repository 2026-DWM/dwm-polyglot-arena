---
id: arq-general
titulo: Arquitectura — visión general
estado: borrador
depende_de: []
---

# Arquitectura lógica

Tres capas con comunicación unidireccional: la presentación solo habla con la API, y solo la API habla con los datos.

```
┌──────────────────────────────────────────────────────────────┐
│  PRESENTACIÓN — SPA Blazor (Razor + Blazorise)               │
│  Páginas · Componentes · Estado de cliente · JS Interop      │
└───────────────────────────────┬──────────────────────────────┘
                                │  HTTP / JSON (REST)
┌───────────────────────────────▼──────────────────────────────┐
│  SERVICIOS — ASP.NET Core MVC (API REST)                     │
│  Controladores · Lógica de negocio · Auth · Validación       │
└───────────────────────────────┬──────────────────────────────┘
                                │  Acceso a datos
┌───────────────────────────────▼──────────────────────────────┐
│  DATOS — EF Core + SQL Server                                │
│  Entidades · Repositorios · Migraciones                      │
└──────────────────────────────────────────────────────────────┘
```

Detalle: [presentacion](./presentacion.md) · [api](./api.md) · [datos](./datos.md) · [reutilizacion-maui](./reutilizacion-maui.md) · [solucion](./solucion.md).

## Reglas
- **ARQ-R01** La presentación nunca accede a la base de datos.
- **ARQ-R02** Ninguna regla crítica reside en el cliente.
- **ARQ-R03** Los módulos de negocio se comunican mediante eventos de actividad ([modulos](../03-modulos/README.md)).
- **ARQ-R04** Blazor WebAssembly vs. Server está pendiente ([P-07](../07-decisiones/pendientes.md)); la arquitectura vale para ambos.
