# AGENTS.md

## C# coding style

Before writing, editing or reviewing handwritten C#, including tests, read
and follow [Matinee's C# coding style](docs/coding-style.md). It takes
precedence over generic style preferences. Apply the root
[.editorconfig](.editorconfig) and any directory-specific overrides.

- Use four spaces, Allman braces, file-scoped namespaces and grouped imports
  with `System` first. Prefer explicit local types and target-typed `new`.
- Put each wrapped parameter or argument on its own line. Keep `(` with the
  name and `)` with the last item.
- Count supplied arguments separately for each method and constructor call.
  Keep short calls compact. For three or more arguments, name each one and
  put it on its own line. Follow the exceptions in section 7.5.
- Give tests underscore-separated behavioral names and label each nonempty
  Arrange, Act and Assert section with a comment.

Keep formatting separate from refactoring. Preserve behavior and public
contracts, and skip generated files. Before finishing, check the changed
code against the review checklist in section 18, including rules the
formatter cannot enforce.

## Commit conventions

- Follow [Conventional Commits](https://www.conventionalcommits.org/) using
  `<type>(<scope>): <summary>` or `<type>: <summary>` when omitting the scope.
  Use `feat`, `fix`, `refactor`, `perf`, `test`, `docs`, `build`, `ci`, or `chore`.
- Write the title in lowercase and use the imperative mood. Keep it to 72
  characters or fewer and omit the trailing period.
- Always include a body after a blank line. Explain what changed and why.
  Wrap lines at 72 characters and use bullet points for multiple changes.
- Never add `Co-Authored-By` trailers or any other AI attribution to commit
  messages.
