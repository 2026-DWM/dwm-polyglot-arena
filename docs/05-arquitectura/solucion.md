---
id: arq-solucion
titulo: Organización conceptual de la solución
estado: borrador
depende_de: [arq-general, arq-maui]
---

# Proyectos de la solución

| Proyecto (conceptual) | Contenido |
|---|---|
| **Cliente Web** | Anfitrión Blazor: páginas, navegación, configuración. |
| **Biblioteca de UI compartida** | Componentes Razor, tema claro/oscuro, interfaces de servicios de plataforma. |
| **Contratos compartidos** | DTO y enumeraciones (incluye roles) comunes a cliente y API. |
| **API** | Controladores, servicios de negocio, seguridad. |
| **Acceso a datos** | Contexto EF Core, entidades, repositorios, migraciones, semillas. |
| **Pruebas** | Unitarias de reglas (SRS, XP, rachas, colocación, generación de contenido) e integración de la API. |
