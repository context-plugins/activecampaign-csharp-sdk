<!-- Generated file — do not edit; regenerated with the SDK. -->

# SiteTrackingApi — operations

Accessor: `client.SiteTrackingApi` · Source: `src/Activecampaign/Api/SiteTrackingApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### EnableDisableSiteTracking

- **Auth**: `options.ApiToken`
- **Signature**: `EnableDisableSiteTracking(EnableDisableSiteTrackingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SiteTrackingResponse`
- **Error**: `ApiException<EnableDisableSiteTrackingError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableDisableSiteTrackingRequest` | `src/Activecampaign/Requests/SiteTrackingApi/EnableDisableSiteTrackingRequest.cs` |
| `SiteTrackingRequest` | `src/Activecampaign/Models/SiteTrackingRequest.cs` |
| `SiteTrackingResponse` | `src/Activecampaign/Models/SiteTrackingResponse.cs` |
| `EnableDisableSiteTrackingError` | `src/Activecampaign/Errors/EnableDisableSiteTrackingError.cs` |

### RetrieveSiteTrackingCode

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveSiteTrackingCode(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<RetrieveSiteTrackingCodeError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveSiteTrackingCodeError` | `src/Activecampaign/Errors/RetrieveSiteTrackingCodeError.cs` |

### RetrieveSiteTrackingStatus

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveSiteTrackingStatus(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SiteTrackingResponse`
- **Error**: `ApiException<RetrieveSiteTrackingStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SiteTrackingResponse` | `src/Activecampaign/Models/SiteTrackingResponse.cs` |
| `RetrieveSiteTrackingStatusError` | `src/Activecampaign/Errors/RetrieveSiteTrackingStatusError.cs` |

