<!-- Generated file — do not edit; regenerated with the SDK. -->

# BrandingApi — operations

Accessor: `client.BrandingApi` · Source: `src/Activecampaign/Api/BrandingApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### Brandings

- **Auth**: `options.ApiToken`
- **Signature**: `Brandings(BrandingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `api_key` ← `ApiKey`
- **Returns**: `BrandingsResponseBrandings`
- **Error**: `ApiException<BrandingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BrandingsOperationRequest` | `src/Activecampaign/Requests/BrandingApi/BrandingsOperationRequest.cs` |
| `BrandingsResponseBrandings` | `src/Activecampaign/Models/BrandingsResponseBrandings.cs` |
| `BrandingsError` | `src/Activecampaign/Errors/BrandingsError.cs` |

### GetBranding

- **Auth**: `options.ApiToken`
- **Signature**: `GetBranding(GetBrandingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `BrandingsResponse`
- **Error**: `ApiException<GetBrandingError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBrandingRequest` | `src/Activecampaign/Requests/BrandingApi/GetBrandingRequest.cs` |
| `BrandingsResponse` | `src/Activecampaign/Models/BrandingsResponse.cs` |
| `GetBrandingError` | `src/Activecampaign/Errors/GetBrandingError.cs` |

### UpdateBranding

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateBranding(UpdateBrandingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BrandingsResponse`
- **Error**: `ApiException<UpdateBrandingError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateBrandingRequest` | `src/Activecampaign/Requests/BrandingApi/UpdateBrandingRequest.cs` |
| `BrandingsRequest` | `src/Activecampaign/Models/BrandingsRequest.cs` |
| `BrandingsResponse` | `src/Activecampaign/Models/BrandingsResponse.cs` |
| `UpdateBrandingError` | `src/Activecampaign/Errors/UpdateBrandingError.cs` |

