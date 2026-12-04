<!-- Generated file — do not edit; regenerated with the SDK. -->

# EventTrackingApi — operations

Accessor: `client.EventTrackingApi` · Source: `src/Activecampaign/Api/EventTrackingApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateANewEventNameOnly

- **Auth**: `options.ApiToken`
- **Signature**: `CreateANewEventNameOnly(CreateANewEventNameOnlyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `EventTrackingEventsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateANewEventNameOnlyRequest` | `src/Activecampaign/Requests/EventTrackingApi/CreateANewEventNameOnlyRequest.cs` |
| `EventTrackingEventsRequest` | `src/Activecampaign/Models/EventTrackingEventsRequest.cs` |
| `EventTrackingEventsResponse` | `src/Activecampaign/Models/EventTrackingEventsResponse.cs` |

### EnableDisableEventTracking

- **Auth**: `options.ApiToken`
- **Signature**: `EnableDisableEventTracking(EnableDisableEventTrackingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<EnableDisableEventTrackingError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableDisableEventTrackingRequest` | `src/Activecampaign/Requests/EventTrackingApi/EnableDisableEventTrackingRequest.cs` |
| `EventTrackingRequest` | `src/Activecampaign/Models/EventTrackingRequest.cs` |
| `EnableDisableEventTrackingError` | `src/Activecampaign/Errors/EnableDisableEventTrackingError.cs` |

### ListAllEventTypes

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllEventTypes(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<ListAllEventTypesError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAllEventTypesError` | `src/Activecampaign/Errors/ListAllEventTypesError.cs` |

### RemoveEventNameOnly

- **Auth**: `options.ApiToken`
- **Signature**: `RemoveEventNameOnly(RemoveEventNameOnlyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RemoveEventNameOnlyError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveEventNameOnlyRequest` | `src/Activecampaign/Requests/EventTrackingApi/RemoveEventNameOnlyRequest.cs` |
| `RemoveEventNameOnlyError` | `src/Activecampaign/Errors/RemoveEventNameOnlyError.cs` |

### RetrieveEventTrackingStatus

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveEventTrackingStatus(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<RawError>` — **Case B**

