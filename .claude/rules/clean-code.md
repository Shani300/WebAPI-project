---
paths:
  - "**/*.cs"
---
# Clean Code in C#

## Naming
- PascalCase for types, methods and properties; camelCase for locals and parameters; `_camelCase` for private fields.
- Interfaces start with `I`; async methods have no `Async` suffix, like the existing code.
- Names say what something is or does (`orderSum`, not `sum2`). No cryptic abbreviations or type prefixes.
- Classes are nouns, methods are verbs, booleans are questions (`isValid`, `hasOrders`).
- Use the same word for the same concept everywhere (don't mix `Get`/`Fetch` or `Remove`/`Delete`).
- Replace magic numbers and strings with named constants.
- Spell names correctly.

## Functions
- One method does one thing; keep it short, with few parameters.
- Use early returns instead of deep nesting; avoid boolean flag parameters.

## General
- Don't swallow exceptions; rethrow with `throw;`.
- Comment *why*, not *what*; delete commented-out code and unused `using` directives.
