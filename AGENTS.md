# Agent guidelines

## Decisions

Never take a decision automatically. Clarify it with the user first.

- When the task, this file or the code does not settle a choice, stop and ask before acting on it. Do not pick a default and report it afterwards.
- This covers, among others: tools and test runners, packages and versions, build, analyzer and editor settings, file and folder layout, branches and commits, and how to read an unclear requirement.
- Present the options you see with their trade-offs, and say which one you recommend.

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

## Pull requests

Every pull request has a detailed title and description, and labels when they help.

**Title**
- Says specifically what the pull request changes, in the Conventional Commits form of a commit title.

**Description**
- Explains what changed and why, how it was verified, and anything left for the reviewer, such as manual steps, follow-ups or risks.
- Uses headings and `-` bullets.

**Labels**
- Add the repository's existing labels that describe the change. Ask before creating a new label.

The no-attribution rule under Commit messages applies to pull requests too.
