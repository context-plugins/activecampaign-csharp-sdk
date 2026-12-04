<!-- Generated file — do not edit; regenerated with the SDK. -->

# Campaigns — operations

Accessor: `client.Campaigns` · Source: `src/Activecampaign/Api/Campaigns.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCampaign

- **Auth**: `options.ApiToken`
- **Signature**: `CreateCampaign(CreateCampaignRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CampaignResponse`
- **Error**: `ApiException<CreateCampaignError>` — **Case A (typed)**
- **Error accessors**: `TryGetCampaign400ErrorCreateCampaign([NotNullWhen(true)] out Campaign400ErrorCreateCampaign? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCampaignRequest` | `src/Activecampaign/Requests/Campaigns/CreateCampaignRequest.cs` |
| `CampaignRequest` | `src/Activecampaign/Models/CampaignRequest.cs` |
| `CampaignResponse` | `src/Activecampaign/Models/CampaignResponse.cs` |
| `CreateCampaignError` | `src/Activecampaign/Errors/CreateCampaignError.cs` |
| `Campaign400ErrorCreateCampaign` | `src/Activecampaign/Models/Campaign400ErrorCreateCampaign.cs` |

### DuplicateCampaign

- **Auth**: `options.ApiToken`
- **Signature**: `DuplicateCampaign(DuplicateCampaignRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `CampaignsCopyResponse`
- **Error**: `ApiException<DuplicateCampaignError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DuplicateCampaignRequest` | `src/Activecampaign/Requests/Campaigns/DuplicateCampaignRequest.cs` |
| `CampaignsCopyResponse` | `src/Activecampaign/Models/CampaignsCopyResponse.cs` |
| `DuplicateCampaignError` | `src/Activecampaign/Errors/DuplicateCampaignError.cs` |

### EditCampaign

- **Auth**: `options.ApiToken`
- **Signature**: `EditCampaign(EditCampaignRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `EditCampaignRequest` | `src/Activecampaign/Requests/Campaigns/EditCampaignRequest.cs` |
| `CampaignsEditRequest` | `src/Activecampaign/Models/CampaignsEditRequest.cs` |

### ListAllCampaigns

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllCampaigns(ListAllCampaignsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `orders[sdate]` ← `OrdersSdate`, `orders[ldate]` ← `OrdersLdate`, `filters[seriesid]` ← `FiltersSeriesid`
- **Returns**: `CampaignsResponse`
- **Error**: `ApiException<ListAllCampaignsError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAllCampaignsRequest` | `src/Activecampaign/Requests/Campaigns/ListAllCampaignsRequest.cs` |
| `CampaignsResponse` | `src/Activecampaign/Models/CampaignsResponse.cs` |
| `ListAllCampaignsError` | `src/Activecampaign/Errors/ListAllCampaignsError.cs` |

### RetrieveACampaign

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveACampaign(RetrieveACampaignRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `CampaignsResponseRetrieveACampaign`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `RetrieveACampaignRequest` | `src/Activecampaign/Requests/Campaigns/RetrieveACampaignRequest.cs` |
| `CampaignsResponseRetrieveACampaign` | `src/Activecampaign/Models/CampaignsResponseRetrieveACampaign.cs` |

### RetrieveLinksAssociatedCampaign

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveLinksAssociatedCampaign(RetrieveLinksAssociatedCampaignRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `CampaignsLinksResponse`
- **Error**: `ApiException<RetrieveLinksAssociatedCampaignError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveLinksAssociatedCampaignRequest` | `src/Activecampaign/Requests/Campaigns/RetrieveLinksAssociatedCampaignRequest.cs` |
| `CampaignsLinksResponse` | `src/Activecampaign/Models/CampaignsLinksResponse.cs` |
| `RetrieveLinksAssociatedCampaignError` | `src/Activecampaign/Errors/RetrieveLinksAssociatedCampaignError.cs` |

