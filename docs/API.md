# OutputGuard API

DataFenceComponents Copyright (c) 2026 All rights reserved.

Namespace `DataFence.OutputGuard`. Dependency injection helpers live in `DataFence.OutputGuard.DependencyInjection`.

## OutputGuard

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
ArgumentNullException |
| Evaluate | string output, OutputContext? context = null | OutputEvaluationResult | ArgumentNullException | Evaluates plain text. A custom policy runs on a pool thread so its timeout can be enforced. |
| EvaluateAsync | string output, OutputContext? context = null, CancellationToken cancellationToken = default | Task&lt;OutputEvaluationResult&gt; | ArgumentNullException, OperationCanceledException | Evaluates plain text. The token is checked between stages. |
| EvaluateJson&lt;T&gt; | string rawJson, OutputContext? context = null | OutputEvaluationResult&lt;T&gt; | ArgumentNullException | Evaluates a JSON response and deserializes it to T with reflection. |
| EvaluateJson&lt;T&gt; | string rawJson, JsonTypeInfo&lt;T&gt; typeInfo, OutputContext? context = null | OutputEvaluationResult&lt;T&gt; | ArgumentNullException | Same, with source-generated type info (trimming and AOT safe). |
| EvaluateJsonAsync&lt;T&gt; | string rawJson, OutputContext? context = null, CancellationToken cancellationToken = default | Task&lt;OutputEvaluationResult&lt;T&gt;&gt; | ArgumentNullException, OperationCanceledException | Asynchronous version. |
| EvaluateJsonAsync&lt;T&gt; | string rawJson, JsonTypeInfo&lt;T&gt; typeInfo, OutputContext? context = null, CancellationToken cancellationToken = default | Task&lt;OutputEvaluationResult&lt;T&gt;&gt; | ArgumentNullException, OperationCanceledException | Asynchronous version with type info. |

| Property | Type | Default | Description |
|---|---|---|---|
| Options | OutputGuardOptions | The options passed in | The settings in use. |

## JSON behavior

1. The raw text goes through the bounds stage.
2. The text is trimmed and at most one code fence (json or none) is removed. The remainder must start with `{` or `[` (OUT013).
3. The JSON is parsed strictly: no comments, no trailing commas, depth limited by MaxJsonDepth. Duplicate property names are rejected (OUT014).
4. Every property name and string value is decoded and checked by the text stages. Redactions are written back. Findings carry a JSON Pointer.
5. Schema rules run (OUT015): required, range, string length, collection size, allowed values, unknown properties.
6. The optional policy runs on the sanitized JSON.
7. The sanitized JSON is deserialized. `Value` is null when blocked.

## OutputGuardOptionsBuilder

