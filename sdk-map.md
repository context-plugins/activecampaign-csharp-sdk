<!-- Generated file — do not edit; regenerated with the SDK. -->

# SDK map — Activecampaign (.NET)

> A generated table of contents for this SDK. Consult this map and its sub-pages to learn signatures, error types, and server/auth wiring **by lookup**. Model shapes and enum values are *not* duplicated here — the map names the file declaring each type; read the shape there. The compiler is the backstop: a wrong name fails to build.

|  |  |
| --- | --- |
| SDK display name | Activecampaign |
| Root namespace | `Activecampaign` |
| Target frameworks | `net10.0`, `netstandard2.0` (C# `LangVersion 14`, `Nullable enable`) |
| API spec version | `3` |
| Generator | APIMatic |

Staleness check: the API spec version above changes when the SDK is regenerated from a new spec. If a lookup here fails to compile, trust the compiler and re-read the source file named in the row.

All `Source` paths on this map and its sub-pages are relative to the **SDK root** — the directory holding this file — never to the page that carries them; the project file is `src/Activecampaign/Activecampaign.csproj`. Open them as-is from the SDK root, from any page; if the SDK sits under a subdirectory of a larger repo, prefix that subdirectory.

---

## Getting a client

```csharp
var httpClient = new HttpClient { Timeout = Timeout.InfiniteTimeSpan };
// TODO: configure more client options here
var options = new ActivecampaignClientOptions
{
    Sec0 = "YOUR_API_KEY",
    ApiToken = "YOUR_API_KEY",
    PartnerApiKey = "YOUR_API_KEY",
    PartnerJwtBearerAuth = "YOUR_BEARER_TOKEN",
    TokenAuth = "YOUR_API_KEY",
    Environment = ServerEnvironment.Production,
};
var client = new ActivecampaignClient(httpClient, options);
```

DI alternative (`services.AddActivecampaignClient`):

```csharp
services.AddActivecampaignClient(options =>
{
    options.Sec0 = "YOUR_API_KEY";
    options.ApiToken = "YOUR_API_KEY";
    options.PartnerApiKey = "YOUR_API_KEY";
    options.PartnerJwtBearerAuth = "YOUR_BEARER_TOKEN";
    options.TokenAuth = "YOUR_API_KEY";
    options.Environment = ServerEnvironment.Production;
    // TODO: configure more client options here
});
```

Every API group is a property on the client (e.g. `client.Ai`). Source: `src/Activecampaign/ActivecampaignClient.cs`. The only constructor is `ActivecampaignClient(HttpClient httpClient, ActivecampaignClientOptions options)`.

All `ActivecampaignClientOptions` properties (source: `src/Activecampaign/ActivecampaignClientOptions.cs`):

| Property | Type |
| --- | --- |
| `Environment` | `ServerEnvironment` |
| `Retry` | `RetryOptions` |
| `Logging` | `LoggingOptions` |
| `TimeProvider` | `TimeProvider` |
| `Server` | `ServerOptions` |
| `Timeout` | `TimeSpan` |
| `StreamReadTimeout` | `TimeSpan` |
| `Hooks` | `IReadOnlyList<SdkHook>` |
| `Sec0` | `string?` |
| `Sec0Provider` | `CredentialProvider<string>?` |
| `ApiToken` | `string?` |
| `ApiTokenProvider` | `CredentialProvider<string>?` |
| `PartnerApiKey` | `string?` |
| `PartnerApiKeyProvider` | `CredentialProvider<string>?` |
| `PartnerJwtBearerAuth` | `string?` |
| `PartnerJwtBearerAuthProvider` | `CredentialProvider<string>?` |
| `TokenAuth` | `string?` |
| `TokenAuthProvider` | `CredentialProvider<string>?` |

`ServerEnvironment` (source: `src/Activecampaign/Servers/ServerEnvironment.cs`, namespace `Activecampaign.Servers`)

`RetryOptions` members (namespace `Activecampaign.Core.Configuration` — add `using Activecampaign.Core.Configuration;`; source: `src/Activecampaign/Core/Configuration/RetryOptions.cs`; every member has a default, so set only what you change, and `RetryOptions.Disabled()` turns retries off):

| Member | Type | Default |
| --- | --- | --- |
| `StatusCodesToRetry` | `IReadOnlyList<HttpStatusCode>` | 408, 425, 429, 500, 502, 503, 504 |
| `IdempotentMethods` | `IReadOnlyList<HttpMethod>` | `GET`, `HEAD`, `PUT`, `DELETE`, `OPTIONS` |
| `MaxRetries` | `int` | 3 |
| `Delay` | `TimeSpan` | 1 s |
| `BackoffFactor` | `double` | 2 |
| `MaxJitter` | `TimeSpan` | 500 ms |

---

## Error-handling model (read once — applies to every operation)

Operations are **throw-based**. On an error status the SDK throws `ApiException<TError>` (`src/Activecampaign/Core/Exceptions/ApiException.cs`, namespace `Activecampaign.Core.Exceptions`) exposing `.Error` of type `TError` beside the `StatusCode`, `Headers` and `ContentType` of the response. There are two cases:

- **Case A — typed error.** `TError` is a generated `…Error : ApiError` class (namespace `Activecampaign.Errors`) with status-specific `TryGet…(out …)` accessors (each returns `true` when that shape is present) plus the inherited `TryGetRawError([NotNullWhen(true)] out RawError? error)` fallback, and an exhaustive `Match` pair — `Match<TResult>(Func<T, TResult> on{Arm}…, Func<RawError, TResult> otherwise)` and its `Action` twin — with one `on…` arm per accessor, in the ordinal order of their names, and a required `otherwise` that receives the `RawError` of a status the operation does not declare. The operation blocks name the exact `TryGet…` methods and the HTTP status each maps to.
- **Case B — raw error.** `TError` is `RawError` (`src/Activecampaign/Core/ErrorResponse/RawError.cs`, namespace `Activecampaign.Core.ErrorResponse`): `StatusCode: HttpStatusCode` · `ReadAsBytes(): ReadOnlyMemory<byte>` · `ReadAsString(): string` · `ReadAsJson<T>(): T?`.

⚠ Each of the three lives in its own namespace. `src/Activecampaign/Core/` holds several namespaces, so a catch block naming `ApiException<T>`, a typed `{Operation}Error` and `RawError` together needs a `using` for each.

`ApiException<TError>` is one leaf of the `SdkException` family (`src/Activecampaign/Core/Exceptions/SdkException.cs`): a request that produced no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match its declared type as `ResponseDeserializationException`, and a required credential that is not configured, or one that could not be applied, as `AuthSchemeException`. Every one of them names the failed call. The full table is in [README → Error Handling](README.md#error-handling).

Core error types (`src/Activecampaign/Core/ErrorResponse/`) — public members with their **declared types**, verbatim from source:

| Type | Public members | Source |
| --- | --- | --- |
| `ApiError` — abstract base of the 280 typed error classes in `src/Activecampaign/Errors/` | `TryGetRawError([NotNullWhen(true)] out RawError? error): bool` | `src/Activecampaign/Core/ErrorResponse/ApiError.cs` |
| `RawError` | `StatusCode: HttpStatusCode` · `ReadAsBytes(): ReadOnlyMemory<byte>` · `ReadAsString(): string` · `ReadAsJson<T>(): T?` | `src/Activecampaign/Core/ErrorResponse/RawError.cs` |

Every accessor over a reference-type payload, on a typed error and on a `OneOf`/`AnyOf` union alike, is `[NotNullWhen(true)] out T?`: read the value inside the `if`, where the compiler has narrowed it; a value-type payload (`long`, `JsonElement`) stays a bare `out`.

Typed-error payload shapes (the `out` types in each operation page's error-accessor cells) are ordinary records/unions — no special handling. The operation's **Type sources** table gives the file that declares each one; read field names, declared types, and JSON wire names there, as for any other model.

```csharp
try
{
    await client.AiCustomizationDocuments.DeleteAiCustomizationsDocumentsDelete(
        new DeleteAiCustomizationsDocumentsDeleteRequest { ProfileId = 1, DocumentId = 1 });
}
catch (ApiException<DeleteAiCustomizationsDocumentsDeleteError> ex)
{
    // Case A — typed error
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // Handle 400
    }
    else if (ex.Error.TryGetRawError(out var raw))
    {
        // Any other error status
    }
}
catch (ApiException<RawError> ex)
{
    // Case B — raw error
    // ex.Error.StatusCode, ex.Error.ReadAsString(), ex.Error.ReadAsJson<T>()
}
```

**No-throw (`…Result`) variants: absent across this SDK** — every operation is throw-only. Of **368 operations**, **280 are Case A (typed)** and **88 are Case B (raw)**.

---

## Operations — by controller (55 groups, 368 operations)

Each links to a sub-page with one row per operation: signature, the request record's required members, query-param wire names (with the serialization style where the spec declares one), return type, error Case A/B, and Case A's typed accessors with their statuses. Each operation also carries a **Type sources** table — every type it names, with the file that declares it — so resolving a body, return, or error payload to its source is a lookup, never a search. `RawError` is excluded there (its members and path are above); an operation with no table names nothing but primitives and `RawError`.

**Each row states what is specific to its operation. Everything below holds for EVERY operation unless that operation's row says otherwise, so a row silent on one of these points is telling you the default here applies — take it and move on rather than opening the source to confirm it.**

| Applies to every operation | Stated where | A row appears only when |
| --- | --- | --- |
| **Throw-only** — no `…Result`/no-throw variant exists anywhere in this SDK | this page, Error-handling model | a no-throw sibling exists (none do at this SDK version) |
| **No pagination** — the operation returns a single response, not a `Pageable` | here | pagination is offered — the block carries a **Pagination** bullet naming the posture (page-, offset-, cursor- or link-based, or the `page`-without-page-size case) |
| **Case B error accessors are always these four** — `StatusCode: HttpStatusCode` · `ReadAsBytes(): ReadOnlyMemory<byte>` · `ReadAsString(): string` · `ReadAsJson<T>(): T?` | the `RawError` row above | never — a `Case B` label always implies exactly these four; Case A rows list their own typed accessors |
| **Server group `Default`** — base URL per Servers & auth below | here | the operation is on another group — its block carries a **Server group** bullet |
| **Inputs are one request record** — an operation that takes input takes a single request record as its first parameter; build it with an object initializer, using the property names in the record's source (its file is in the operation's **Type sources**). A member the row does not list as required is optional or already carries the spec's default | here | never — it always holds |

**The HTTP verb and route live on the operation itself**, in the source file named at the top of its operations page. This map is method-first: the C# method is the interface you call. When something wire-level needs the route — reproducing a raw request, pointing the client at a mock, reading a provider-side log — read it from that file; do not reconstruct it from memory or infer it from the method name.

**The endpoint's behavioural prose lives there too**, as the XML `<remarks>` on the method. Rows here give you the contract — names, types, shapes, errors. Where an operation's *semantics* decide what you must pass — a parameter whose value changes server-side behaviour, an ordering or exclusivity rule between fields — that is what `<remarks>` settles; read it there rather than filling it in from memory.

| Controller (`client.X`) | Ops | Page |
| --- | --- | --- |
| `Ai` | 3 | [map/operations/Ai.md](map/operations/Ai.md) |
| `AiCustomizationDocuments` | 6 | [map/operations/AiCustomizationDocuments.md](map/operations/AiCustomizationDocuments.md) |
| `AiCustomizationInstructions` | 5 | [map/operations/AiCustomizationInstructions.md](map/operations/AiCustomizationInstructions.md) |
| `AiCustomizationProfiles` | 7 | [map/operations/AiCustomizationProfiles.md](map/operations/AiCustomizationProfiles.md) |
| `Accounts` | 25 | [map/operations/Accounts.md](map/operations/Accounts.md) |
| `Addresses` | 7 | [map/operations/Addresses.md](map/operations/Addresses.md) |
| `Automations` | 3 | [map/operations/Automations.md](map/operations/Automations.md) |
| `BrandingApi` | 3 | [map/operations/BrandingApi.md](map/operations/BrandingApi.md) |
| `Broadcasts` | 6 | [map/operations/Broadcasts.md](map/operations/Broadcasts.md) |
| `BulkImport` | 3 | [map/operations/BulkImport.md](map/operations/BulkImport.md) |
| `CrmReporting` | 2 | [map/operations/CrmReporting.md](map/operations/CrmReporting.md) |
| `CrmSync` | 3 | [map/operations/CrmSync.md](map/operations/CrmSync.md) |
| `CrmSyncSettings` | 2 | [map/operations/CrmSyncSettings.md](map/operations/CrmSyncSettings.md) |
| `Calendars` | 5 | [map/operations/Calendars.md](map/operations/Calendars.md) |
| `Campaigns` | 6 | [map/operations/Campaigns.md](map/operations/Campaigns.md) |
| `ChildAccountSnapshots` | 4 | [map/operations/ChildAccountSnapshots.md](map/operations/ChildAccountSnapshots.md) |
| `ChildAccounts` | 3 | [map/operations/ChildAccounts.md](map/operations/ChildAccounts.md) |
| `Contacts` | 36 | [map/operations/Contacts.md](map/operations/Contacts.md) |
| `Conversations` | 3 | [map/operations/Conversations.md](map/operations/Conversations.md) |
| `CountHistory` | 2 | [map/operations/CountHistory.md](map/operations/CountHistory.md) |
| `Credits` | 1 | [map/operations/Credits.md](map/operations/Credits.md) |
| `CustomObjects` | 13 | [map/operations/CustomObjects.md](map/operations/CustomObjects.md) |
| `Deals` | 47 | [map/operations/Deals.md](map/operations/Deals.md) |
| `Ecommerce` | 13 | [map/operations/Ecommerce.md](map/operations/Ecommerce.md) |
| `Event` | 1 | [map/operations/Event.md](map/operations/Event.md) |
| `EventTrackingApi` | 5 | [map/operations/EventTrackingApi.md](map/operations/EventTrackingApi.md) |
| `Failures` | 1 | [map/operations/Failures.md](map/operations/Failures.md) |
| `Fields` | 13 | [map/operations/Fields.md](map/operations/Fields.md) |
| `Files` | 1 | [map/operations/Files.md](map/operations/Files.md) |
| `Flows` | 5 | [map/operations/Flows.md](map/operations/Flows.md) |
| `Forms` | 6 | [map/operations/Forms.md](map/operations/Forms.md) |
| `Groups` | 12 | [map/operations/Groups.md](map/operations/Groups.md) |
| `InsightCards` | 2 | [map/operations/InsightCards.md](map/operations/InsightCards.md) |
| `Lists` | 8 | [map/operations/Lists.md](map/operations/Lists.md) |
| `Locales` | 1 | [map/operations/Locales.md](map/operations/Locales.md) |
| `MatchAll` | 5 | [map/operations/MatchAll.md](map/operations/MatchAll.md) |
| `MatchOne` | 2 | [map/operations/MatchOne.md](map/operations/MatchOne.md) |
| `Messages` | 5 | [map/operations/Messages.md](map/operations/Messages.md) |
| `Metrics` | 4 | [map/operations/Metrics.md](map/operations/Metrics.md) |
| `MostRecentCountHistory` | 1 | [map/operations/MostRecentCountHistory.md](map/operations/MostRecentCountHistory.md) |
| `Notes` | 5 | [map/operations/Notes.md](map/operations/Notes.md) |
| `Other` | 18 | [map/operations/Other.md](map/operations/Other.md) |
| `Personalizations` | 8 | [map/operations/Personalizations.md](map/operations/Personalizations.md) |
| `Recipients` | 2 | [map/operations/Recipients.md](map/operations/Recipients.md) |
| `SavedResponses` | 5 | [map/operations/SavedResponses.md](map/operations/SavedResponses.md) |
| `SavedSegmentSummaries` | 2 | [map/operations/SavedSegmentSummaries.md](map/operations/SavedSegmentSummaries.md) |
| `Scores` | 2 | [map/operations/Scores.md](map/operations/Scores.md) |
| `Segments` | 6 | [map/operations/Segments.md](map/operations/Segments.md) |
| `SiteTrackingApi` | 3 | [map/operations/SiteTrackingApi.md](map/operations/SiteTrackingApi.md) |
| `Tags` | 5 | [map/operations/Tags.md](map/operations/Tags.md) |
| `Tasks` | 11 | [map/operations/Tasks.md](map/operations/Tasks.md) |
| `TemplateApi` | 1 | [map/operations/TemplateApi.md](map/operations/TemplateApi.md) |
| `Templates` | 6 | [map/operations/Templates.md](map/operations/Templates.md) |
| `Users` | 8 | [map/operations/Users.md](map/operations/Users.md) |
| `WebhooksApi` | 6 | [map/operations/WebhooksApi.md](map/operations/WebhooksApi.md) |

---

## Models — where they live, how to build them

**Shapes live only in the source.** Every file under `src/Activecampaign/Models/`, `src/Activecampaign/Errors/` and `src/Activecampaign/Requests/` declares exactly one public type, named after the file, and no two share a name — so a type name *is* its path. Take it from the operation's **Type sources** table, or build it from the kind's directory below. Never grep for a type.

| Group | Count | Directory (file = `<TypeName>.cs`) |
| --- | --- | --- |
| Records (plain `record` data models) | 1085 | `src/Activecampaign/Models/` |
| Unions (`AnyOf`) — variant factories + `TryGet…` + `Match` | 26 | `src/Activecampaign/Models/AnyOf/` |
| Enums (`OpenStringEnum<T>` / `OpenIntEnum<T>`) — C# member names + wire values | 89 | `src/Activecampaign/Models/Enums/` |
| Typed error classes (`: ApiError`, one per Case A operation) | 280 | `src/Activecampaign/Errors/` |
| Request records (one per operation that takes input; never serialized) | 335 | `src/Activecampaign/Requests/` — a controller's records sit in a folder named after it (an operation with several tags is filed under the first tag it declares) |

Conventions: records are immutable, `init`-only; `required` properties must be set in the object initializer; `T?` is optional. A field's wire name is its `[JsonPropertyName]` and often differs from the C# name (`AmountInCents` ↔ `amount_in_cents`) — read it off the property, don't derive it. `OneOf`/`AnyOf` unions wrap `Optional<T>` variants — build via static factory or implicit conversion, read one variant via `TryGet…(out …)` or branch over all of them with the generated `Match`, which takes one `on{Variant}` handler per variant in declaration order and then `otherwise`, which receives the raw `JsonElement` of a value the SDK could not place: unions are open on read, so an unrecognised discriminator value or a body no variant accepts lands in `TryGetUnknown(out JsonElement)` and re-serializes verbatim; pass handlers by name, and treat an added or moved variant as a breaking change; `AllOf` compositions are not unions — every constituent is a `required` property, so set them all, and those constituent properties carry no `[JsonPropertyName]` and have no wire name of their own, because the generated converter flattens each constituent's own fields directly into the one parent JSON object. Enums are **not** C# enums — use the static members, whose names are PascalCase even when the wire value isn't (`CollectionMethod.Invoice`, not `.invoice`); there is no public factory, so resolve a raw value with `TryGetKnownValue` and branch with the generated `Match`, whose `otherwise` arm receives any value the SDK does not declare.

Namespaces by content type (add `using` accordingly):

| Contents | Namespace |
| --- | --- |
| Client & options (root) | `Activecampaign` |
| Operation controllers (`src/Activecampaign/Api/`) | `Activecampaign.Api` |
| Records (`src/Activecampaign/Models/`) | `Activecampaign.Models` |
| Enums (`src/Activecampaign/Models/Enums/`) | `Activecampaign.Models.Enums` |
| AnyOf unions (`src/Activecampaign/Models/AnyOf/`) | `Activecampaign.Models.AnyOf` |
| Error classes (`src/Activecampaign/Errors/`) | `Activecampaign.Errors` |
| Request records (`src/Activecampaign/Requests/`) | `Activecampaign.Requests` — plus `.<Controller>` for a controller's records (an operation with several tags is filed under the first tag it declares) |

---

## Servers & auth

**API key (header `Api-Token`).** Set `options.Sec0 = "<api_key>"`, or `options.Sec0Provider` to a delegate asked on every request; sent as the `Api-Token` request header. Your ActiveCampaign API token

**API key (header `Api-Token`).** Set `options.ApiToken = "<api_key>"`, or `options.ApiTokenProvider` to a delegate asked on every request; sent as the `Api-Token` request header. Your ActiveCampaign API token found in account settings under Developer tab

**API key (header `api-key`).** Set `options.PartnerApiKey = "<api_key>"`, or `options.PartnerApiKeyProvider` to a delegate asked on every request; sent as the `api-key` request header. API Token Authorization from Partner Portal

**Bearer token.** Set `options.PartnerJwtBearerAuth = "<token>"`, or `options.PartnerJwtBearerAuthProvider` to a delegate asked on every request. JWT Authorization header using the Partner JWT token.

**API key (header `Token`).** Set `options.TokenAuth = "<api_key>"`, or `options.TokenAuthProvider` to a delegate asked on every request; sent as the `Token` request header. Token-based authentication with required prefix "Token"

Operation blocks name their credential in an **Auth** bullet; an operation whose spec declares no scheme carries no such bullet.

- `AND` — every credential listed must be configured; the call fails before anything is sent, naming each one that is not.
- `OR` — the first configured credential that applies is sent, in the order listed; a configured one that fails falls through to the next; when none is configured the call fails before anything is sent, naming all of them.
- `OR anonymous` — the operation accepts anonymous callers: it is authenticated when a whole alternative listed before it is configured (every credential in an AND group), and sent without credentials otherwise.
- `(scopes: …)` — the OAuth2 scopes the operation's token is requested with; a client-credentials scheme mints one token per scope set.

A required credential you never configured fails the call with `AuthSchemeException` before anything is sent, so a `401` on an operation that requires a credential means the server rejected the one that was sent. A credential option left `null` is read from an environment variable when the client is constructed; the README's **Credentials from environment variables** table names them. A value set in code always wins, including the placeholder assignments in the **Getting a client** sample; delete the line for any credential you supply through an environment variable.

**Environments.** `options.Environment` selects the target environment (`src/Activecampaign/Servers/ServerEnvironment.cs`):

| Environment | Value | Hosting |
| --- | --- | --- |
| `ServerEnvironment.Production` *(default)* | `production` | ActiveCampaign API server (account-specific) |

**6 server groups.** Base-URL templates and override points (`options.Server.…`):

| Group | `Production` base URL | Override point |
| --- | --- | --- |
| `Default` | `https://{yourAccountName}.api-us1.com/api/3` | `options.Server.Default.Production.BaseUrl` |
| `DefaultPartnersAiCustomizationDocumentsApi` | `https://agency-partner-hub-web.global-aws-use1-p.app-us1.com/` | `options.Server.DefaultPartnersAiCustomizationDocumentsApi.Production.BaseUrl` |
| `DefaultWhatsAppConversationsApi` | `https://{youraccountname}.api-us1.com/api/3` | `options.Server.DefaultWhatsAppConversationsApi.Production.BaseUrl` |
| `DefaultSegmentsCountHistoryApi` | `https://{yourAccountName}.api-us1.com` | `options.Server.DefaultSegmentsCountHistoryApi.Production.BaseUrl` |
| `DefaultTrackcmpEventApi` | `https://trackcmp.net` | `options.Server.DefaultTrackcmpEventApi.Production.BaseUrl` |
| `DefaultV2TemplateApi` | `https://{youraccountname}.api-us1.com/api/2` | `options.Server.DefaultV2TemplateApi.Production.BaseUrl` |

`Default` · `Production` template variables: `{yourAccountName}` defaults to `"yourAccountName"` — override `options.Server.Default.Production.YourAccountName`.

`DefaultWhatsAppConversationsApi` · `Production` template variables: `{youraccountname}` defaults to `"youraccountnameDefaultValue"` — override `options.Server.DefaultWhatsAppConversationsApi.Production.Youraccountname`.

`DefaultSegmentsCountHistoryApi` · `Production` template variables: `{yourAccountName}` defaults to `"yourAccountName"` — override `options.Server.DefaultSegmentsCountHistoryApi.Production.YourAccountName`.

`DefaultV2TemplateApi` · `Production` template variables: `{youraccountname}` defaults to `"youraccountname"` — override `options.Server.DefaultV2TemplateApi.Production.Youraccountname`.

Retry/resilience is configurable via `options.Retry` (`RetryOptions`) and `options.Timeout`, the per-attempt timeout.

