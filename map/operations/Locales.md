<!-- Generated file — do not edit; regenerated with the SDK. -->

# Locales — operations

Accessor: `client.Locales` · Source: `src/Activecampaign/Api/Locales.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetLocalesGetCatalogs

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerJwtBearerAuth`
- **Signature**: `GetLocalesGetCatalogs(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `LocaleCatalogsResponse`
- **Error**: `ApiException<GetLocalesGetCatalogsError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400, 404, 503] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `LocaleCatalogsResponse` | `src/Activecampaign/Models/LocaleCatalogsResponse.cs` |
| `GetLocalesGetCatalogsError` | `src/Activecampaign/Errors/GetLocalesGetCatalogsError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

