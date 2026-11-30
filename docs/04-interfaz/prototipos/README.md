---
id: prototipos
titulo: Prototipos HTML de alto nivel
estado: borrador
depende_de: [pantallas, sistema-de-diseno]
---

# Prototipos HTML

**Son la fuente de verdad de la interfaz** ([D-11](../../07-decisiones/decisiones.md)): si un documento contradice a un prototipo, manda el prototipo y el documento debe corregirse.

> **Nota de integración:** los archivos HTML se suben en una rama aparte. Los enlaces de esta documentación apuntan a las rutas definitivas de abajo y funcionarán al fusionar todas las ramas. **Los nombres de archivo no deben cambiar** sin actualizar los enlaces (búsqueda: `prototipos/`).

## Archivos esperados (esta carpeta)

| Archivo | Pantalla | Tema | Tamaño | Documentado en |
|---|---|---|---|---|
| [`inicio-claro.html`](./inicio-claro.html) | Inicio (ruta de aprendizaje) | Claro | Escritorio | [pantallas](../pantallas.md#pantalla-inicio-ruta-de-aprendizaje--prototipada) |
| [`inicio-oscuro.html`](./inicio-oscuro.html) | Inicio (ruta de aprendizaje) | Oscuro | Escritorio | [pantallas](../pantallas.md#pantalla-inicio-ruta-de-aprendizaje--prototipada) |
| [`inicio-mobile-claro.html`](./inicio-mobile-claro.html) | Inicio | Claro | Móvil (máx. 430 px) | [pantallas](../pantallas.md#pantalla-inicio-ruta-de-aprendizaje--prototipada) |
| [`inicio-mobile-oscuro.html`](./inicio-mobile-oscuro.html) | Inicio | Oscuro | Móvil (máx. 430 px) | [pantallas](../pantallas.md#pantalla-inicio-ruta-de-aprendizaje--prototipada) |
| [`moodboard-claro.html`](./moodboard-claro.html) | Sistema de diseño | Claro | Escritorio | [sistema-de-diseno](../sistema-de-diseno.md) |
| [`moodboard-oscuro.html`](./moodboard-oscuro.html) | Sistema de diseño | Oscuro | Escritorio | [sistema-de-diseno](../sistema-de-diseno.md) |

## Reglas
- **PRO-R01** Cada pantalla prototipada existe en claro y oscuro con **los mismos tokens** de [sistema-de-diseno](../sistema-de-diseno.md); solo cambian los valores.
- **PRO-R02** Cada HTML es autocontenido (CSS y JS en línea; solo fuentes externas). Es referencia visual y de comportamiento, **no** código del cliente Blazor.
- **PRO-R03** Al añadir un prototipo: añadir su fila aquí, enlazarlo desde [pantallas](../pantallas.md) y actualizar los documentos afectados.
- **PRO-R04** Al implementar una pantalla, leer el HTML y las reglas `UI-R` correspondientes.

## Cómo leer un prototipo (agentes)
Los prototipos tienen el CSS en un único bloque `<style>` con los tokens en `:root`. Para ver el contenido sin ruido, lee el `<body>`; los iconos son SVG en línea decorativos (`aria-hidden`).
