<!-- Generated file — do not edit; regenerated with the SDK. -->

# CrmSyncSettings — operations

Accessor: `client.CrmSyncSettings` · Source: `src/Activecampaign/Api/CrmSyncSettings.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetCrmSyncSettingsGet

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerJwtBearerAuth`
- **Signature**: `GetCrmSyncSettingsGet(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SettingsResponse`
- **Error**: `ApiException<GetCrmSyncSettingsGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400, 404] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SettingsResponse` | `src/Activecampaign/Models/SettingsResponse.cs` |
| `GetCrmSyncSettingsGetError` | `src/Activecampaign/Errors/GetCrmSyncSettingsGetError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

### PutCrmSyncSettingsUpdate

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerJwtBearerAuth`
- **Signature**: `PutCrmSyncSettingsUpdate(PutCrmSyncSettingsUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `SettingsResponse`
- **Error**: `ApiException<PutCrmSyncSettingsUpdateError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400, 404, 422] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutCrmSyncSettingsUpdateRequest` | `src/Activecampaign/Requests/CrmSyncSettings/PutCrmSyncSettingsUpdateRequest.cs` |
| `UpdateSettingsRequest` | `src/Activecampaign/Models/UpdateSettingsRequest.cs` |
| `SettingsResponse` | `src/Activecampaign/Models/SettingsResponse.cs` |
| `PutCrmSyncSettingsUpdateError` | `src/Activecampaign/Errors/PutCrmSyncSettingsUpdateError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

