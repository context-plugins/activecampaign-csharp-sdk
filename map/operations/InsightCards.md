<!-- Generated file — do not edit; regenerated with the SDK. -->

# InsightCards — operations

Accessor: `client.InsightCards` · Source: `src/Activecampaign/Api/InsightCards.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetInsightCardsGetListLatest

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerJwtBearerAuth`
- **Signature**: `GetInsightCardsGetListLatest(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<InsightCardResponse>`
- **Error**: `ApiException<GetInsightCardsGetListLatestError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400, 404] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InsightCardResponse` | `src/Activecampaign/Models/InsightCardResponse.cs` |
| `GetInsightCardsGetListLatestError` | `src/Activecampaign/Errors/GetInsightCardsGetListLatestError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

### PatchInsightCardsUpdateState

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerJwtBearerAuth`
- **Signature**: `PatchInsightCardsUpdateState(PatchInsightCardsUpdateStateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `InsightCardResponse`
- **Error**: `ApiException<PatchInsightCardsUpdateStateError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400, 404, 422] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchInsightCardsUpdateStateRequest` | `src/Activecampaign/Requests/InsightCards/PatchInsightCardsUpdateStateRequest.cs` |
| `UpdateStateInsightCardRequest` | `src/Activecampaign/Models/UpdateStateInsightCardRequest.cs` |
| `InsightCardResponse` | `src/Activecampaign/Models/InsightCardResponse.cs` |
| `PatchInsightCardsUpdateStateError` | `src/Activecampaign/Errors/PatchInsightCardsUpdateStateError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

