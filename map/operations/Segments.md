<!-- Generated file — do not edit; regenerated with the SDK. -->

# Segments — operations

Accessor: `client.Segments` · Source: `src/Activecampaign/Api/Segments.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSegment

- **Auth**: `options.Sec0`
- **Signature**: `CreateSegment(CreateSegmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `RootSuccessDo`
- **Error**: `ApiException<CreateSegmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetRootErrorDo([NotNullWhen(true)] out RootErrorDo? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSegmentRequest` | `src/Activecampaign/Requests/Segments/CreateSegmentRequest.cs` |
| `RootSuccessDo` | `src/Activecampaign/Models/RootSuccessDo.cs` |
| `CreateSegmentError` | `src/Activecampaign/Errors/CreateSegmentError.cs` |
| `RootErrorDo` | `src/Activecampaign/Models/RootErrorDo.cs` |

### DeleteSegment

- **Auth**: `options.Sec0`
- **Signature**: `DeleteSegment(DeleteSegmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SegmentId`
- **Returns**: `RootSuccessDo`
- **Error**: `ApiException<DeleteSegmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSegmentRequest` | `src/Activecampaign/Requests/Segments/DeleteSegmentRequest.cs` |
| `RootSuccessDo` | `src/Activecampaign/Models/RootSuccessDo.cs` |
| `DeleteSegmentError` | `src/Activecampaign/Errors/DeleteSegmentError.cs` |

### GetSegmentHistoric

- **Auth**: `options.Sec0`
- **Signature**: `GetSegmentHistoric(GetSegmentHistoricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SegmentId`, `Timestamp`
- **Returns**: `RootSuccessDo`
- **Error**: `ApiException<GetSegmentHistoricError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSegmentHistoricRequest` | `src/Activecampaign/Requests/Segments/GetSegmentHistoricRequest.cs` |
| `RootSuccessDo` | `src/Activecampaign/Models/RootSuccessDo.cs` |
| `GetSegmentHistoricError` | `src/Activecampaign/Errors/GetSegmentHistoricError.cs` |

### RetrieveSegment

- **Auth**: `options.Sec0`
- **Signature**: `RetrieveSegment(RetrieveSegmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SegmentId`
- **Returns**: `RootSuccessDo`
- **Error**: `ApiException<RetrieveSegmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveSegmentRequest` | `src/Activecampaign/Requests/Segments/RetrieveSegmentRequest.cs` |
| `RootSuccessDo` | `src/Activecampaign/Models/RootSuccessDo.cs` |
| `RetrieveSegmentError` | `src/Activecampaign/Errors/RetrieveSegmentError.cs` |

### SegmentRevertToHistory

- **Auth**: `options.Sec0`
- **Signature**: `SegmentRevertToHistory(SegmentRevertToHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SegmentId`, `Timestamp`
- **Returns**: `RootSuccessDo`
- **Error**: `ApiException<SegmentRevertToHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SegmentRevertToHistoryRequest` | `src/Activecampaign/Requests/Segments/SegmentRevertToHistoryRequest.cs` |
| `RootSuccessDo` | `src/Activecampaign/Models/RootSuccessDo.cs` |
| `SegmentRevertToHistoryError` | `src/Activecampaign/Errors/SegmentRevertToHistoryError.cs` |

### UpdateSegment

- **Auth**: `options.Sec0`
- **Signature**: `UpdateSegment(UpdateSegmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SegmentId`, `Body`
- **Returns**: `RootSuccessDo`
- **Error**: `ApiException<UpdateSegmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSegmentRequest` | `src/Activecampaign/Requests/Segments/UpdateSegmentRequest.cs` |
| `RootSuccessDo` | `src/Activecampaign/Models/RootSuccessDo.cs` |
| `UpdateSegmentError` | `src/Activecampaign/Errors/UpdateSegmentError.cs` |

