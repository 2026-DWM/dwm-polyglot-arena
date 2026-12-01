# Tilde API (v0)

Esqueleto mínimo de la API: ASP.NET Core (.NET 10, LTS), Minimal API. Sin base de datos ni autenticación.

## Endpoints
| Método | Ruta | Descripción |
|---|---|---|
| GET | `/health` | Estado de la API: `{"status":"ok"}` |
| GET | `/openapi/v1.json` | Contrato OpenAPI |

## Ejecutar
```bash
cd api
dotnet run
```
Escucha en `http://localhost:5080`.

```bash
curl http://localhost:5080/health
curl http://localhost:5080/openapi/v1.json
```

## CORS
Solo se permite el origen `http://localhost:3000` (frontend en `/web`), métodos `GET`. Para otro origen, edita la política en `Program.cs`.
