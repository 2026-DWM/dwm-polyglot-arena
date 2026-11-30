---
id: ajustes-tema
titulo: Ajustes y tema claro/oscuro
estado: borrador
depende_de: [pantallas, sistema-de-diseno]
---

# Ajustes de interfaz

Temas en los prototipos: [Inicio claro](./prototipos/inicio-claro.html) / [oscuro](./prototipos/inicio-oscuro.html) y [moodboard claro](./prototipos/moodboard-claro.html) / [oscuro](./prototipos/moodboard-oscuro.html). Valores de los tokens: [sistema-de-diseno](./sistema-de-diseno.md). La pantalla *Ajustes* no tiene prototipo; los tres interruptores salen del moodboard (qué hace el *Modo concentración*: [P-19](../07-decisiones/pendientes.md)).

## Ajustes disponibles
| Ajuste | Valores | Por defecto |
|---|---|---|
| Tema | Claro · Oscuro | Preferencia del sistema, si existe; si no, Claro |
| Recordatorio diario | Activado · Desactivado | Activado |
| Efectos de sonido | Activado · Desactivado | Desactivado |
| Modo concentración | Activado · Desactivado | Activado |
| Idioma de la interfaz | Español (preparado para más) | Español |
| Meta diaria | Configurable | Valor del sistema |
| Zona horaria | Lista | Detectada del navegador |

## Reglas
- **TEM-R01** Existen dos temas: **claro** y **oscuro**, definidos como un único conjunto de variables de diseño (tokens, `:root`); cada tema solo redefine sus valores ([DIS-R01](./sistema-de-diseno.md)).
- **TEM-R02** El cambio se aplica al instante, sin recargar.
- **TEM-R03** La elección se guarda en el perfil del usuario con sesión; el visitante la conserva en el navegador.
- **TEM-R04** Los contrastes cumplen requisitos de accesibilidad en ambos temas ([requisitos-no-funcionales](../06-calidad/requisitos-no-funcionales.md)).
- **TEM-R05** Los componentes compartidos (gráficos, lienzo, medallas) leen los tokens del tema; no usan colores fijos.
- **TEM-R06** El tema se define en la biblioteca de UI compartida para poder reutilizarlo en MAUI ([reutilizacion-maui](../05-arquitectura/reutilizacion-maui.md)).
