<!-- Generated file — do not edit; regenerated with the SDK. -->

# SavedSegmentSummaries — operations

Accessor: `client.SavedSegmentSummaries` · Source: `src/Activecampaign/Api/SavedSegmentSummaries.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetSavedSegmentSummaries

- **Auth**: `options.Sec0`
- **Signature**: `GetSavedSegmentSummaries(GetSavedSegmentSummariesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `page` ← `Page`, `page_size` ← `PageSize`, `sort` ← `Sort`, `search` ← `Search`
- **Returns**: `SegmentSummaryRootDoWithData`
- **Error**: `ApiException<GetSavedSegmentSummariesError>` — **Case A (typed)**
- **Error accessors**: `TryGetSegmentSummaryRootDo([NotNullWhen(true)] out SegmentSummaryRootDo? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSavedSegmentSummariesRequest` | `src/Activecampaign/Requests/SavedSegmentSummaries/GetSavedSegmentSummariesRequest.cs` |
| `SortSegmentsSavedSegmentSummariesApi` | `src/Activecampaign/Models/Enums/SortSegmentsSavedSegmentSummariesApi.cs` |
| `SegmentSummaryRootDoWithData` | `src/Activecampaign/Models/SegmentSummaryRootDoWithData.cs` |
| `GetSavedSegmentSummariesError` | `src/Activecampaign/Errors/GetSavedSegmentSummariesError.cs` |
| `SegmentSummaryRootDo` | `src/Activecampaign/Models/SegmentSummaryRootDo.cs` |

### GetSavedSegmentSummariesById

- **Auth**: `options.Sec0`
- **Signature**: `GetSavedSegmentSummariesById(GetSavedSegmentSummariesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SegmentId`
- **Returns**: `SegmentSummaryRootDoWithData`
- **Error**: `ApiException<GetSavedSegmentSummariesByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetSegmentSummaryRootDo([NotNullWhen(true)] out SegmentSummaryRootDo? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSavedSegmentSummariesByIdRequest` | `src/Activecampaign/Requests/SavedSegmentSummaries/GetSavedSegmentSummariesByIdRequest.cs` |
| `SegmentSummaryRootDoWithData` | `src/Activecampaign/Models/SegmentSummaryRootDoWithData.cs` |
| `GetSavedSegmentSummariesByIdError` | `src/Activecampaign/Errors/GetSavedSegmentSummariesByIdError.cs` |
| `SegmentSummaryRootDo` | `src/Activecampaign/Models/SegmentSummaryRootDo.cs` |

