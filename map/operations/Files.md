<!-- Generated file — do not edit; regenerated with the SDK. -->

# Files — operations

Accessor: `client.Files` · Source: `src/Activecampaign/Api/Files.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetFilesQuotaStatus

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerJwtBearerAuth`
- **Signature**: `GetFilesQuotaStatus(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `QuotaStatusResponse`
- **Error**: `ApiException<GetFilesQuotaStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400, 404] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `QuotaStatusResponse` | `src/Activecampaign/Models/QuotaStatusResponse.cs` |
| `GetFilesQuotaStatusError` | `src/Activecampaign/Errors/GetFilesQuotaStatusError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