Create with `OutputGuardOptions.CreateBuilder()`, finish with `Build()` (throws ArgumentException when invalid). `OutputGuardOptions.Default` has every default.

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| WithMaxLength | int maxChars, int maxBytes | OutputGuardOptionsBuilder | | Size limit (OUT001). |
| ControlCharacters | StripOrBlock behavior | OutputGuardOptionsBuilder | | Control characters (OUT002). |
| UnicodeNormalization | NormalizeOrBlock behavior | OutputGuardOptionsBuilder | | Unicode normalization (OUT003). |
| AddCanaryToken | string token | OutputGuardOptionsBuilder | ArgumentException | A token that must never appear in an answer (OUT004). |
| WithSystemPrompt | string systemPrompt, int ngramSize = 8, int minLeakSpanWords = 12, int minSystemPromptLength = 200 | OutputGuardOptionsBuilder | ArgumentException | Detects copied system prompt text (OUT005). Only hashes are kept. |
| AllowHosts | params string[] hosts | OutputGuardOptionsBuilder | ArgumentException | Hosts links may point to. |
| AllowSubdomains | bool allow = true | OutputGuardOptionsBuilder | | Also allow subdomains of allowed hosts. |
| AllowRelativeLinks | bool allow = true | OutputGuardOptionsBuilder | | Allow relative links. |
| AllowMailto | bool allow = false | OutputGuardOptionsBuilder | | Allow mailto links. Allowed by default; the parameter default only applies when you call the method without an argument. |
| AllowHtml | bool allow = false | OutputGuardOptionsBuilder | | Skip the active-content scan (OUT006) entirely. Use only for trusted output. |
| ActiveContent | StripOrBlock behavior | OutputGuardOptionsBuilder | | Scripts, frames, event handlers (OUT006). |
| Links | StripOrBlock behavior | OutputGuardOptionsBuilder | | Links to hosts that are not allowed (OUT007). |
| UrlPayloadLimits | int maxQueryChars = 256, int minEncodedPayloadChars = 32, StripOrBlockOrOff behavior = Strip | OutputGuardOptionsBuilder | | Long or encoded URL data (OUT008). |
| Pii | PiiCategory categories, RedactOrBlockOrOff behavior | OutputGuardOptionsBuilder | | Personal data (OUT009). |
| Secrets | RedactOrBlock behavior | OutputGuardOptionsBuilder | | Keys, tokens, connection strings, private keys (OUT010). |
| BearerTokens | RedactOrBlockOrOff behavior | OutputGuardOptionsBuilder | | Bearer tokens. |
| WithMask | Func&lt;string, string&gt; maskFactory | OutputGuardOptionsBuilder | | Custom mask text. |
| MaskStyle | MaskStyle style | OutputGuardOptionsBuilder | | Mask format. |
| SsnShowLastFour | bool show = true | OutputGuardOptionsBuilder | | Keep the last four digits of an SSN. |
| WithPolicy | Func&lt;OutputContext, PolicyDecision&gt; policy | OutputGuardOptionsBuilder | | Your own rule (OUT011). |
| WithPolicyAsync | Func&lt;OutputContext, CancellationToken, Task&lt;PolicyDecision&gt;&gt; policy | OutputGuardOptionsBuilder | | Asynchronous policy. |
| WithPolicyTimeout | TimeSpan timeout | OutputGuardOptionsBuilder | | Policy time limit. A timeout blocks (OUT012). |
| MaxJsonDepth | int depth | OutputGuardOptionsBuilder | | Nesting limit. |
| RejectUnknownProperties | bool reject = true | OutputGuardOptionsBuilder | | Block properties the target type does not have (OUT015). |
| StringLengthUnit | StringLengthUnit unit | OutputGuardOptionsBuilder | | UTF-16 code units or text elements for length rules. |
| WithSchema&lt;T&gt; | Action&lt;JsonSchemaRules&lt;T&gt;&gt; configure | OutputGuardOptionsBuilder | ArgumentNullException | Fluent rules for top-level properties of T. |
| WithJsonSerializerOptions | JsonSerializerOptions options | OutputGuardOptionsBuilder | ArgumentNullException | Options for deserialization. Cloned and made read-only. |
| WithAuditLog | IOutputAuditLog log | OutputGuardOptionsBuilder | ArgumentNullException | Audit destination. |
| OnAuditError | Action&lt;Exception&gt; handler | OutputGuardOptionsBuilder | | Called when the audit log throws. Evaluation continues. |
| WithRegexTimeout | TimeSpan timeout | OutputGuardOptionsBuilder | | Per-scan time limit. A timeout blocks (OUT016). |

## JsonSchemaRules&lt;T&gt;

| Method | Parameters | Return Type | Description |
|---|---|---|---|
| Required | Expression&lt;Func&lt;T, TProp&gt;&gt; property | JsonSchemaRules&lt;T&gt; | Must be present and not null. |
| Range | property, double min, double max | JsonSchemaRules&lt;T&gt; | Numeric range. |
| StringLength | property, int min, int max | JsonSchemaRules&lt;T&gt; | String length. |
| CollectionSize | property, int min, int max | JsonSchemaRules&lt;T&gt; | Item count. |
| AllowedValues | property, params TProp[] values | JsonSchemaRules&lt;T&gt; | Value must be one of the list. |

The attributes `OutputRange`, `OutputStringLength` and `OutputCollectionSize` give the same checks on properties. They apply to the reflection overloads only.

## Results

| Property | Type | Description |
|---|---|---|
| Decision | Decision | Pass, Redacted or Blocked. |
| IsAllowed | bool | True when not Blocked. |
| SanitizedText | string? | Null when blocked. |
| Findings | IReadOnlyList&lt;OutputFinding&gt; | One entry per match. |
| RuleCodes | IReadOnlyList&lt;string&gt; | Distinct codes, in order. |
| PolicyModified | bool | True when the policy replaced text. |
| CorrelationId | string | Taken from the context or generated. |
| Elapsed | TimeSpan | Evaluation time. |
| Value (generic result) | T? | Null whenever blocked. |

| OutputFinding property | Type | Description |
|---|---|---|
| RuleCode, Stage, Severity, Message, Action | | What was found and what was done. |
| Offset, Length | int | Position in the normalized text, or -1. |
| JsonPointer | string? | Location of the string value (JSON only). |
| MaskedPreview | string? | Partial preview, never the full value. |
| MatchSha256 | string? | SHA-256 of the match. |

## Audit

Implement `IOutputAuditLog` (`Write`, `WriteAsync`) or use `DelegateOutputAuditLog`. Events carry a hashed user id, rule code, stage, offsets, JSON Pointer, match hash, input length and input hash. Never the text.

## Dependency injection

| Method | Parameters | Return Type | Description |
|---|---|---|---|
| AddOutputGuard | this IServiceCollection services | IServiceCollection | Registers one OutputGuard and OutputGuardOptions as singletons. A registered IOutputAuditLog is used. |
| AddOutputGuard | this IServiceCollection services, Action&lt;OutputGuardOptionsBuilder&gt;? configure | IServiceCollection | Same, and runs configure once when the options are first requested. |
