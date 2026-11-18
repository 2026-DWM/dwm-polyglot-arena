# Polyglot Arena — Especificaciones de Alto Nivel

> Documento conceptual. Describe **qué** hace el sistema y **cómo se organiza**, no cómo se implementa.
> Versión 0.1 · Proyecto académico — Máster en Ingeniería Informática (DWM)

---

## 1. Visión General y Propuesta de Valor

### 1.1 Resumen del producto
Polyglot Arena es una plataforma web gamificada para el aprendizaje estructurado de idiomas, orientada inicialmente a lenguas con sistemas de escritura complejos (japonés: hiragana, katakana, vocabulario y kanjis). Combina tres ideas:

- **Estudio eficiente** mediante flashcards y repetición espaciada (SRS).
- **Práctica activa** mediante minijuegos (trazo a mano alzada, emparejamiento, construcción de frases, exámenes cronometrados).
- **Motivación sostenida** mediante progresión estilo RPG (mapa de lecciones, XP, rachas, medallas) y contenido creado por la comunidad.

### 1.2 Problema que resuelve
Los estudiantes de idiomas con escritura compleja suelen usar herramientas fragmentadas (una app de tarjetas, otra de escritura, otra de juegos) y abandonan por falta de estructura y de motivación. Polyglot Arena unifica estudio, práctica y progresión en un único recorrido coherente.

### 1.3 Propuesta de valor
| Para quién | Valor |
|---|---|
| Estudiante | Ruta clara, repasos en el momento óptimo, práctica variada y sensación constante de avance. |
| Creador de contenido | Herramientas sencillas para crear y compartir mazos y lecciones propios. |
| Comunidad | Repositorio público de mazos reutilizables y clonables. |

### 1.4 Objetivos
1. Ofrecer un ciclo completo de aprendizaje: descubrir → estudiar → practicar → evaluar → avanzar.
2. Maximizar la retención a largo plazo con repetición espaciada adaptativa.
3. Fomentar el hábito diario mediante mecánicas de gamificación.
4. Permitir que el contenido crezca gracias a la comunidad.
5. Diseñar una interfaz modular reutilizable en una futura app híbrida (.NET MAUI).

### 1.5 Alcance y fuera de alcance (versión inicial)
- **Dentro:** los cinco módulos descritos en la sección 3, con el japonés como idioma de referencia.
- **Fuera (por ahora):** reconocimiento automático de escritura manuscrita con IA, chat o mensajería entre usuarios, monetización, aplicación móvil nativa, modo offline completo.
- **Extensibilidad:** el modelo de datos no debe asumir un único idioma; añadir nuevos idiomas debe ser cuestión de contenido, no de rediseño.

---

## 2. Perfiles de Usuario y Flujos Principales

### 2.1 Perfiles

| Perfil | Descripción | Necesidades clave |
|---|---|---|
| **Visitante** | Persona sin sesión iniciada. | Conocer la plataforma, explorar mazos públicos en modo lectura, registrarse. |
| **Estudiante** | Usuario registrado que aprende. Perfil principal. | Estudiar, practicar, ver su progreso, mantener su racha. |
| **Creador** | Estudiante que además crea y publica contenido. No es un rol aparte: es una capacidad de cualquier usuario registrado. | Editor cómodo, control de visibilidad, ver cuánto se usa su contenido. |
| **Administrador / Moderador** | Responsable del catálogo oficial y de la moderación comunitaria. | Revisar contenido reportado, gestionar logros y lecciones oficiales. |

### 2.2 Flujos principales (User Journeys)

**Flujo A — Primera visita y registro**
1. El visitante llega a la página de inicio y ve una descripción del producto y una muestra del mapa de lecciones.
2. Se registra (o inicia sesión) y elige idioma y nivel de partida (principiante absoluto o prueba de nivel breve).
3. El sistema crea su perfil, su mapa de progreso con la primera lección desbloqueada y le presenta un breve tutorial.

