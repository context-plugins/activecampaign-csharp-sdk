<!-- Generated file — do not edit; regenerated with the SDK. -->

# Event — operations

Accessor: `client.Event` · Source: `src/Activecampaign/Api/Event.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### TrackEvent

- **Server group**: `DefaultTrackcmpEventApi`
- **Signature**: `TrackEvent(TrackEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `EventResponse`
- **Error**: `ApiException<TrackEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TrackEventRequest` | `src/Activecampaign/Requests/Event/TrackEventRequest.cs` |
| `EventRequest` | `src/Activecampaign/Models/EventRequest.cs` |
| `EventResponse` | `src/Activecampaign/Models/EventResponse.cs` |
| `TrackEventError` | `src/Activecampaign/Errors/TrackEventError.cs` |

