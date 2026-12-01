---
id: mod-gamificacion
titulo: Módulo Gamificación y progresión
estado: borrador
depende_de: [cursos-niveles, mod-flashcards, mod-actividades, mod-examenes]
---

# Gamificación y progresión

> Fuente de verdad: [prototipos HTML](../04-interfaz/prototipos/README.md). Barra lateral: *Ranking* y *Tienda* (*Logros* vive dentro de Mi perfil); cabecera: racha y créditos; panel derecho: *Meta diaria* y *Problema del día*.

## Ruta de aprendizaje (mapa)
Camino de nodos en zigzag dentro de una unidad ([cursos-y-niveles](../01-dominio/cursos-y-niveles.md)). Estados: *completado*, *activo*, *bloqueado*, *hito*.
- **GAM-R01** El primer nodo de la Unidad 1 está activo.
- **GAM-R02** Un nodo se desbloquea al completar el anterior.
- **GAM-R03** El paso de una unidad a la siguiente exige superar su [examen de unidad](./examenes.md).

## XP y meta diaria
- **GAM-R04** XP por: repasar tarjetas, completar lecciones, ganar actividades, aprobar exámenes y resolver el Problema del día.
- **GAM-R05** **Meta diaria en XP** (p. ej. 50 XP): se muestra como anillo con «30 de 50 XP» y el texto «Te faltan 20 XP». La meta es configurable ([ajustes-y-tema](../04-interfaz/ajustes-y-tema.md)).
- **GAM-R06** Rendimientos decrecientes contra el «farmeo».
- **GAM-R07** El nivel de jugador deriva de la XP total ([P-12](../07-decisiones/pendientes.md) sobre si se muestra).

## Problema del día
- **GAM-R08** Un reto corto diario (p. ej. «Ordena la frase correcta», ~3 minutos) que concede **XP extra** (+15 XP). Es una [actividad](./actividades.md) especial, una vez al día.

## Rachas
- **GAM-R09** Días consecutivos con actividad mínima; se muestra en cabecera como «12 días».
- **GAM-R10** Se pierde si se salta un día; «congelación» opcional.
- **GAM-R11** Los días se calculan con la zona horaria del usuario.

## Créditos y tienda
- **GAM-R12** Los **créditos** son la moneda virtual del usuario (cabecera: píldora rosa con icono de tarjeta de crédito, «1.240»; estadística «créditos acumulados»). Se gastan en la **Tienda**. **XP y créditos no se mezclan** en datos ni interfaz.
- **GAM-R13** Qué da créditos y qué se vende en la tienda **no está definido** ([P-13](../07-decisiones/pendientes.md)). La monetización con dinero real sigue fuera de alcance.

## Ranking
- **GAM-R14** Pantalla *Ranking* con clasificación de usuarios. Métrica, ámbito y privacidad: [P-14](../07-decisiones/pendientes.md).

## Logros (medallas)
- **GAM-R15** Sección *Logros* dentro de *Mi perfil* con el catálogo de medallas, definido como datos (nombre, descripción, condición, icono); ej.: *primera lección*, *racha de 7 días*, *100 palabras dominadas*, *examen perfecto*.
- **GAM-R16** **Sin jerarquía de metales**: cada medalla es única ([D-02](../07-decisiones/decisiones.md)).
- **GAM-R17** Se conceden automáticamente, se notifican y guardan fecha.

## Estadísticas de resumen (tarjetas)
Racha en días · créditos acumulados · lecciones completadas · precisión media. ([dashboards](./dashboards.md))

## Conexiones
Consume eventos de Flashcards, Actividades, Exámenes y Contenido; produce datos para [Dashboards](./dashboards.md) y el perfil.
