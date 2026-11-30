---
id: flujos
titulo: Flujos de usuario
estado: borrador
depende_de: [roles, cursos-niveles]
---

# Flujos de usuario

## F-01 — Registro y primera sesión
1. El visitante se registra o inicia sesión (rol Usuario por defecto).
2. Llega a **Inicio** con su curso en la **Unidad 1** y la primera lección `activa`; ve la ruta, la meta diaria y el Problema del día.
3. Pulsa **Continuar** y comienza ([F-03](#f-03--sesión-de-estudio-diaria-flujo-central)).

> Aparcados ([aparcado](../07-decisiones/aparcado.md)): el catálogo de cursos con inscripción y el examen inicial de colocación. Hasta entonces, todo curso empieza en la Unidad 1.

## F-03 — Sesión de estudio diaria (flujo central)
1. El usuario entra en **Inicio** ([pantallas](../04-interfaz/pantallas.md#pantalla-inicio-ruta-de-aprendizaje--prototipada), prototipo [inicio-claro](../04-interfaz/prototipos/inicio-claro.html)): saludo con la siguiente lección y su duración, racha, gemas, unidad con su ruta, meta diaria y Problema del día.
2. Elige **repasar** tarjetas vencidas o pulsa **Continuar** para avanzar con la lección activa.
3. *Repaso:* tarjeta a tarjeta; recuerda, revela, escucha pronunciación y autoevalúa; el sistema reprograma.
4. *Lección nueva:* tarjetas nuevas (con límite diario) y luego una o varias actividades.
5. **Resumen de sesión:** tarjetas, aciertos, tiempo, XP, racha y medallas.
6. El panel se actualiza y propone el siguiente paso.

## F-04 — Superar una unidad mediante examen
1. Al completar las lecciones de una unidad, el mapa activa el **hito: examen de unidad** cronometrado.
2. Si supera el umbral, se desbloquea la siguiente unidad y se concede XP y posible medalla.
3. Si no, recibe un resumen de puntos débiles y puede reintentar tras una espera o tras repasar.

## F-05 — Crear y publicar contenido (Profesor)
1. Abre el editor y crea un mazo, lecciones o un curso (título, idioma, descripción).
2. Añade tarjetas manualmente o por importación en lote.
3. Elige visibilidad (privado, no listado, público); si es público pasa las comprobaciones de moderación.
4. Para un curso: lo ordena en unidades y lo **publica**.

## F-06 — Explorar y clonar contenido
1. Busca en el repositorio por idioma, nivel, tema o popularidad.
2. Consulta la ficha (vista previa, autor, valoraciones, clones).
3. Lo **clona**: copia propia, editable e independiente, con SRS desde cero.

## F-07 — Consulta de progreso
El usuario abre los **dashboards** ([dashboards](../03-modulos/dashboards.md)) y decide en qué centrarse. Puede entrar a *Mi perfil → Mis cursos* para ver cada curso y su progreso.

## F-08 — Cambiar ajustes de interfaz
El usuario abre *Ajustes* y cambia el tema **claro/oscuro**; se aplica de inmediato y se recuerda ([ajustes-y-tema](../04-interfaz/ajustes-y-tema.md)).

## F-10 — Problema del día
1. Desde la tarjeta de Inicio o el menú, el usuario empieza el reto (~3 minutos, p. ej. «Ordena la frase correcta»).
2. Al terminar, recibe +15 XP extra; solo una vez al día ([GAM-R08](../03-modulos/gamificacion.md)).

## F-09 — Moderación (Administrador)
Recibe reportes, revisa el contenido y lo mantiene, oculta o retira. Los mazos retirados desaparecen del repositorio; las copias ya clonadas permanecen.
