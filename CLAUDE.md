# CLAUDE.md

## Commits

Follow [Conventional Commits](https://www.conventionalcommits.org): `type(scope): subject`

- **Types:** `feat`, `fix`, `refactor`, `perf`, `test`, `docs`, `build`, `ci`, `chore`
- **Scope:** the area touched, e.g. `apphost`, `api`, `db`, `auth`; omit it when the change is repo-wide
- **Subject:** imperative mood, lowercase, no trailing period, at most 72 characters,
  e.g. `feat(db): add showtime seat reservation table`
- **Body:** separated from the subject by a blank line, wrapped at 72 characters;
  explain what changed and why, not how. Omit it for trivial changes.
- **Breaking changes:** add `!` after the scope (`feat(api)!: ...`) and a `BREAKING CHANGE:` footer
- One logical change per commit
- No `Co-Authored-By` or other AI attribution trailers