**Flujo B — Sesión de estudio diaria (flujo central)**
1. El estudiante entra y llega al **panel principal**: ve su racha, el número de tarjetas pendientes de repaso hoy y la siguiente lección disponible.
2. Decide entre **repasar** tarjetas vencidas o **avanzar** en el mapa con una lección nueva.
3. *Repaso:* el sistema presenta tarjetas una a una; el estudiante recuerda la respuesta, la revela, puede escuchar la pronunciación y autoevalúa su dificultad. El sistema reprograma cada tarjeta según ese resultado.
4. *Lección nueva:* se introducen tarjetas nuevas (límite diario razonable), seguidas de uno o varios minijuegos de práctica.
5. Al terminar, se muestra un **resumen de sesión**: tarjetas revisadas, aciertos, tiempo, XP ganada, estado de la racha y posibles logros desbloqueados.
6. El panel se actualiza y propone el siguiente paso.

**Flujo C — Desbloqueo de nivel mediante examen**
1. Al completar las lecciones de un nodo/nivel, el mapa ofrece un **examen cronometrado**.
2. El estudiante lo realiza; el sistema evalúa y, si supera el umbral de aprobado, desbloquea los siguientes nodos y concede XP y posible medalla.
3. Si no aprueba, recibe un resumen de los puntos débiles y puede reintentar tras una pausa o tras repasar.

**Flujo D — Crear y compartir un mazo**
1. El usuario abre el editor, crea un mazo (título, idioma, descripción) y añade tarjetas.
2. Elige visibilidad: privado o público.
3. Si es público, aparece en el repositorio comunitario tras superar las comprobaciones básicas de moderación.

**Flujo E — Explorar y clonar contenido de la comunidad**
1. El usuario busca en el repositorio por idioma, nivel, tema o popularidad.
2. Consulta la ficha de un mazo (vista previa, autor, valoraciones, nº de clones).
3. Lo **clona** a su biblioteca: obtiene una copia propia, editable e independiente, que empieza a entrar en su ciclo de repaso.

**Flujo F — Consulta de progreso**
El estudiante abre el dashboard para ver su evolución (acierto, tiempo, palabras dominadas, actividad por día) y decide en qué centrarse.

---

## 3. Desglose Funcional por Módulos

### 3.1 Módulo 1 — Flashcards y Repetición Espaciada (SRS)

**Qué hace.** Presenta tarjetas de estudio y decide cuándo debe volver a verse cada una según el rendimiento del usuario.

**Estructura de una tarjeta.** Cada tarjeta tiene un anverso (p. ej., un carácter o palabra) y un reverso (lectura, significado, notas, ejemplos). Puede incluir texto en la lengua objetivo, transcripción/romanización, traducción, imagen opcional y metadatos (etiquetas, tipo: hiragana, katakana, vocabulario, kanji).

**Pronunciación.** Cualquier tarjeta con texto en la lengua objetivo permite reproducir su pronunciación mediante síntesis de voz del navegador. Si el navegador no dispone de voz para el idioma, el sistema informa de forma clara y la tarjeta sigue siendo usable.

**Reglas de negocio del SRS.**
- Cada tarjeta, **para cada usuario**, tiene un estado de aprendizaje propio: *nueva*, *en aprendizaje*, *en repaso* o *dominada*.
- Tras ver una tarjeta, el usuario valora su recuerdo en una escala corta (p. ej., *otra vez / difícil / bien / fácil*).
- El sistema calcula la **próxima fecha de repaso** con un algoritmo de repetición espaciada de tipo SM-2 o similar: un buen recuerdo alarga el intervalo; un fallo lo reinicia o lo acorta, y se ajusta un factor de facilidad propio de cada tarjeta.
- Una tarjeta se considera **dominada** cuando su intervalo supera un umbral configurable (p. ej., 21 días) sin fallos recientes.
- Cada día existe un **límite de tarjetas nuevas** y un orden de prioridad (vencidas primero, luego nuevas) para evitar sobrecarga.
- El estado SRS pertenece al usuario, **no** al mazo: dos usuarios con el mismo mazo tienen progresos independientes.

**Conexiones.** Alimenta la gamificación (XP por repaso, racha), el dashboard (tasas de acierto, palabras dominadas) y el mapa de lecciones (una lección se completa al aprender sus tarjetas).

