<!-- Generated file — do not edit; regenerated with the SDK. -->

# ChildAccountSnapshots — operations

Accessor: `client.ChildAccountSnapshots` · Source: `src/Activecampaign/Api/ChildAccountSnapshots.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteChildAccountSnapshotsDeleteSnapshot

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerApiKey` OR `options.PartnerJwtBearerAuth`
- **Signature**: `DeleteChildAccountSnapshotsDeleteSnapshot(DeleteChildAccountSnapshotsDeleteSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SnapshotId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteChildAccountSnapshotsDeleteSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400, 404] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteChildAccountSnapshotsDeleteSnapshotRequest` | `src/Activecampaign/Requests/ChildAccountSnapshots/DeleteChildAccountSnapshotsDeleteSnapshotRequest.cs` |
| `DeleteChildAccountSnapshotsDeleteSnapshotError` | `src/Activecampaign/Errors/DeleteChildAccountSnapshotsDeleteSnapshotError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

### GetChildAccountSnapshotsGetList

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerApiKey` OR `options.PartnerJwtBearerAuth`
- **Signature**: `GetChildAccountSnapshotsGetList(GetChildAccountSnapshotsGetListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `status` ← `Status`, `page` ← `Page`, `per_page` ← `PerPage`
- **Returns**: `AccountCloningStatusListResponse`
- **Error**: `ApiException<GetChildAccountSnapshotsGetListError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400, 404] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetChildAccountSnapshotsGetListRequest` | `src/Activecampaign/Requests/ChildAccountSnapshots/GetChildAccountSnapshotsGetListRequest.cs` |
| `AccountCloningStatusListResponse` | `src/Activecampaign/Models/AccountCloningStatusListResponse.cs` |
| `GetChildAccountSnapshotsGetListError` | `src/Activecampaign/Errors/GetChildAccountSnapshotsGetListError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

### GetChildAccountSnapshotsListSnapshotByReseller

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerApiKey` OR `options.PartnerJwtBearerAuth`
- **Signature**: `GetChildAccountSnapshotsListSnapshotByReseller(GetChildAccountSnapshotsListSnapshotByResellerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `next_cursor` ← `NextCursor`, `limit` ← `Limit`, `name` ← `Name`
- **Returns**: `Am2GetSnapshotsResponse`
- **Error**: `ApiException<GetChildAccountSnapshotsListSnapshotByResellerError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400, 404] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetChildAccountSnapshotsListSnapshotByResellerRequest` | `src/Activecampaign/Requests/ChildAccountSnapshots/GetChildAccountSnapshotsListSnapshotByResellerRequest.cs` |
| `Am2GetSnapshotsResponse` | `src/Activecampaign/Models/Am2GetSnapshotsResponse.cs` |
| `GetChildAccountSnapshotsListSnapshotByResellerError` | `src/Activecampaign/Errors/GetChildAccountSnapshotsListSnapshotByResellerError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

### PostChildAccountSnapshotsCreateSnapshot

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerApiKey` OR `options.PartnerJwtBearerAuth`
- **Signature**: `PostChildAccountSnapshotsCreateSnapshot(PostChildAccountSnapshotsCreateSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PostChildAccountSnapshotsCreateSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400, 404, 422] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostChildAccountSnapshotsCreateSnapshotRequest` | `src/Activecampaign/Requests/ChildAccountSnapshots/PostChildAccountSnapshotsCreateSnapshotRequest.cs` |
| `Am2CreateSnapshotRequest` | `src/Activecampaign/Models/Am2CreateSnapshotRequest.cs` |
| `PostChildAccountSnapshotsCreateSnapshotError` | `src/Activecampaign/Errors/PostChildAccountSnapshotsCreateSnapshotError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

