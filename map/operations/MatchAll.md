<!-- Generated file — do not edit; regenerated with the SDK. -->

# MatchAll — operations

Accessor: `client.MatchAll` · Source: `src/Activecampaign/Api/MatchAll.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateMatchAllRequest

- **Server group**: `DefaultSegmentsCountHistoryApi`
- **Signature**: `CreateMatchAllRequest(CreateMatchAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Query params (wire ← C#)**: `sort` ← `Sort`, `page` ← `Page`, `page_size` ← `PageSize`, `instant` ← `Instant`
- **Returns**: `MatchAllResponseRootDo`
- **Error**: `ApiException<CreateMatchAllRequestError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseRootDo([NotNullWhen(true)] out ErrorResponseRootDo? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateMatchAllRequest` | `src/Activecampaign/Requests/MatchAll/CreateMatchAllRequest.cs` |
| `Sort` | `src/Activecampaign/Models/Enums/Sort.cs` |
| `Instant` | `src/Activecampaign/Models/Enums/Instant.cs` |
| `RootDo` | `src/Activecampaign/Models/RootDo.cs` |
| `MatchAllResponseRootDo` | `src/Activecampaign/Models/MatchAllResponseRootDo.cs` |
| `CreateMatchAllRequestError` | `src/Activecampaign/Errors/CreateMatchAllRequestError.cs` |
| `ErrorResponseRootDo` | `src/Activecampaign/Models/ErrorResponseRootDo.cs` |

### CreateMatchAllRequestWithSegmentId

- **Server group**: `DefaultSegmentsCountHistoryApi`
- **Signature**: `CreateMatchAllRequestWithSegmentId(CreateMatchAllRequestWithSegmentIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SegmentId`
- **Query params (wire ← C#)**: `sort` ← `Sort`, `page` ← `Page`, `page_size` ← `PageSize`, `instant` ← `Instant`
- **Returns**: `MatchAllResponseRootDo`
- **Error**: `ApiException<CreateMatchAllRequestWithSegmentIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseRootDo([NotNullWhen(true)] out ErrorResponseRootDo? value)` [400, 404] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateMatchAllRequestWithSegmentIdRequest` | `src/Activecampaign/Requests/MatchAll/CreateMatchAllRequestWithSegmentIdRequest.cs` |
| `Sort` | `src/Activecampaign/Models/Enums/Sort.cs` |
| `Instant` | `src/Activecampaign/Models/Enums/Instant.cs` |
| `MatchAllResponseRootDo` | `src/Activecampaign/Models/MatchAllResponseRootDo.cs` |
| `CreateMatchAllRequestWithSegmentIdError` | `src/Activecampaign/Errors/CreateMatchAllRequestWithSegmentIdError.cs` |
| `ErrorResponseRootDo` | `src/Activecampaign/Models/ErrorResponseRootDo.cs` |

### FindContactIdByAcPlayload

- **Server group**: `DefaultSegmentsCountHistoryApi`
- **Signature**: `FindContactIdByAcPlayload(FindContactIdByAcPlayloadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SegmentId`, `Body`
- **Query params (wire ← C#)**: `sort` ← `Sort`, `page` ← `Page`, `page_size` ← `PageSize`, `instant` ← `Instant`
- **Returns**: `MatchAllResponseRootDo`
- **Error**: `ApiException<FindContactIdByAcPlayloadError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseRootDo([NotNullWhen(true)] out ErrorResponseRootDo? value)` [400, 404] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `FindContactIdByAcPlayloadRequest` | `src/Activecampaign/Requests/MatchAll/FindContactIdByAcPlayloadRequest.cs` |
| `Sort` | `src/Activecampaign/Models/Enums/Sort.cs` |
| `Instant` | `src/Activecampaign/Models/Enums/Instant.cs` |
| `AdditionalCriteriaRootDo` | `src/Activecampaign/Models/AdditionalCriteriaRootDo.cs` |
| `MatchAllResponseRootDo` | `src/Activecampaign/Models/MatchAllResponseRootDo.cs` |
| `FindContactIdByAcPlayloadError` | `src/Activecampaign/Errors/FindContactIdByAcPlayloadError.cs` |
| `ErrorResponseRootDo` | `src/Activecampaign/Models/ErrorResponseRootDo.cs` |

### GetResultSetById

- **Server group**: `DefaultSegmentsCountHistoryApi`
- **Signature**: `GetResultSetById(GetResultSetByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SegmentId`, `RunId`
- **Query params (wire ← C#)**: `sort` ← `Sort`, `page` ← `Page`, `page_size` ← `PageSize`
- **Returns**: `MatchAllResponseRootDo`
- **Error**: `ApiException<GetResultSetByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseRootDo([NotNullWhen(true)] out ErrorResponseRootDo? value)` [400, 404] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetResultSetByIdRequest` | `src/Activecampaign/Requests/MatchAll/GetResultSetByIdRequest.cs` |
| `Sort` | `src/Activecampaign/Models/Enums/Sort.cs` |
| `MatchAllResponseRootDo` | `src/Activecampaign/Models/MatchAllResponseRootDo.cs` |
| `GetResultSetByIdError` | `src/Activecampaign/Errors/GetResultSetByIdError.cs` |
| `ErrorResponseRootDo` | `src/Activecampaign/Models/ErrorResponseRootDo.cs` |

### GetResultSetByRunId

- **Server group**: `DefaultSegmentsCountHistoryApi`
- **Signature**: `GetResultSetByRunId(GetResultSetByRunIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SegmentId`, `RunId`
- **Query params (wire ← C#)**: `page` ← `Page`, `page_size` ← `PageSize`
- **Returns**: `MatchAllResponseRootDo`
- **Error**: `ApiException<GetResultSetByRunIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseRootDo([NotNullWhen(true)] out ErrorResponseRootDo? value)` [400, 404] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetResultSetByRunIdRequest` | `src/Activecampaign/Requests/MatchAll/GetResultSetByRunIdRequest.cs` |
| `MatchAllResponseRootDo` | `src/Activecampaign/Models/MatchAllResponseRootDo.cs` |
| `GetResultSetByRunIdError` | `src/Activecampaign/Errors/GetResultSetByRunIdError.cs` |
| `ErrorResponseRootDo` | `src/Activecampaign/Models/ErrorResponseRootDo.cs` |

