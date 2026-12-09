# OutputGuard Architecture

DataFenceComponents Copyright (c) 2026 All rights reserved.

## Design

- Deterministic and rule-based. No model, database or network code in evaluation.
- Independent of other DataFence components.
- Options are validated and copied when the guard is created, so later changes to the options object have no effect. One
- Fail closed: a scan timeout, an internal error, a policy timeout or exception, or a malformed JSON response returns `Decision.Blocked`.
- Regular expressions use non-backtracking matching with a timeout.

## Text pipeline

| Stage | Work |
|---|---|
| 1 Bounds | Size limits, control characters, invisible and invalid Unicode, NFKC normalization. |
| 2 Prompt leak | Canary tokens (including normalized variants) and copied system prompt text, matched on hashed word n-grams. |
| 3 Exfiltration | Dangerous schemes, active tags and handlers, Markdown and bare links against the host allowlist, URL payload size and encoding. |
| 4 Personal data and secrets | SSN and card checks (card numbers pass a Luhn check), optional email, phone and date of birth, provider keys, bearer tokens, JWTs, connection strings, private keys. |
| 5 Policy | Your callback, run with a timeout, on the sanitized text. |
| 6 Audit | One event per finding and one decision event. No matched text. |

Edits are applied from the start of the text. After editing, the result is scanned again so that no half-rewritten link or pattern remains.

## JSON pipeline

Envelope handling, strict parse with duplicate-key detection, recursive sanitizing of every property name and string value using stages 1 to 4, schema checks, policy on the sanitized JSON, then deserialization. See [API.md](API.md).

## Result privacy

Findings carry the rule code, stage, severity, offsets, JSON Pointer, a masked preview and a SHA-256 hash.

## Threading

Evaluation holds no shared mutable state. A custom policy runs on a pool thread so its timeout can be enforced.

## Users and audit sink

OutputGuard holds no user store. The user comes from the application through `OutputContext.UserId`, or from a ClaimsPrincipal through `OutputContext.FromPrincipal`. Audit events carry a hash of the user id. The optional `TamperEvidentFileAuditLog` is an `IAuditLog` that chains each event to the previous one with SHA-256, optionally encrypting each line. It detects edited or deleted lines. It is tamper-evident, not immutable or tamper-proof.
