---
id: arq-solucion
titulo: Organización de la solución
estado: borrador
depende_de: [arq-general]
---

# Estructura del repositorio

| Carpeta | Contenido |
|---|---|
| `/web` | Frontend Next.js (App Router), TypeScript estricto, Tailwind. |
| `/api` | API ASP.NET Core Web API (.NET LTS), proyecto independiente y mínimo. En v0 solo `GET /health` y OpenAPI. |
| `/design` | HTML de referencia del diseño (inicio claro/oscuro, móvil y moodboards). |
| `/docs` | Esta documentación. |

Frontend y backend se despliegan por separado. Cuando existan acceso a datos y pruebas de reglas de negocio, serán proyectos propios junto a `/api` (EF Core, migraciones y semillas; pruebas unitarias de SRS, XP, rachas y generación de contenido, e integración de la API).
