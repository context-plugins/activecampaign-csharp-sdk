<!-- Generated file — do not edit; regenerated with the SDK. -->

# Automations — operations

Accessor: `client.Automations` · Source: `src/Activecampaign/Api/Automations.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetAutomations1

- **Auth**: `options.ApiToken`
- **Signature**: `GetAutomations1(GetAutomations1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AutomationsResponse`
- **Error**: `ApiException<GetAutomations1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAutomations1Request` | `src/Activecampaign/Requests/Automations/GetAutomations1Request.cs` |
| `AutomationsResponse` | `src/Activecampaign/Models/AutomationsResponse.cs` |
| `GetAutomations1Error` | `src/Activecampaign/Errors/GetAutomations1Error.cs` |

### GetAutomationsById

- **Auth**: `options.ApiToken`
- **Signature**: `GetAutomationsById(GetAutomationsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AutomationsResponseGetAutomationsById`
- **Error**: `ApiException<GetAutomationsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAutomationsByIdRequest` | `src/Activecampaign/Requests/Automations/GetAutomationsByIdRequest.cs` |
| `AutomationsResponseGetAutomationsById` | `src/Activecampaign/Models/AutomationsResponseGetAutomationsById.cs` |
| `GetAutomationsByIdError` | `src/Activecampaign/Errors/GetAutomationsByIdError.cs` |

### ListAllAutomations

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllAutomations(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AutomationsResponse`
- **Error**: `ApiException<ListAllAutomationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AutomationsResponse` | `src/Activecampaign/Models/AutomationsResponse.cs` |
| `ListAllAutomationsError` | `src/Activecampaign/Errors/ListAllAutomationsError.cs` |

