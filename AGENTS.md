# AGENTS.md

Guía para agentes de IA y colaboradores que trabajen en este repositorio.

## Contexto

Polyglot Arena: plataforma web gamificada de aprendizaje de idiomas (frontend Next.js + TypeScript + Tailwind en `/web`; API ASP.NET Core en `/api`; EF Core y SQL Server previstos; referencias visuales en `/design`). La referencia funcional y arquitectónica está en [`docs/`](./docs/README.md) (empieza por su índice); [`SPECS.md`](./SPECS.md) es solo un resumen. Consulta la documentación antes de proponer cambios y mantenla actualizada (documento afectado, índice y [registro de decisiones](./docs/07-decisiones/decisiones.md)) si cambian las decisiones. No uses los términos prohibidos del [glosario](./docs/01-dominio/glosario.md).

## Idioma

- La documentación, los comentarios y los mensajes de commit se escriben **en español**.

## Convención de commits

Se usa [Conventional Commits](https://www.conventionalcommits.org/es/v1.0.0/) con la descripción **en español**.

Formato:

```
<tipo>(<ámbito opcional>): <descripción en español>

[cuerpo opcional]

[pie opcional]
```

- **Tipos:** `feat`, `fix`, `docs`, `style`, `refactor`, `perf`, `test`, `build`, `ci`, `chore`, `revert`.
- La descripción va en minúscula, en modo imperativo o infinitivo coherente (p. ej. «añade», «corrige»), sin punto final y con un máximo aproximado de 72 caracteres.
- Los cambios incompatibles se marcan con `!` tras el tipo/ámbito y un pie `BREAKING CHANGE:`.
- Un commit = un cambio lógico.

Ejemplos:

```
docs: añade especificaciones iniciales del proyecto
feat(srs): implementa cálculo de próxima fecha de repaso
fix(api): corrige validación de visibilidad de mazos
```

## Flujo de trabajo

### Ramas

- Se trabaja **siempre en ramas**; nunca se commitea directamente en `main`.
- Antes de crear una rama nueva, se **actualiza `main`** desde el remoto (`git checkout main && git pull`).
- Los nombres de rama siguen el tipo del cambio, p. ej. `feat/mapa-lecciones`, `fix/validacion-mazos`, `docs/actualiza-specs`.

### Pull Requests

- Los cambios llegan a `main` mediante **Pull Request** al remoto.
- El **título** de la PR sigue Conventional Commits en español (p. ej. `feat(srs): implementa cálculo de repaso`).
- La PR incluye una **descripción** que explique qué cambia, por qué y cómo se ha probado o verificado.

### Publicación

- No se hace `push` ni se abre una PR sin confirmación explícita del autor.
- No se commitean secretos ni archivos de configuración local.
