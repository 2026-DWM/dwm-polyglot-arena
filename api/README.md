# Tilde API (v1 en memoria)

API REST en ASP.NET Core (.NET 10, LTS), Minimal API con lógica de dominio completa en memoria, lista para sustituir el almacén (`IAppStore`) por EF Core + SQL Server cuando corresponda.

> Sin autenticación todavía: las operaciones actúan sobre el usuario semilla **Marta** (`marta_l`, rol `Usuario`) para facilitar las pruebas.

## Ejecutar
```bash
cd api
dotnet run
```
Escucha en `http://localhost:5080`. OpenAPI publicado en `http://localhost:5080/openapi/v1.json`.

## Endpoints principales

### Sistema
| Método | Ruta | Descripción |
|---|---|---|
| GET | `/health` | Estado de la API (`{"status":"ok"}`) |
| GET | `/openapi/v1.json` | Contrato OpenAPI |

### Usuario y preferencias
| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/v1/me` | Resumen de usuario (nombre, alias, rol, racha, créditos) |
| GET / PATCH | `/api/v1/me/settings` | Preferencias (tema, meta diaria XP, zona horaria, modo concentración, ranking) |
| GET | `/api/v1/me/profile` | Mi perfil: 4 tarjetas resumen, Mis cursos y Logros |
| GET | `/api/v1/me/dashboard` | Analíticas de dominio SRS, precisión, tiempo y puntos débiles |
| GET | `/api/v1/me/badges` | Catálogo de medallas y cuáles están desbloqueadas |

### Idiomas y cursos (8 idiomas: `en`, `fr`, `es`, `it`, `ja`, `zh`, `ru`, `ar`)
| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/v1/languages` | Metadatos de los 8 idiomas (escritura, dirección LTR/RTL, trazos, actividades) |
| GET | `/api/v1/courses` | Cursos publicados y avance del usuario |
| POST | `/api/v1/courses/{lang}/start` | Empieza un curso en la Unidad 1 (`CUR-R03`) |
| GET | `/api/v1/courses/{lang}/unit` | Unidad actual y ruta de nodos |
| GET | `/api/v1/courses/{lang}/units` | Todas las unidades del curso |
| GET | `/api/v1/courses/{lang}/lessons/{lessonId}` | Detalle de lección |
| GET | `/api/v1/courses/{lang}/decks` | Mazos públicos y propios del idioma |

### Estudio, SRS (SM-2) y clonación
| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/v1/study/lessons/{lessonId}/queue` | Cola SRS (vencidas primero, luego nuevas según límite diario) |
| POST | `/api/v1/study/lessons/{lessonId}/reviews` | Valoración `OtraVez` / `Dificil` / `Bien` / `Facil` |
| POST | `/api/v1/study/lessons/{lessonId}/complete` | Completa la lección, suma XP/créditos y desbloquea la siguiente |
| POST | `/api/v1/decks/{deckId}/clone` | Clona un mazo público como copia independiente |

### Actividades (generación automática por reglas)
| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/v1/activities/lessons/{lessonId}/matching` | Partida de emparejamiento |
| GET | `/api/v1/activities/lessons/{lessonId}/sentence-builder` | Construcción de frases |
| GET | `/api/v1/activities/lessons/{lessonId}/tracing` | Práctica guiada de trazos (solo idiomas aplicables) |
| POST | `/api/v1/activities/attempts` | Registra intento y marca tarjetas débiles ante errores repetidos |
| GET | `/api/v1/courses/{lang}/daily-challenge` | Problema del día |
| POST | `/api/v1/courses/{lang}/daily-challenge/submit` | Valida el Problema del día (+15 XP extra una vez al día) |
| POST | `/api/v1/translate` | Consulta de traducción en el repositorio estático (sin XP) |

### Exámenes de unidad (validados en servidor)
| Método | Ruta | Descripción |
|---|---|---|
| POST | `/api/v1/courses/{lang}/units/{unitNumber}/exam/start` | Inicia el examen cronometrado (solo si todas las lecciones previas están completas) |
| POST | `/api/v1/exams/attempts/{attemptId}/submit` | Corrige en servidor, muestra puntos débiles y desbloquea la siguiente unidad si aprueba |
| GET | `/api/v1/exams/attempts/{attemptId}` | Consulta resultado de un intento |

### Gamificación
| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/v1/daily-goal` | Meta diaria de XP y progreso |
| GET | `/api/v1/courses/{lang}/ranking` | Ranking semanal por XP |
| GET | `/api/v1/store` | Artículos de la tienda (en créditos, no XP) |
| POST | `/api/v1/store/{itemId}/purchase` | Compra con créditos |
| GET | `/api/v1/badges` | Catálogo de medallas |

## CORS
Permite el origen `http://localhost:3000` (frontend en `/web`) con métodos `GET`, `POST`, `PATCH`, `PUT`, `DELETE`, `OPTIONS`.
