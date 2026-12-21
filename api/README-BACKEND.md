# Tilde API (.NET 10 + EF Core 10 + SQL Server)

## Arquitectura
- **Endpoints (`Endpoints/`):** Minimal APIs por dominio (`ApiEndpoints.cs`, `AuthEndpoints.cs`).
- **Servicios (`Services/`):** `Scoped` con `TildeDbContext` asíncrono:
  - `AuthService`: registro, login y sesiones persistentes (`UserSessions`).
  - `UserService`: perfil, ajustes, meta diaria, dashboard, medallas y ranking.
  - `CourseService`: idiomas, cursos, unidades, lecciones y mazos.
  - `StudyService`: cola SRS (SM-2), repasos y finalización de lecciones.
  - `ActivityService`: 9 actividades interactivas y Problema del día.
  - `ExamService`: exámenes de unidad y de colocación.
  - `StoreService`: tienda con créditos (separados de XP).
  - `GamificationService`: XP, créditos, rachas por zona horaria y medallas.
  - `TranslationService`: diccionario local + fallback externo.
- **Datos (`Data/`):** `TildeDbContext`, `DbInitializer`, `SeedDataBuffer`, `SeedData*.cs` y `Migrations/`.

## Configurar SQL Server en cada equipo
Por defecto `appsettings.json` apunta a `(localdb)\MSSQLLocalDB`. Si usas SQL Server Express o Docker, no modifiques `appsettings.json`; usa `user-secrets`:

    dotnet user-secrets init --project api
    dotnet user-secrets set "ConnectionStrings:TildeDb" "Server=localhost;Database=TildeDb;User Id=sa;Password=TU_CLAVE;TrustServerCertificate=True;" --project api

## Flujo de migraciones
Al modificar entidades en `Domain/` o mapeos en `Data/TildeDbContext.cs`:

    dotnet ef migrations add NombreDelCambio --project api --startup-project api
    dotnet ef database update --project api --startup-project api

Sube siempre a Git la carpeta `api/Migrations/` junto con los cambios del modelo.