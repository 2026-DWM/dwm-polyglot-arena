---
id: arq-maui
titulo: Reutilización futura en .NET MAUI (obsoleto)
estado: obsoleto
depende_de: [arq-presentacion]
---

# Reutilización en MAUI — obsoleto

Esta página describía pautas para una app híbrida MAUI Blazor. **Ya no aplica**: el frontend es Next.js ([D-16](../07-decisiones/decisiones.md)). Se conserva solo para trazabilidad; las reglas `MAU-R01`–`MAU-R07` quedan retiradas.

Lo que sigue siendo válido como principio:
- El acceso a la API está en una capa propia (`web/src/lib/api`), sustituible por el cliente generado desde el OpenAPI.
- Sin lógica de negocio en la interfaz: los clientes son finos.
- Diseño responsive y táctil desde el inicio.

Una app móvil futura queda **pendiente de decisión** ([P-23](../07-decisiones/pendientes.md)).
