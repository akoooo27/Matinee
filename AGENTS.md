# Agent guidelines

## Commit messages

Follow [Conventional Commits](https://www.conventionalcommits.org/en/v1.0.0/). Every commit has a title and a description.

```
<type>(<optional scope>): <title>

<description>
```

**Title**
- Types: `feat` (new capability), `fix` (bug fix), `refactor`, `perf`, `test`, `docs`, `build` (packages, SDK, tooling), `ci`, `chore`.
- Imperative mood, lowercase after the colon, no trailing period, at most 72 characters.
- Optional scope names the area touched, e.g. `feat(service-defaults): ...`.
- Breaking changes: add `!` after the type/scope (`feat!: ...`) and a `BREAKING CHANGE:` footer.

**Description**
- Separate from the title by one blank line; wrap lines at 72 characters.
- Explain what changed and why, not how; use `-` bullets for multiple points.

**Example**

```
feat(service-defaults): add EF Core and Npgsql telemetry

- Trace EF Core commands and Npgsql queries in every service.
- Export Npgsql metrics alongside the runtime metrics.
```

**No attribution trailers**
- Never add `Co-Authored-By:` (or any other AI/tool attribution) to commit messages or pull request descriptions.

One logical change per commit. Never commit secrets or local-only files such as `.claude/settings.local.json`.