### 3.2 Módulo 2 — Minijuegos y Práctica Activa

Los minijuegos refuerzan lo estudiado con otra modalidad cognitiva. Cada partida genera un resultado (aciertos, errores, tiempo) que se registra en el progreso.

**a) Lienzo de trazos.**
- El usuario dibuja a mano alzada (ratón, táctil o lápiz) sobre un lienzo, guiado por un modelo de referencia del carácter (orden y dirección de trazos).
- Alcance inicial: **práctica guiada y autoevaluación** (el usuario compara su trazo con la referencia y se valora), sin reconocimiento automático avanzado.
- Funciones: borrar, rehacer, mostrar/ocultar guía, repetir.

**b) Emparejamiento.**
- Se muestran dos columnas (p. ej., carácter ↔ lectura, palabra ↔ significado) y el usuario las une.
- Puntuación según aciertos, errores y tiempo.

**c) Construcción de frases.**
- Se da una frase en un idioma y el usuario la reconstruye ordenando fichas de palabras o partículas.
- Se valida el orden y se explica el error cuando existe una causa gramatical clara.

**d) Modo examen cronometrado.**
- Secuencia de preguntas de tipos mixtos con límite de tiempo.
- Tiene un **umbral de aprobado** definido por nivel; superarlo desbloquea contenido en el mapa.
- Un examen suspendido no penaliza la XP ya ganada, pero impone un reintento tras una espera corta.

**Reglas comunes.**
- Los minijuegos se generan a partir de las tarjetas del contenido de la lección o del mazo elegido; no requieren contenido aparte.
- El rendimiento en minijuegos también influye en el SRS (un error repetido en un carácter lo marca como débil).

### 3.3 Módulo 3 — Gamificación y Progresión (estilo RPG)

**Mapa de lecciones.** Representación visual de un camino con nodos (lecciones), agrupados en regiones o niveles. Cada nodo tiene estados: *bloqueado*, *disponible*, *en curso*, *completado*. Una lección contiene tarjetas y actividades asociadas.

**Reglas de desbloqueo.**
- El primer nodo de cada ruta está disponible desde el inicio.
- Un nodo se desbloquea al completar su(s) predecesor(es).
- El paso entre regiones/niveles exige superar un **examen**.

**Puntos de experiencia (XP).**
- Se obtiene XP por: repasar tarjetas, completar lecciones, ganar minijuegos y aprobar exámenes.
- La XP acumulada determina el **nivel de jugador**; cada nivel requiere más XP que el anterior.
- Existen límites o rendimientos decrecientes para evitar «farmear» XP repitiendo trivialmente la misma actividad.

**Rachas diarias.**
- La racha cuenta los días consecutivos con al menos una actividad mínima (p. ej., completar una meta diaria).
- Se pierde si se salta un día; se puede contemplar un mecanismo opcional de «congelación» de racha.
- Los días se calculan según la zona horaria del usuario.

**Medallas y logros.**
- Catálogo de logros con condiciones claras (p. ej., *primera lección*, *racha de 7 días*, *100 palabras dominadas*, *examen perfecto*).
- Se conceden automáticamente cuando el sistema detecta que se cumple la condición y se notifican al usuario.
- Cada usuario conserva su fecha de obtención.

**Conexiones.** Consume eventos de los módulos 1, 2 y 5; produce datos que se muestran en el dashboard y el perfil.

### 3.4 Módulo 4 — Dashboard de Analíticas

**Qué muestra** (siempre referido al usuario autenticado):
- **Resumen:** nivel, XP, racha actual y mejor racha.
- **Rendimiento:** tasa de acierto global y por tipo de contenido (hiragana, katakana, vocabulario, kanji).
- **Tiempo invertido:** por día, semana y total.
- **Dominio:** palabras/caracteres dominados frente a los que están en aprendizaje.
- **Carga futura:** previsión de repasos para los próximos días.
- **Puntos débiles:** elementos con más fallos.
- **Calendario de actividad:** días estudiados.

