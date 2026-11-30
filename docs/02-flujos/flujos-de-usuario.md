---
id: flujos
titulo: Flujos de usuario
estado: borrador
depende_de: [roles, cursos-niveles]
---

# Flujos de usuario

## F-01 — Primera visita, registro y primer curso
1. El visitante llega a la **pantalla principal** y ve los **cursos ofertados** y una muestra del mapa.
2. Se registra o inicia sesión (rol Usuario por defecto).
3. Elige un curso y se inscribe.
4. El sistema le ofrece el **examen inicial** ([F-02](#f-02--examen-inicial)) o empezar en el Nivel 1.
5. Se crea su inscripción con la primera lección del nivel de partida disponible y un breve tutorial.

## F-02 — Examen inicial
1. Tras inscribirse, el usuario hace una prueba breve de colocación.
2. El sistema evalúa y asigna el **nivel de partida** (niveles anteriores quedan completados o saltados).
3. Se muestra el resultado y el curso arranca en ese nivel. Detalle: [examenes](../03-modulos/examenes.md).

## F-03 — Sesión de estudio diaria (flujo central)
1. El usuario entra a su panel: racha, tarjetas pendientes hoy y siguiente lección de cada curso.
2. Elige **repasar** tarjetas vencidas o **avanzar** con una lección nueva.
3. *Repaso:* tarjeta a tarjeta; recuerda, revela, escucha pronunciación y autoevalúa; el sistema reprograma.
4. *Lección nueva:* tarjetas nuevas (con límite diario) y luego una o varias actividades.
5. **Resumen de sesión:** tarjetas, aciertos, tiempo, XP, racha y medallas.
6. El panel se actualiza y propone el siguiente paso.

## F-04 — Superar un nivel mediante examen
1. Al completar las lecciones de un nivel, el mapa ofrece el **examen de nivel** cronometrado.
2. Si supera el umbral, se desbloquea el siguiente nivel y se concede XP y posible medalla.
3. Si no, recibe un resumen de puntos débiles y puede reintentar tras una espera o tras repasar.

## F-05 — Crear y publicar contenido (Profesor)
1. Abre el editor y crea un mazo, lecciones o un curso (título, idioma, descripción).
2. Añade tarjetas manualmente o por importación en lote.
3. Elige visibilidad (privado, no listado, público); si es público pasa las comprobaciones de moderación.
4. Para un curso: lo ordena en niveles y lo **publica** para que aparezca en la oferta.

## F-06 — Explorar y clonar contenido
1. Busca en el repositorio por idioma, nivel, tema o popularidad.
2. Consulta la ficha (vista previa, autor, valoraciones, clones).
3. Lo **clona**: copia propia, editable e independiente, con SRS desde cero.

## F-07 — Consulta de progreso
El usuario abre los **dashboards** ([dashboards](../03-modulos/dashboards.md)) y decide en qué centrarse. Puede entrar a *Mi perfil → Mis cursos* para ver cada curso y su progreso.

## F-08 — Cambiar ajustes de interfaz
El usuario abre *Ajustes* y cambia el tema **claro/oscuro**; se aplica de inmediato y se recuerda ([ajustes-y-tema](../04-interfaz/ajustes-y-tema.md)).

## F-09 — Moderación (Administrador)
Recibe reportes, revisa el contenido y lo mantiene, oculta o retira. Los mazos retirados desaparecen del repositorio; las copias ya clonadas permanecen.
