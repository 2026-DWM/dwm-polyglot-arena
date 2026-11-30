---
id: arq-presentacion
titulo: Capa de presentación (Blazor + Blazorise)
estado: borrador
depende_de: [arq-general, pantallas]
---

# Capa de presentación

## Responsabilidades
- Renderizar la interfaz y gestionar la interacción.
- Consumir la API REST; nunca la base de datos.
- Mantener estado de UI transitorio (sesión en curso, filtros, **tema**).
- Dar retroalimentación inmediata (animaciones de XP, notificaciones de medallas).

## Organización
- **Páginas:** ver [pantallas](../04-interfaz/pantallas.md).
- **Componentes reutilizables:** tarjeta de estudio, barra de XP, indicador de racha, nodo del mapa, medalla, lienzo de trazos, selector de dificultad, tarjeta de curso, ficha de mazo, selector de tema, tablas y gráficos.
- **Blazorise + Bootstrap:** formularios, modales, tablas, navegación, responsive; un único tema configurable en claro/oscuro ([ajustes-y-tema](../04-interfaz/ajustes-y-tema.md)).

## JS Interop (aislado)
Solo para capacidades del navegador sin equivalente en .NET: **síntesis de voz** y **lienzo de dibujo** (y, si hace falta, detección de preferencia de tema). Se encapsulan tras interfaces de servicio («servicio de voz», «servicio de lienzo»).

## Reglas
- **PRE-R01** La UI no construye peticiones HTTP: usa el cliente tipado ([reutilizacion-maui](./reutilizacion-maui.md)).
- **PRE-R02** Los componentes soportan RTL ([IDI-R04](../01-dominio/idiomas.md)).
