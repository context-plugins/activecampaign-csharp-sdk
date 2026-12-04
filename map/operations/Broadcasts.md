<!-- Generated file — do not edit; regenerated with the SDK. -->

# Broadcasts — operations

Accessor: `client.Broadcasts` · Source: `src/Activecampaign/Api/Broadcasts.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateBroadcast

- **Auth**: `options.Sec0`
- **Signature**: `CreateBroadcast(CreateBroadcastRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `BroadcastMessage`
- **Error**: `ApiException<CreateBroadcastError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateBroadcastRequest` | `src/Activecampaign/Requests/Broadcasts/CreateBroadcastRequest.cs` |
| `BroadcastCreateRequest` | `src/Activecampaign/Models/BroadcastCreateRequest.cs` |
| `BroadcastMessage` | `src/Activecampaign/Models/BroadcastMessage.cs` |
| `CreateBroadcastError` | `src/Activecampaign/Errors/CreateBroadcastError.cs` |

### DeleteBroadcast

- **Auth**: `options.Sec0`
- **Signature**: `DeleteBroadcast(DeleteBroadcastRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `BroadcastMessage`
- **Error**: `ApiException<DeleteBroadcastError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteBroadcastRequest` | `src/Activecampaign/Requests/Broadcasts/DeleteBroadcastRequest.cs` |
| `BroadcastMessage` | `src/Activecampaign/Models/BroadcastMessage.cs` |
| `DeleteBroadcastError` | `src/Activecampaign/Errors/DeleteBroadcastError.cs` |

### GetBroadcast

- **Auth**: `options.Sec0`
- **Signature**: `GetBroadcast(GetBroadcastRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `BroadcastMessage`
- **Error**: `ApiException<GetBroadcastError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBroadcastRequest` | `src/Activecampaign/Requests/Broadcasts/GetBroadcastRequest.cs` |
| `BroadcastMessage` | `src/Activecampaign/Models/BroadcastMessage.cs` |
| `GetBroadcastError` | `src/Activecampaign/Errors/GetBroadcastError.cs` |

### ListBroadcastLists

- **Auth**: `options.Sec0`
- **Signature**: `ListBroadcastLists(ListBroadcastListsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `offset` ← `Offset`, `limit` ← `Limit`, `filters[name]` ← `FiltersName`
- **Returns**: `BroadcastListsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListBroadcastListsRequest` | `src/Activecampaign/Requests/Broadcasts/ListBroadcastListsRequest.cs` |
| `BroadcastListsResponse` | `src/Activecampaign/Models/BroadcastListsResponse.cs` |

### ListBroadcasts

- **Auth**: `options.Sec0`
- **Signature**: `ListBroadcasts(ListBroadcastsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `offset` ← `Offset`, `limit` ← `Limit`, `filters[name]` ← `FiltersName`, `filters[status]` ← `FiltersStatus`, `filters[type]` ← `FiltersType`, `orders[field]` ← `OrdersField`, `start_date` ← `StartDate`, `end_date` ← `EndDate`
- **Returns**: `BroadcastListResponse`
- **Error**: `ApiException<ListBroadcastsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBroadcastsRequest` | `src/Activecampaign/Requests/Broadcasts/ListBroadcastsRequest.cs` |
| `FiltersStatus` | `src/Activecampaign/Models/Enums/FiltersStatus.cs` |
| `OrdersField` | `src/Activecampaign/Models/Enums/OrdersField.cs` |
| `BroadcastListResponse` | `src/Activecampaign/Models/BroadcastListResponse.cs` |
| `ListBroadcastsError` | `src/Activecampaign/Errors/ListBroadcastsError.cs` |

### UpdateBroadcast

- **Auth**: `options.Sec0`
- **Signature**: `UpdateBroadcast(UpdateBroadcastRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `BroadcastMessage`
- **Error**: `ApiException<UpdateBroadcastError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateBroadcastRequest` | `src/Activecampaign/Requests/Broadcasts/UpdateBroadcastRequest.cs` |
| `BroadcastUpdateRequest` | `src/Activecampaign/Models/BroadcastUpdateRequest.cs` |
| `BroadcastMessage` | `src/Activecampaign/Models/BroadcastMessage.cs` |
| `UpdateBroadcastError` | `src/Activecampaign/Errors/UpdateBroadcastError.cs` |

