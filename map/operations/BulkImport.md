<!-- Generated file — do not edit; regenerated with the SDK. -->

# BulkImport — operations

Accessor: `client.BulkImport` · Source: `src/Activecampaign/Api/BulkImport.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BulkImportContacts

- **Auth**: `options.ApiToken`
- **Signature**: `BulkImportContacts(BulkImportContactsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ImportBulkImportResponse`
- **Error**: `ApiException<BulkImportContactsError>` — **Case A (typed)**
- **Error accessors**: `TryGetImportBulkImportResponseBulkImportContacts([NotNullWhen(true)] out ImportBulkImportResponseBulkImportContacts? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BulkImportContactsRequest` | `src/Activecampaign/Requests/BulkImport/BulkImportContactsRequest.cs` |
| `ImportBulkImportRequest` | `src/Activecampaign/Models/ImportBulkImportRequest.cs` |
| `ImportBulkImportResponse` | `src/Activecampaign/Models/ImportBulkImportResponse.cs` |
| `BulkImportContactsError` | `src/Activecampaign/Errors/BulkImportContactsError.cs` |
| `ImportBulkImportResponseBulkImportContacts` | `src/Activecampaign/Models/AnyOf/ImportBulkImportResponseBulkImportContacts.cs` |

### BulkImportStatusInfo

- **Auth**: `options.ApiToken`
- **Signature**: `BulkImportStatusInfo(BulkImportStatusInfoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `batchId` ← `BatchId`
- **Returns**: `ImportInfoResponse`
- **Error**: `ApiException<BulkImportStatusInfoError>` — **Case A (typed)**
- **Error accessors**: `TryGetImportInfo400ErrorBulkImportStatusInfo([NotNullWhen(true)] out ImportInfo400ErrorBulkImportStatusInfo? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BulkImportStatusInfoRequest` | `src/Activecampaign/Requests/BulkImport/BulkImportStatusInfoRequest.cs` |
| `ImportInfoResponse` | `src/Activecampaign/Models/ImportInfoResponse.cs` |
| `BulkImportStatusInfoError` | `src/Activecampaign/Errors/BulkImportStatusInfoError.cs` |
| `ImportInfo400ErrorBulkImportStatusInfo` | `src/Activecampaign/Models/ImportInfo400ErrorBulkImportStatusInfo.cs` |

### BulkImportStatusList

- **Auth**: `options.ApiToken`
- **Signature**: `BulkImportStatusList(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<RawError>` — **Case B**

