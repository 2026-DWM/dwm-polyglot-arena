---
id: arq-maui
titulo: Reutilización futura en .NET MAUI
estado: borrador
depende_de: [arq-presentacion]
---

# Diseño para MAUI Blazor Hybrid

1. **MAU-R01** Los componentes Razor viven en una librería de clases independiente del anfitrión web.
2. **MAU-R02** Lo específico de plataforma (voz, lienzo, almacenamiento local, notificaciones, preferencia de tema) se accede mediante **interfaces**; cada anfitrión aporta su implementación.
3. **MAU-R03** El acceso a la API está en un cliente tipado compartido.
4. **MAU-R04** Los DTO y enumeraciones viven en una librería común (API y clientes).
5. **MAU-R05** Diseño responsive y táctil desde el inicio.
6. **MAU-R06** Sin lógica de negocio en la UI: los clientes son finos.
7. **MAU-R07** El tema claro/oscuro vive en la librería de UI ([TEM-R06](../04-interfaz/ajustes-y-tema.md)).
