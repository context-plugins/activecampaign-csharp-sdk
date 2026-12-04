<!-- Generated file — do not edit; regenerated with the SDK. -->

# CrmSync — operations

Accessor: `client.CrmSync` · Source: `src/Activecampaign/Api/CrmSync.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetCrmSyncGetPipelineSyncConfig

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerApiKey` OR `options.PartnerJwtBearerAuth`
- **Signature**: `GetCrmSyncGetPipelineSyncConfig(GetCrmSyncGetPipelineSyncConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PipelineId`
- **Returns**: `PipelineSyncConfigResponse`
- **Error**: `ApiException<GetCrmSyncGetPipelineSyncConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCrmSyncGetPipelineSyncConfigRequest` | `src/Activecampaign/Requests/CrmSync/GetCrmSyncGetPipelineSyncConfigRequest.cs` |
| `PipelineSyncConfigResponse` | `src/Activecampaign/Models/PipelineSyncConfigResponse.cs` |
| `GetCrmSyncGetPipelineSyncConfigError` | `src/Activecampaign/Errors/GetCrmSyncGetPipelineSyncConfigError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

### GetCrmSyncListPipelines

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerApiKey` OR `options.PartnerJwtBearerAuth`
- **Signature**: `GetCrmSyncListPipelines(GetCrmSyncListPipelinesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `search` ← `Search`, `page` ← `Page`, `limit` ← `Limit`, `sort_by` ← `SortBy`, `sort_direction` ← `SortDirection`
- **Returns**: `PipelineListResponse`
- **Error**: `ApiException<GetCrmSyncListPipelinesError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400, 404] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCrmSyncListPipelinesRequest` | `src/Activecampaign/Requests/CrmSync/GetCrmSyncListPipelinesRequest.cs` |
| `SortByPartnersCrmSyncApi` | `src/Activecampaign/Models/Enums/SortByPartnersCrmSyncApi.cs` |
| `SortDirection` | `src/Activecampaign/Models/Enums/SortDirection.cs` |
| `PipelineListResponse` | `src/Activecampaign/Models/PipelineListResponse.cs` |
| `GetCrmSyncListPipelinesError` | `src/Activecampaign/Errors/GetCrmSyncListPipelinesError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

### PutCrmSyncPutPipelineSyncConfig

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerApiKey` OR `options.PartnerJwtBearerAuth`
- **Signature**: `PutCrmSyncPutPipelineSyncConfig(PutCrmSyncPutPipelineSyncConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PipelineId`, `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutCrmSyncPutPipelineSyncConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutCrmSyncPutPipelineSyncConfigRequest` | `src/Activecampaign/Requests/CrmSync/PutCrmSyncPutPipelineSyncConfigRequest.cs` |
| `UpsertPipelineSyncRequest` | `src/Activecampaign/Models/UpsertPipelineSyncRequest.cs` |
| `PutCrmSyncPutPipelineSyncConfigError` | `src/Activecampaign/Errors/PutCrmSyncPutPipelineSyncConfigError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

