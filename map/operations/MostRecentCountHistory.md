<!-- Generated file — do not edit; regenerated with the SDK. -->

# MostRecentCountHistory — operations

Accessor: `client.MostRecentCountHistory` · Source: `src/Activecampaign/Api/MostRecentCountHistory.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetRecentCountHistory

- **Server group**: `DefaultSegmentsCountHistoryApi`
- **Signature**: `GetRecentCountHistory(GetRecentCountHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SegmentIds`
- **Query params (wire ← C#)**: `segmentIds` ← `SegmentIds`
- **Returns**: `SegmentCountHistoryResponseRootDo`
- **Error**: `ApiException<GetRecentCountHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseRootDo([NotNullWhen(true)] out ErrorResponseRootDo? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRecentCountHistoryRequest` | `src/Activecampaign/Requests/MostRecentCountHistory/GetRecentCountHistoryRequest.cs` |
| `SegmentCountHistoryResponseRootDo` | `src/Activecampaign/Models/SegmentCountHistoryResponseRootDo.cs` |
| `GetRecentCountHistoryError` | `src/Activecampaign/Errors/GetRecentCountHistoryError.cs` |
| `ErrorResponseRootDo` | `src/Activecampaign/Models/ErrorResponseRootDo.cs` |

