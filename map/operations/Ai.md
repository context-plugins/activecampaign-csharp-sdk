<!-- Generated file — do not edit; regenerated with the SDK. -->

# Ai — operations

Accessor: `client.Ai` · Source: `src/Activecampaign/Api/Ai.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAiBroadcast

- **Auth**: `options.Sec0`
- **Signature**: `CreateAiBroadcast(CreateAiBroadcastRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `AiBroadcastResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateAiBroadcastRequest` | `src/Activecampaign/Requests/Ai/CreateAiBroadcastRequest.cs` |
| `AiBroadcastRequest` | `src/Activecampaign/Models/AiBroadcastRequest.cs` |
| `AiBroadcastResponse` | `src/Activecampaign/Models/AiBroadcastResponse.cs` |

### GetAiBroadcastStatus

- **Auth**: `options.Sec0`
- **Signature**: `GetAiBroadcastStatus(GetAiBroadcastStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AiBroadcastStatus`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetAiBroadcastStatusRequest` | `src/Activecampaign/Requests/Ai/GetAiBroadcastStatusRequest.cs` |
| `AiBroadcastStatus` | `src/Activecampaign/Models/AiBroadcastStatus.cs` |

### UpdateAiBroadcast

- **Auth**: `options.Sec0`
- **Signature**: `UpdateAiBroadcast(UpdateAiBroadcastRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `AiBroadcastResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateAiBroadcastRequest` | `src/Activecampaign/Requests/Ai/UpdateAiBroadcastRequest.cs` |
| `AiBroadcastUpdateRequest` | `src/Activecampaign/Models/AiBroadcastUpdateRequest.cs` |
| `AiBroadcastResponse` | `src/Activecampaign/Models/AiBroadcastResponse.cs` |

