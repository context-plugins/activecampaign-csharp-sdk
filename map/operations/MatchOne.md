<!-- Generated file — do not edit; regenerated with the SDK. -->

# MatchOne — operations

Accessor: `client.MatchOne` · Source: `src/Activecampaign/Api/MatchOne.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateMatchOneRequest

- **Auth**: `options.Sec0`
- **Signature**: `CreateMatchOneRequest(CreateMatchOneRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SegmentId`, `ContactId`
- **Returns**: `MatchResponseRootDo`
- **Error**: `ApiException<CreateMatchOneRequestError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponse400RootDo([NotNullWhen(true)] out ErrorResponse400RootDo? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetErrorResponse404RootDo([NotNullWhen(true)] out ErrorResponse404RootDo? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateMatchOneRequest` | `src/Activecampaign/Requests/MatchOne/CreateMatchOneRequest.cs` |
| `MatchResponseRootDo` | `src/Activecampaign/Models/MatchResponseRootDo.cs` |
| `CreateMatchOneRequestError` | `src/Activecampaign/Errors/CreateMatchOneRequestError.cs` |
| `ErrorResponse400RootDo` | `src/Activecampaign/Models/ErrorResponse400RootDo.cs` |
| `ErrorResponse404RootDo` | `src/Activecampaign/Models/ErrorResponse404RootDo.cs` |

### SegmentMatchCheckByExternalId

- **Auth**: `options.Sec0`
- **Signature**: `SegmentMatchCheckByExternalId(SegmentMatchCheckByExternalIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SegmentId`, `ContactId`, `ExternalId`
- **Returns**: `MatchResponseRootDo`
- **Error**: `ApiException<SegmentMatchCheckByExternalIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseRootDoSegmentsMatchOneApi([NotNullWhen(true)] out ErrorResponseRootDoSegmentsMatchOneApi? value)` [400, 404] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SegmentMatchCheckByExternalIdRequest` | `src/Activecampaign/Requests/MatchOne/SegmentMatchCheckByExternalIdRequest.cs` |
| `MatchResponseRootDo` | `src/Activecampaign/Models/MatchResponseRootDo.cs` |
| `SegmentMatchCheckByExternalIdError` | `src/Activecampaign/Errors/SegmentMatchCheckByExternalIdError.cs` |
| `ErrorResponseRootDoSegmentsMatchOneApi` | `src/Activecampaign/Models/ErrorResponseRootDoSegmentsMatchOneApi.cs` |

