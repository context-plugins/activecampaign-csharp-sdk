<!-- Generated file — do not edit; regenerated with the SDK. -->

# CountHistory — operations

Accessor: `client.CountHistory` · Source: `src/Activecampaign/Api/CountHistory.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetCountHistoryBySegmentId

- **Server group**: `DefaultSegmentsCountHistoryApi`
- **Signature**: `GetCountHistoryBySegmentId(GetCountHistoryBySegmentIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SegmentId`
- **Returns**: `SegmentCountHistoryResponseRootDo`
- **Error**: `ApiException<GetCountHistoryBySegmentIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseRootDo([NotNullWhen(true)] out ErrorResponseRootDo? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCountHistoryBySegmentIdRequest` | `src/Activecampaign/Requests/CountHistory/GetCountHistoryBySegmentIdRequest.cs` |
| `SegmentCountHistoryResponseRootDo` | `src/Activecampaign/Models/SegmentCountHistoryResponseRootDo.cs` |
| `GetCountHistoryBySegmentIdError` | `src/Activecampaign/Errors/GetCountHistoryBySegmentIdError.cs` |
| `ErrorResponseRootDo` | `src/Activecampaign/Models/ErrorResponseRootDo.cs` |

### GetCountHistoryWithTimestamp

- **Server group**: `DefaultSegmentsCountHistoryApi`
- **Signature**: `GetCountHistoryWithTimestamp(GetCountHistoryWithTimestampRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SegmentId`, `Timestamp`
- **Returns**: `SegmentCountHistoryResponseRootDo`
- **Error**: `ApiException<GetCountHistoryWithTimestampError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseRootDo([NotNullWhen(true)] out ErrorResponseRootDo? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCountHistoryWithTimestampRequest` | `src/Activecampaign/Requests/CountHistory/GetCountHistoryWithTimestampRequest.cs` |
| `SegmentCountHistoryResponseRootDo` | `src/Activecampaign/Models/SegmentCountHistoryResponseRootDo.cs` |
| `GetCountHistoryWithTimestampError` | `src/Activecampaign/Errors/GetCountHistoryWithTimestampError.cs` |
| `ErrorResponseRootDo` | `src/Activecampaign/Models/ErrorResponseRootDo.cs` |

