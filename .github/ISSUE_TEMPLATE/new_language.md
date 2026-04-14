---
name: Add a language
about: Propose a new language implementation
title: "[lang] Add <language>"
labels: enhancement, language
---

**Language**

Name + version target (e.g. Kotlin 2.0, Swift 6, Elixir 1.17).

**Why this language**

One or two lines on who writes Solana tooling in it.

**Proposed client library**

Which gRPC client will you use? Any proto codegen quirks?

**Which task folder will you start with**

Pick one task (e.g. `system/<lang>/blocks_confirmed/`) for the first PR. Additional tasks can follow separately.

**Commitment**

- [ ] I'll implement the first task and test it live against the NoLimitNodes service
- [ ] I'll write the task README in the style of sibling languages
- [ ] I understand the structure must match: `<program>/<lang>/<task>/{source, manifest, README.md}`
