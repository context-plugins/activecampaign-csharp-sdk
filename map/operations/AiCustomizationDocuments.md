<!-- Generated file — do not edit; regenerated with the SDK. -->

# AiCustomizationDocuments — operations

Accessor: `client.AiCustomizationDocuments` · Source: `src/Activecampaign/Api/AiCustomizationDocuments.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteAiCustomizationsDocumentsDelete

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerApiKey` OR `options.PartnerJwtBearerAuth`
- **Signature**: `DeleteAiCustomizationsDocumentsDelete(DeleteAiCustomizationsDocumentsDeleteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfileId`, `DocumentId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteAiCustomizationsDocumentsDeleteError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAiCustomizationsDocumentsDeleteRequest` | `src/Activecampaign/Requests/AiCustomizationDocuments/DeleteAiCustomizationsDocumentsDeleteRequest.cs` |
| `DeleteAiCustomizationsDocumentsDeleteError` | `src/Activecampaign/Errors/DeleteAiCustomizationsDocumentsDeleteError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

### GetAiCustomizationsDocumentsDownload

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerApiKey` OR `options.PartnerJwtBearerAuth`
- **Signature**: `GetAiCustomizationsDocumentsDownload(GetAiCustomizationsDocumentsDownloadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfileId`, `DocumentId`
- **Returns**: `DocumentDownloadUrlResponse`
- **Error**: `ApiException<GetAiCustomizationsDocumentsDownloadError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAiCustomizationsDocumentsDownloadRequest` | `src/Activecampaign/Requests/AiCustomizationDocuments/GetAiCustomizationsDocumentsDownloadRequest.cs` |
| `DocumentDownloadUrlResponse` | `src/Activecampaign/Models/DocumentDownloadUrlResponse.cs` |
| `GetAiCustomizationsDocumentsDownloadError` | `src/Activecampaign/Errors/GetAiCustomizationsDocumentsDownloadError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

### GetAiCustomizationsDocumentsGet

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerApiKey` OR `options.PartnerJwtBearerAuth`
- **Signature**: `GetAiCustomizationsDocumentsGet(GetAiCustomizationsDocumentsGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfileId`, `DocumentId`
- **Returns**: `ProfileDocumentResponse`
- **Error**: `ApiException<GetAiCustomizationsDocumentsGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAiCustomizationsDocumentsGetRequest` | `src/Activecampaign/Requests/AiCustomizationDocuments/GetAiCustomizationsDocumentsGetRequest.cs` |
| `ProfileDocumentResponse` | `src/Activecampaign/Models/ProfileDocumentResponse.cs` |
| `GetAiCustomizationsDocumentsGetError` | `src/Activecampaign/Errors/GetAiCustomizationsDocumentsGetError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

### GetAiCustomizationsDocumentsList

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerApiKey` OR `options.PartnerJwtBearerAuth`
- **Signature**: `GetAiCustomizationsDocumentsList(GetAiCustomizationsDocumentsListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfileId`
- **Query params (wire ← C#)**: `page` ← `Page`, `limit` ← `Limit`
- **Returns**: `ProfileDocumentListResponse`
- **Error**: `ApiException<GetAiCustomizationsDocumentsListError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAiCustomizationsDocumentsListRequest` | `src/Activecampaign/Requests/AiCustomizationDocuments/GetAiCustomizationsDocumentsListRequest.cs` |
| `ProfileDocumentListResponse` | `src/Activecampaign/Models/ProfileDocumentListResponse.cs` |
| `GetAiCustomizationsDocumentsListError` | `src/Activecampaign/Errors/GetAiCustomizationsDocumentsListError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

### PatchAiCustomizationsDocumentsUpdate

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerApiKey` OR `options.PartnerJwtBearerAuth`
- **Signature**: `PatchAiCustomizationsDocumentsUpdate(PatchAiCustomizationsDocumentsUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfileId`, `DocumentId`, `Body`
- **Returns**: `ProfileDocumentResponse`
- **Error**: `ApiException<PatchAiCustomizationsDocumentsUpdateError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchAiCustomizationsDocumentsUpdateRequest` | `src/Activecampaign/Requests/AiCustomizationDocuments/PatchAiCustomizationsDocumentsUpdateRequest.cs` |
| `UpdateDocumentRequest` | `src/Activecampaign/Models/UpdateDocumentRequest.cs` |
| `ProfileDocumentResponse` | `src/Activecampaign/Models/ProfileDocumentResponse.cs` |
| `PatchAiCustomizationsDocumentsUpdateError` | `src/Activecampaign/Errors/PatchAiCustomizationsDocumentsUpdateError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

### PostAiCustomizationsDocumentsUpload

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerApiKey` OR `options.PartnerJwtBearerAuth`
- **Signature**: `PostAiCustomizationsDocumentsUpload(PostAiCustomizationsDocumentsUploadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfileId`, `File`
- **Returns**: `ProfileDocumentResponse`
- **Error**: `ApiException<PostAiCustomizationsDocumentsUploadError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostAiCustomizationsDocumentsUploadRequest` | `src/Activecampaign/Requests/AiCustomizationDocuments/PostAiCustomizationsDocumentsUploadRequest.cs` |
| `Tag` | `src/Activecampaign/Models/Enums/Tag.cs` |
| `ProfileDocumentResponse` | `src/Activecampaign/Models/ProfileDocumentResponse.cs` |
| `PostAiCustomizationsDocumentsUploadError` | `src/Activecampaign/Errors/PostAiCustomizationsDocumentsUploadError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