**Reglas.**
- Los datos se derivan del historial de sesiones y de repasos; el dashboard no inventa información propia.
- Permite filtrar por rango de fechas y por idioma.
- Debe ser rápido de cargar, usando datos resumidos cuando el historial sea extenso.

### 3.5 Módulo 5 — Gestión de Contenido y Comunidad

**Editor de mazos y lecciones.**
- Crear, editar y eliminar mazos y tarjetas; reordenar y etiquetar.
- Agrupar tarjetas en lecciones para formar rutas propias.
- Importar tarjetas en lote desde un formato sencillo (p. ej., CSV) como mejora deseable.
- Vista previa tal y como la verá el estudiante.

**Visibilidad.** Cada mazo es *privado*, *no listado* (accesible por enlace) o *público*.

**Repositorio público.**
- Búsqueda y filtrado por idioma, nivel, etiquetas, popularidad y novedad.
- Ficha de mazo con descripción, autor, nº de tarjetas, valoraciones y nº de clones.

**Clonado.**
- Clonar crea una **copia independiente** en la biblioteca del usuario.
- Se conserva la **referencia al mazo original** como atribución al autor.
- Las ediciones posteriores del original no alteran la copia, y viceversa.
- El progreso SRS del usuario comienza desde cero en el mazo clonado.

**Moderación.**
- Los usuarios pueden **reportar** contenido inapropiado.
- Moderadores pueden ocultar o retirar mazos públicos.
- Un mazo retirado deja de aparecer en el repositorio, pero las copias ya clonadas permanecen en las bibliotecas privadas de otros usuarios.

### 3.6 Mapa de relaciones entre módulos

```
 Editor / Comunidad (5) ──aporta mazos y lecciones──► Flashcards y SRS (1)
                                                          │
                                         tarjetas         │   resultados de repaso
                                            ▼             ▼
                                   Minijuegos (2) ──► Gamificación (3) ──► Dashboard (4)
                                            │             ▲                    ▲
                                            └─ resultados ┘                    │
                                         (todos los módulos generan eventos de actividad)
```

Principio de integración: los módulos 1, 2 y 5 **emiten eventos de actividad** (tarjeta repasada, partida jugada, mazo creado); el módulo 3 los interpreta para conceder XP, rachas y logros; el módulo 4 los resume para su visualización.

---

## 4. Modelo Conceptual de Datos

### 4.1 Entidades principales

| Entidad | Descripción |
|---|---|
| **Usuario** | Persona registrada. Datos de cuenta, preferencias (idioma de la interfaz, meta diaria, zona horaria) y rol. |
| **Idioma** | Lengua objetivo soportada (p. ej., japonés). Agrupa contenido y define su sistema de escritura. |
| **Mazo** | Colección de tarjetas con título, descripción, idioma, nivel, visibilidad y autor. Puede ser oficial o de la comunidad. |
| **Tarjeta** | Unidad mínima de contenido: anverso, reverso, lectura, tipo y metadatos. Pertenece a un mazo. |
| **Etiqueta** | Palabra clave para clasificar mazos y tarjetas. |
| **Ruta** | Camino de aprendizaje ordenado (conjunto de lecciones de un idioma). |
| **Lección** | Nodo del mapa. Referencia un conjunto de tarjetas y actividades; tiene predecesores. |
| **Nivel / Región** | Agrupación de lecciones que culmina en un examen. |
| **Progreso de Tarjeta** | Estado SRS de **una tarjeta para un usuario**: estado, intervalo, factor de facilidad, próxima fecha de repaso, aciertos y fallos. |
| **Progreso de Lección** | Estado de una lección para un usuario (bloqueada, disponible, en curso, completada) y su mejor resultado. |
| **Sesión de Estudio** | Periodo de actividad continua: inicio, fin, tipo y resumen (tarjetas vistas, aciertos, XP). |
| **Registro de Repaso** | Evento individual: tarjeta revisada, valoración, momento y tiempo de respuesta. Base de las analíticas. |
| **Intento de Minijuego / Examen** | Resultado de una partida o examen: tipo, puntuación, duración, aprobado o no. |
| **Logro (Medalla)** | Definición de un logro: nombre, descripción, condición. |
| **Logro Obtenido** | Relación usuario–logro con fecha de obtención. |
| **Estadística de Usuario** | Valores acumulados: XP total, nivel, racha actual y mejor racha, fecha de última actividad. |
| **Valoración** | Puntuación y comentario opcional de un usuario sobre un mazo público. |
| **Clonación** | Relación entre un mazo copia y su mazo original, con fecha. |
| **Reporte** | Denuncia de contenido, con motivo y estado de resolución. |

