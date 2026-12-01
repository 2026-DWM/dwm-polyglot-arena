---
id: modelo-datos
titulo: Modelo conceptual de datos
estado: borrador
depende_de: [glosario, roles, cursos-niveles, idiomas]
---

# Modelo conceptual de datos

## Entidades

| Entidad | Descripción |
|---|---|
| **Usuario** | Cuenta, **rol** (Usuario/Profesor/Administrador), preferencias (idioma de interfaz, tema claro/oscuro, meta diaria, zona horaria). |
| **Idioma** | Lengua objetivo: escritura, dirección, voz, actividades aplicables. |
| **Curso** | Oferta formativa de un idioma: título, descripción, nivel descriptivo, autor, estado (borrador/publicado). |
| **Unidad** | Unidad numerada de un curso, con título y descripción; culmina en un examen (hito). |
| **Lección** | Nodo del mapa; referencia tarjetas y actividades; tiene predecesores. |
| **Mazo** | Colección de tarjetas: título, descripción, idioma, visibilidad, autor, origen (oficial/comunidad). |
| **Tarjeta** | Anverso, reverso, lectura, tipo, metadatos. Pertenece a un mazo. |
| **Etiqueta** | Palabra clave para mazos y tarjetas. |
| **Inscripción** | Usuario ↔ Curso: estado y unidad actual. |
| **Progreso de Tarjeta** | Estado SRS de una tarjeta para un usuario. |
| **Progreso de Lección** | Estado de una lección para un usuario y mejor resultado. |
| **Sesión de Estudio** | Periodo de actividad continua: inicio, fin, tipo, resumen. |
| **Registro de Repaso** | Evento inmutable: tarjeta, valoración, momento, tiempo. |
| **Intento de Actividad** | Resultado de una partida de una actividad. |
| **Examen / Intento de Examen** | Definición de examen (inicial o de nivel) y resultado de cada intento. |
| **Problema del día** | Reto diario (uno por usuario y día) con su resultado y XP extra. |
| **Artículo de Tienda** | Elemento canjeable por créditos *(por definir, [P-13](../07-decisiones/pendientes.md))*. |
| **Medalla** | Definición de logro: nombre, descripción, condición, icono. |
| **Medalla Obtenida** | Usuario ↔ Medalla con fecha. |
| **Estadística de Usuario** | XP total, **créditos**, racha actual y mejor, XP del día, última actividad. |
| **Valoración** | Puntuación y comentario de un usuario sobre un mazo/curso público. |
| **Clonación** | Mazo copia → mazo original, con fecha. |
| **Reporte** | Denuncia de contenido con motivo y estado. |

## Relaciones
- Idioma 1:N Curso; Curso 1:N Unidad; Unidad 1:N Lección (ordenadas, con predecesoras/sucesoras).
- Idioma 1:N Mazo; Mazo 1:N Tarjeta; Mazo y Tarjeta N:M Etiqueta; Lección N:M Tarjeta.
- Usuario 1:N Mazo/Curso (autoría; los oficiales pertenecen a una cuenta de sistema).
- Usuario ↔ Curso vía **Inscripción**; Usuario ↔ Tarjeta vía **Progreso de Tarjeta** (único por par); Usuario ↔ Lección vía **Progreso de Lección**.
- Usuario 1:N Sesión de Estudio; Sesión 1:N Registro de Repaso / Intento de Actividad; Usuario 1:N Intento de Examen.
- Usuario ↔ Medalla vía **Medalla Obtenida**; Usuario 1:1 Estadística de Usuario.
- Usuario puede valorar (una por usuario y mazo/curso) y reportar.
- Clonación: autorrelación de Mazo.

## Diagrama

```
Idioma ─1:N─► Curso ─1:N─► Unidad ─1:N─► Lección ◄─N:M─► Tarjeta ◄─N:1─ Mazo ◄─1:N─ Usuario
                │                          │              │            │ N:M
 Usuario ─Inscripción─► Curso              │              │            ▼
   ├─1:N─► Progreso de Lección ────────────┘              │         Etiqueta
   ├─1:N─► Progreso de Tarjeta ───────────────────────────┘
   ├─1:N─► Sesión de Estudio ─1:N─► Registro de Repaso / Intento de Actividad
   ├─1:N─► Intento de Examen
   ├─N:M─► Medalla (vía Medalla Obtenida)
   └─1:1─► Estadística de Usuario
Mazo ─(copia de)─► Mazo   [Clonación]
```

## Decisiones de modelado
1. **MOD-R01** Contenido y progreso separados: el contenido es compartible; el progreso es personal.
2. **MOD-R02** Registros de Repaso inmutables; las analíticas se calculan sobre ellos.
3. **MOD-R03** Clonar = copiar, no enlazar.
4. **MOD-R04** Medallas definidas como datos: añadir una no cambia la lógica.
5. **MOD-R05** Idioma como dimensión de primer nivel.
6. **MOD-R06** Los niveles son números, nunca etiquetas MCER ([D-02](../07-decisiones/decisiones.md)).
7. **MOD-R07** El rol es un atributo de Usuario con un conjunto cerrado de valores.
