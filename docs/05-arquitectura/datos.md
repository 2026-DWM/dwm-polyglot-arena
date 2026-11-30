---
id: arq-datos
titulo: Capa de datos (EF Core + SQL Server)
estado: borrador
depende_de: [arq-general, modelo-datos]
---

# Capa de datos

## Responsabilidades
- Mapear las entidades de [modelo-de-datos](../01-dominio/modelo-de-datos.md) a tablas.
- Encapsular el acceso (repositorios o unidad de trabajo).
- Migraciones y **datos semilla**: idiomas (8), roles, contenido oficial, catálogo de medallas.
- Integridad referencial y transacciones en operaciones compuestas (p. ej. cerrar sesión: guardar repasos, actualizar SRS, sumar XP, evaluar medallas).

## Consideraciones
- Índices para: tarjetas vencidas por usuario, búsquedas del repositorio, catálogo de cursos por idioma, historial por fechas.
- Estadísticas resumidas para aliviar los dashboards.
- Eliminación lógica para contenido moderado o retirado.
- El rol es un valor cerrado del usuario ([MOD-R07](../01-dominio/modelo-de-datos.md)).