### 4.2 Relaciones lógicas

- Un **Usuario** crea muchos **Mazos**; cada Mazo tiene un único autor (los mazos oficiales pertenecen a una cuenta de sistema).
- Un **Mazo** contiene muchas **Tarjetas**; una Tarjeta pertenece a un solo Mazo.
- **Mazo** y **Tarjeta** se asocian a muchas **Etiquetas** (relación muchos-a-muchos).
- Un **Idioma** tiene muchos Mazos y muchas Rutas.
- Una **Ruta** se compone de **Niveles**, y cada Nivel de **Lecciones** ordenadas; las Lecciones se relacionan entre sí como predecesoras/sucesoras.
- Una **Lección** referencia un conjunto de Tarjetas (muchos-a-muchos).
- **Usuario ↔ Tarjeta** se resuelve mediante **Progreso de Tarjeta** (un registro por par usuario–tarjeta).
- **Usuario ↔ Lección** se resuelve mediante **Progreso de Lección**.
- Un Usuario tiene muchas **Sesiones de Estudio**; cada Sesión agrupa muchos **Registros de Repaso** e **Intentos de Minijuego**.
- **Usuario ↔ Logro** se resuelve mediante **Logro Obtenido**.
- Un Usuario tiene una única **Estadística de Usuario**.
- Un Usuario puede **valorar** y **reportar** Mazos (una valoración por usuario y mazo).
- Una **Clonación** enlaza un Mazo copia con su Mazo original (autorrelación de Mazo).

### 4.3 Diagrama conceptual (simplificado)

```
Usuario ──1:N──► Mazo ──1:N──► Tarjeta ◄──N:M──► Lección ◄──N:1── Nivel ◄──N:1── Ruta
   │               │              │                  │
   │               │ N:M          │                  │
   │               ▼              │                  │
   │            Etiqueta          │                  │
   │                              │                  │
   ├──1:N──► Progreso de Tarjeta ─┘                  │
   ├──1:N──► Progreso de Lección ────────────────────┘
   ├──1:N──► Sesión de Estudio ──1:N──► Registro de Repaso / Intento de Minijuego
   ├──N:M──► Logro   (vía Logro Obtenido)
   ├──1:1──► Estadística de Usuario
   └──N:M──► Mazo    (vía Valoración, Reporte)

Mazo ──(copia de)──► Mazo   [Clonación]
```

### 4.4 Decisiones conceptuales relevantes

1. **Contenido y progreso separados.** El contenido (Mazo, Tarjeta) es compartible; el progreso (Progreso de Tarjeta, Sesión…) es siempre personal.
2. **Historial inmutable.** Los Registros de Repaso no se modifican; sobre ellos se calculan analíticas y se pueden reconstruir estados.
3. **Clonación como copia, no como enlace.** Garantiza independencia de edición y evita que cambios del autor rompan el progreso de otros.
4. **Logros definidos como datos.** Añadir un logro nuevo debe ser posible sin cambiar la lógica general del sistema.
5. **Idioma como dimensión de primer nivel**, para facilitar soportar más lenguas.

---

## 5. Arquitectura Lógica de Alto Nivel

### 5.1 Visión general

Arquitectura en **tres capas** con comunicación unidireccional y desacoplada: la presentación solo habla con la API, y solo la API habla con los datos.

