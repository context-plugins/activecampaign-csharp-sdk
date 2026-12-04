<!-- Generated file — do not edit; regenerated with the SDK. -->

# Failures — operations

Accessor: `client.Failures` · Source: `src/Activecampaign/Api/Failures.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetBroadcastFailures

- **Auth**: `options.Sec0`
- **Signature**: `GetBroadcastFailures(GetBroadcastFailuresRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BroadcastId`
- **Query params (wire ← C#)**: `start_date` ← `StartDate`, `end_date` ← `EndDate`
- **Returns**: `FailureDetailsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetBroadcastFailuresRequest` | `src/Activecampaign/Requests/Failures/GetBroadcastFailuresRequest.cs` |
| `FailureDetailsResponse` | `src/Activecampaign/Models/FailureDetailsResponse.cs` |

