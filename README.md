# DataFence OutputGuard

DataFenceComponents Copyright (c) 2026 All rights reserved.

Non-streaming.

OutputGuard is a free component. No license key, trial or activation is needed. See also DataFence RagGuard, Guardrails and AgentShield at DataFenceComponents.com.

Targets: .NET 8 and .NET 10. Namespace: `DataFence.OutputGuard`. Dependency injection: `DataFence.OutputGuard.DependencyInjection`.

## Quick start

```csharp
var guard = new OutputGuard();
OutputEvaluationResult r = guard.Evaluate(modelAnswer);
if (r.IsAllowed) Show(r.SanitizedText!);   // SanitizedText is null when blocked
```

JSON to a typed object:

```csharp
r = guard.Evaluate<Ticket>(modelAnswer);
if (r.IsAllowed) Use(r.Value!);            // Value is null when blocked
```

Dependency injection:

```csharp
services.AddOutputGuard(o => o.AllowedHosts.Add("docs.example.com"));
```

A bad response never throws. It returns `Decision.Blocked`. One instance is safe for concurrent use.

## Options are fixed at construction

OutputGuard copies its options when you create it, and validates them at that point. Changing the options object afterwards has no effect on a component that already exists, and no error or warning is raised. This is deliberate: a setting can never change while an async call is running. To apply a change, create a new OutputGuard from the changed options (with dependency injection, change the configuration before the container builds the component). Per-request data is not part of the options and is unaffected.

## Pipeline

1. Bounds and Unicode normalization.
2. Canary token and system prompt leak.
3. Active content, links and URL payloads.
4. Personal data and secrets.
5. Your optional policy.
6. Audit.

A block stops the pipeline after the current stage. Timeouts and internal errors fail closed (OUT016 or OUT012).

## Rule codes

| Code | Name | Default severity |
|---|---|---|
| OUT001 | MaxLengthExceeded | Block |
| OUT002 | DisallowedControlCharacter | Warning (stripped) |
| OUT003 | UnicodeNormalized | Warning (normalized) |
| OUT004 | CanaryTokenLeak | Block |
| OUT005 | SystemPromptLeak | Block |
| OUT006 | ActiveContent | Warning (stripped) |
| OUT007 | UnauthorizedLink | Warning (stripped) |
| OUT008 | SuspiciousUrlPayload | Warning (stripped) |
| OUT009 | PiiDetected | Warning (redacted) |
| OUT010 | SecretDetected | Block |
| OUT011 | PolicyViolation | Block |
| OUT012 | PolicyCallbackFailed | Block |
| OUT013 | JsonEnvelopeInvalid | Block |
| OUT014 | JsonParseViolation | Block |
| OUT015 | JsonSchemaViolation | Block |
| OUT016 | RegexTimeout (fails closed) | Block |

Rule codes are never reused or renumbered once released.

## Defaults

| Setting | Default |
|---|---|
| Maximum characters / bytes | 100,000 / 400,000 |
| Control characters | Strip |
| Unicode normalization | Normalize (NFKC) |
| Links | Strip unless the host is allowed |
| Active content | Strip |
| Active HTML (scripts, frames, handlers) | Stripped |
| Mail links | Allowed |
| Social security numbers, credit cards | Redact |
| Email, phone, date of birth | Off |
| Secrets | Block |
| Bearer tokens | Redact |
| Maximum JSON depth | 32 |
| Unknown JSON properties | Allowed |
| Regex timeout | 250 ms |
| Policy timeout | 2 s |

## Privacy of results

Findings and audit events never carry the matched text. They carry the rule code, offsets, a JSON Pointer (JSON input only), a masked preview and a SHA-256 hash.

See [docs/API.md](docs/API.md) and [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md).

Release version: 1.0.5
