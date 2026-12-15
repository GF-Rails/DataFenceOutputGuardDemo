# DataFence OutputGuard Architecture

Copyright (c) 2026 DataFence. All rights reserved.

## Design

- OutputGuard is a deterministic, rule-based, in-process library for inspecting a raw model response before it is shown or parsed.
- Evaluation uses no model, database or network code. License activation is outside evaluation and this component is always licensed.
- All public types live in `DataFence.OutputGuard`; DI registration helpers live in `DataFence.OutputGuard.DependencyInjection`.
- `OutputGuard` is independent of the RagGuard, Guardrails and AgentShield components.
- `OutputGuardOptions` are validated and copied into an internal guard copy at construction. Later changes to the source options object have no effect.
- `OutputGuard` is safe for concurrent evaluation and stores no per-request mutable state.
- Internal evaluation failures, regex timeouts, policy failures and cancellation where applicable fail closed with `Decision.Blocked`.

## Projects

| Project | Responsibility |
|---|---|
| `DataFence.OutputGuard` | Core guard, stages, JSON handling, models, options, auditing and licensing. |
| `DependencyInjection` | The `AddOutputGuard` Microsoft.Extensions.DependencyInjection registrations. |
| `Tests` | Unit and integration coverage. |
| `Demo` | Console examples. |

## Text pipeline

| Stage | Work |
|---|---|
| 1 Bounds | Character and UTF-8 byte limits, disallowed control characters, invisible or invalid Unicode and NFKC normalization. |
| 2 Prompt leak | Canary tokens and copied system prompt n-grams. Prompt text is not retained after hashes are prepared. |
| 3 Exfiltration | Dangerous schemes and active content, links against the allowed-host list, relative and mailto rules, and suspicious URL payloads. |
| 4 Personal data and secrets | SSN and Luhn-valid card checks, optional email, phone and date-of-birth checks, and provider, bearer, JWT, connection-string and private-key formats. |
| 5 Policy | Optional synchronous or asynchronous application callback, evaluated against sanitized text with a timeout. |
| 6 Audit | One finding event per finding and one final decision event. Raw and matched text is not included. |

Text edits are applied in a text-order pass. The result is rescanned so a later edit cannot leave a half-rewritten link or known pattern behind.

## JSON pipeline

JSON evaluation first applies bounds, then validates the optional code-fence envelope and strict JSON parse. Duplicate property names are rejected. Every object name and string value is recursively passed through the text stages, with JSON Pointers attached to findings. Schema attributes or `AddSchema<T>` rules are checked, an optional policy runs on the sanitized JSON, and deserialization occurs only when the final response is allowed.

Unknown properties can optionally be rejected using reflection or supplied `JsonTypeInfo<T>` metadata. The reflection path uses the options' `JsonSerializerOptions`; the supplied type-info path supports trimming and AOT scenarios.

## Policy execution

The synchronous policy runs on a pool thread and is bounded by `PolicyTimeout`. The asynchronous policy is linked to the caller's cancellation token and the policy timeout. Timeout, exception or null results block the response with `OUT012`. A replacement from `PolicyDecision.Redact` is applied after the earlier stages and is not rescanned by those stages.

## Results and privacy

`OutputEvaluationResult` contains the overall decision, sanitized text, findings, rule codes and elapsed time. JSON results additionally contain the deserialized value. Blocked responses have no sanitized text or deserialized value.

Findings and audit events never carry matched text or the raw response. They carry rule codes, offsets, JSON Pointers, a masked preview and a SHA-256 hash where applicable. Audit decision events include the response length and response SHA-256.

## Auditing

The default sink is `NullAuditLog`. A custom `IAuditLog` receives finding and decision events. Its exceptions are reported through `AuditErrorHandler` and never change the evaluation decision.

`AuditLog` writes thread-safe JSON-lines entries. It can continue an existing append log, replace a file in create mode, chain hashes in tamper-evident mode and encrypt lines with a 32-byte AES-GCM key. Tamper-evident mode detects edited, deleted or reordered lines, but is not immutable or tamper-proof.

## Users

OutputGuard has no user store. `OutputContext` carries caller details supplied by the application. `OutputContext.FromPrincipal` derives `UserId` from the name identifier or name claim. `DataFenceUser` creates a `ClaimsPrincipal` for applications whose own user identity is not already one of those types.

Audit caller IDs are hashed by default: HMAC-SHA256 with `AuditCallerIdKey` when a key is configured, or plain SHA-256 otherwise. Raw mode is optional.

## Dependency injection

`AddOutputGuard` registers a singleton `OutputGuard` and singleton `OutputGuardOptions`. A registered `IAuditLog` is copied into the default options. The optional configure action runs once when `OutputGuardOptions` is first resolved; changing configuration after the container is built does not change the existing guard's copied options.

## Licensing

OutputGuard is a free component. `DataFenceLicense.Status` is always `Licensed`, activation and deactivation are no-ops, and evaluation has no license network call.

See [API.md](API.md) for public signatures and defaults.
