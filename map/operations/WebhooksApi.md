<!-- Generated file — do not edit; regenerated with the SDK. -->

# WebhooksApi — operations

Accessor: `client.WebhooksApi` · Source: `src/Activecampaign/Api/WebhooksApi.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateWebhook

- **Auth**: `options.ApiToken`
- **Signature**: `CreateWebhook(CreateWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `WebhooksResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateWebhookRequest` | `src/Activecampaign/Requests/WebhooksApi/CreateWebhookRequest.cs` |
| `WebhooksRequest` | `src/Activecampaign/Models/WebhooksRequest.cs` |
| `WebhooksResponse` | `src/Activecampaign/Models/WebhooksResponse.cs` |

### DeleteWebhook

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteWebhook(DeleteWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteWebhookRequest` | `src/Activecampaign/Requests/WebhooksApi/DeleteWebhookRequest.cs` |

### GetAListOfWebhookEvents

- **Auth**: `options.ApiToken`
- **Signature**: `GetAListOfWebhookEvents(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `WebhookEventsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `WebhookEventsResponse` | `src/Activecampaign/Models/WebhookEventsResponse.cs` |

### GetAListOfWebhooks

- **Auth**: `options.ApiToken`
- **Signature**: `GetAListOfWebhooks(GetAListOfWebhooksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `filters[name]` ← `FiltersName`, `filters[url]` ← `FiltersUrl`, `filters[listid]` ← `FiltersListid`
- **Returns**: `JsonElement`
- **Error**: `ApiException<GetAListOfWebhooksError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAListOfWebhooksRequest` | `src/Activecampaign/Requests/WebhooksApi/GetAListOfWebhooksRequest.cs` |
| `GetAListOfWebhooksError` | `src/Activecampaign/Errors/GetAListOfWebhooksError.cs` |

### GetWebhook

- **Auth**: `options.ApiToken`
- **Signature**: `GetWebhook(GetWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `WebhooksResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetWebhookRequest` | `src/Activecampaign/Requests/WebhooksApi/GetWebhookRequest.cs` |
| `WebhooksResponse` | `src/Activecampaign/Models/WebhooksResponse.cs` |

### UpdateWebhook

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateWebhook(UpdateWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `WebhooksResponse`
- **Error**: `ApiException<UpdateWebhookError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateWebhookRequest` | `src/Activecampaign/Requests/WebhooksApi/UpdateWebhookRequest.cs` |
| `WebhooksRequestUpdateWebhook` | `src/Activecampaign/Models/WebhooksRequestUpdateWebhook.cs` |
| `WebhooksResponse` | `src/Activecampaign/Models/WebhooksResponse.cs` |
| `UpdateWebhookError` | `src/Activecampaign/Errors/UpdateWebhookError.cs` |

