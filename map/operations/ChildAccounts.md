<!-- Generated file — do not edit; regenerated with the SDK. -->

# ChildAccounts — operations

Accessor: `client.ChildAccounts` · Source: `src/Activecampaign/Api/ChildAccounts.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetChildAccountsGetForSnapshots

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerApiKey` OR `options.PartnerJwtBearerAuth`
- **Signature**: `GetChildAccountsGetForSnapshots(GetChildAccountsGetForSnapshotsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `sort_by` ← `SortBy`, `sort_direction` ← `SortDirection`, `search` ← `Search`
- **Returns**: `ListAccountForSnapshotResponse`
- **Error**: `ApiException<GetChildAccountsGetForSnapshotsError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400, 404, 503] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetChildAccountsGetForSnapshotsRequest` | `src/Activecampaign/Requests/ChildAccounts/GetChildAccountsGetForSnapshotsRequest.cs` |
| `SortDirection` | `src/Activecampaign/Models/Enums/SortDirection.cs` |
| `ListAccountForSnapshotResponse` | `src/Activecampaign/Models/ListAccountForSnapshotResponse.cs` |
| `GetChildAccountsGetForSnapshotsError` | `src/Activecampaign/Errors/GetChildAccountsGetForSnapshotsError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

### GetChildAccountsGetList

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerApiKey` OR `options.PartnerJwtBearerAuth`
- **Signature**: `GetChildAccountsGetList(GetChildAccountsGetListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `search` ← `Search`, `id` ← `Id`, `page` ← `Page`, `limit` ← `Limit`, `is_archived` ← `IsArchived`, `sort_by` ← `SortBy`, `sort_direction` ← `SortDirection`
- **Returns**: `ChildAccountListResponse`
- **Error**: `ApiException<GetChildAccountsGetListError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400, 404] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetChildAccountsGetListRequest` | `src/Activecampaign/Requests/ChildAccounts/GetChildAccountsGetListRequest.cs` |
| `SortBy` | `src/Activecampaign/Models/Enums/SortBy.cs` |
| `SortDirection` | `src/Activecampaign/Models/Enums/SortDirection.cs` |
| `ChildAccountListResponse` | `src/Activecampaign/Models/ChildAccountListResponse.cs` |
| `GetChildAccountsGetListError` | `src/Activecampaign/Errors/GetChildAccountsGetListError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

### PostChildAccountsCreate

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerApiKey` OR `options.PartnerJwtBearerAuth`
- **Signature**: `PostChildAccountsCreate(PostChildAccountsCreateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PostChildAccountsCreateError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400, 404, 422] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostChildAccountsCreateRequest` | `src/Activecampaign/Requests/ChildAccounts/PostChildAccountsCreateRequest.cs` |
| `CreateAccountRequest` | `src/Activecampaign/Models/CreateAccountRequest.cs` |
| `PostChildAccountsCreateError` | `src/Activecampaign/Errors/PostChildAccountsCreateError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