```
┌──────────────────────────────────────────────────────────────┐
│  CAPA DE PRESENTACIÓN — SPA Blazor (Razor + Blazorise)       │
│  Páginas · Componentes de UI · Estado de cliente · JS Interop│
└───────────────────────────────┬──────────────────────────────┘
                                │  HTTP / JSON (servicios REST)
┌───────────────────────────────▼──────────────────────────────┐
│  CAPA DE SERVICIOS — ASP.NET Core MVC (API REST)             │
│  Controladores · Lógica de negocio · Autenticación           │
│  y autorización · Validación                                 │
└───────────────────────────────┬──────────────────────────────┘
                                │  Acceso a datos
┌───────────────────────────────▼──────────────────────────────┐
│  CAPA DE DATOS — EF Core + SQL Server                        │
│  Entidades · Repositorios · Migraciones · Persistencia       │
└──────────────────────────────────────────────────────────────┘
```

### 5.2 Capa de presentación (Blazor + Blazorise)

**Responsabilidades.**
- Renderizar la interfaz y gestionar la interacción del usuario.
- Consumir la API REST; **nunca** acceder directamente a la base de datos.
- Mantener estado de UI transitorio (sesión de estudio en curso, filtros, tema visual).
- Presentar retroalimentación inmediata (animaciones de XP, notificaciones de logros).

**Organización conceptual.**
- **Páginas:** inicio, panel principal, mapa de lecciones, sesión de estudio, minijuegos, examen, dashboard, editor, repositorio comunitario, perfil.
- **Componentes reutilizables:** tarjeta de estudio, barra de XP, indicador de racha, nodo del mapa, medalla, lienzo de trazos, selector de dificultad, ficha de mazo, tablas y gráficos.
- **Blazorise + Bootstrap:** componentes de UI estándar (formularios, modales, tablas, navegación) y diseño responsive, con un único tema visual configurable.

**JS Interop (aislado).** El uso de JavaScript se limita a capacidades del navegador sin equivalente directo en .NET:
- **Síntesis de voz** (pronunciación).
- **Lienzo de dibujo** (captura de trazos).
Ambas se encapsulan tras **interfaces de servicio** (por ejemplo, «servicio de voz» y «servicio de lienzo»), de modo que la UI no dependa de los detalles del navegador.

### 5.3 Capa de servicios (API REST — ASP.NET Core MVC)

**Responsabilidades.**
- Exponer recursos coherentes y versionables: usuarios, mazos, tarjetas, lecciones, repasos, minijuegos, logros, estadísticas, comunidad.
- Aplicar **todas las reglas de negocio** (cálculo SRS, desbloqueos, XP, rachas, concesión de logros, permisos de edición/clonación). Ninguna regla crítica reside en el cliente.
- Autenticar y autorizar (identidad de usuario, roles, propiedad del contenido).
- Validar entradas y devolver errores uniformes.
- Ofrecer paginación, filtrado y ordenación en listados (repositorio, historial).

**Organización interna conceptual.**
- **Controladores:** adaptan HTTP a casos de uso; sin lógica de negocio.
- **Servicios de dominio/aplicación:** SRS, gamificación, analíticas, contenido, comunidad.
- **Contratos de intercambio (DTO):** modelos específicos para la API, distintos de las entidades de datos.

**Aspectos transversales:** autenticación basada en tokens, registro de eventos y errores, manejo centralizado de excepciones, configuración por entorno y CORS acotado al cliente.

### 5.4 Capa de datos (EF Core + SQL Server)

**Responsabilidades.**
- Mapear las entidades del modelo conceptual a tablas relacionales.
- Encapsular el acceso mediante repositorios o contexto de unidad de trabajo, para que los servicios no dependan del detalle de persistencia.
- Gestionar migraciones y datos iniciales (idiomas, contenido oficial, catálogo de logros).
- Garantizar integridad referencial y transacciones en operaciones compuestas (p. ej., cerrar una sesión de estudio: guardar repasos, actualizar SRS, sumar XP, evaluar logros).

**Consideraciones.**
- Índices pensados para las consultas más frecuentes (tarjetas vencidas por usuario, búsquedas del repositorio, historial por fechas).
- Estadísticas resumidas para aliviar el dashboard.
- Eliminación lógica para contenido moderado o retirado.

### 5.5 Diseño para reutilización futura en .NET MAUI

Para que la interfaz pueda trasladarse a una aplicación híbrida (MAUI Blazor Hybrid), se establecen estas pautas:

1. **Biblioteca de componentes compartida.** Los componentes Razor reutilizables residen en una librería de clases independiente, sin dependencia del proyecto web anfitrión.
2. **Abstracciones para lo específico de plataforma.** Voz, lienzo, almacenamiento local y notificaciones se acceden mediante **interfaces**; cada anfitrión (web o MAUI) aporta su implementación.
3. **Cliente de API como librería propia.** El acceso a la API REST se centraliza en un cliente tipado y compartido; la UI nunca construye peticiones HTTP directamente.
4. **Contratos compartidos.** Los modelos de intercambio (DTO) viven en una librería común usada por API y clientes.
5. **Diseño responsive y táctil.** Componentes pensados para pantallas pequeñas y entrada táctil desde el inicio.
6. **Sin lógica de negocio en la UI.** La lógica reside en la API, lo que permite que cualquier cliente futuro sea fino.

### 5.6 Organización conceptual de la solución

| Proyecto (conceptual) | Contenido |
|---|---|
| **Cliente Web** | Anfitrión Blazor: páginas, navegación, configuración. |
| **Biblioteca de UI compartida** | Componentes Razor, tema, interfaces de servicios de plataforma. |
| **Contratos compartidos** | DTO y enumeraciones comunes a cliente y API. |
| **API** | Controladores, servicios de negocio, seguridad. |
| **Acceso a datos** | Contexto EF Core, entidades, repositorios, migraciones. |
| **Pruebas** | Pruebas unitarias de reglas de negocio (SRS, XP, rachas) y de integración de la API. |

### 5.7 Requisitos no funcionales de referencia

- **Rendimiento:** la carga de la siguiente tarjeta debe sentirse instantánea; la lista de repasos se obtiene por lotes.
- **Seguridad:** contraseñas protegidas, autorización por propiedad del recurso, protección frente a abuso en endpoints públicos, validación en servidor.
- **Privacidad:** el usuario puede ver y eliminar sus datos y su cuenta.
- **Usabilidad y accesibilidad:** navegación por teclado, contraste adecuado, textos alternativos, interfaz en español y preparada para internacionalización.
- **Mantenibilidad:** separación estricta de capas, reglas de negocio cubiertas por pruebas.
- **Escalabilidad:** API sin estado, de modo que pueda escalar horizontalmente.
- **Compatibilidad:** navegadores modernos de escritorio y móvil.

---

## 6. Riesgos y Decisiones Pendientes

| Tema | Riesgo / duda | Propuesta inicial |
|---|---|---|
| Algoritmo SRS | Elegir entre SM-2 clásico o variante más moderna. | Empezar con SM-2 simplificado, aislado tras una interfaz para poder sustituirlo. |
| Evaluación del trazo | El reconocimiento automático es complejo. | Autoevaluación guiada en la versión inicial. |
| Contenido inicial | Hace falta contenido oficial de calidad (kana, vocabulario básico, kanjis). | Cargar un conjunto semilla reducido (kana completo y vocabulario básico). |
| Moderación | Riesgo de contenido inapropiado o con derechos de autor. | Reportes, retirada manual y términos de uso. |
| Voz | La disponibilidad de voces en japonés depende del navegador. | Degradación elegante y aviso al usuario. |
| Blazor WebAssembly vs. Server | Afecta a latencia, despliegue y reutilización en MAUI. | Decidir en la fase de diseño técnico; la arquitectura aquí descrita es válida para ambos. |

---

## 7. Próximos Pasos Sugeridos

1. Validar este documento y cerrar las decisiones pendientes de la sección 6.
2. Refinar el modelo de datos a nivel lógico (atributos, cardinalidades, restricciones).
3. Definir el catálogo de endpoints de la API a partir de los flujos de la sección 2.
4. Diseñar los wireframes de las pantallas principales.
5. Planificar iteraciones: núcleo (usuarios + mazos + SRS) → práctica y minijuegos → gamificación → dashboard → comunidad.
