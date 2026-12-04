<!-- Generated file — do not edit; regenerated with the SDK. -->

# Addresses — operations

Accessor: `client.Addresses` · Source: `src/Activecampaign/Api/Addresses.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAnAddress

- **Auth**: `options.ApiToken`
- **Signature**: `CreateAnAddress(CreateAnAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AddressesResponse`
- **Error**: `ApiException<CreateAnAddressError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAnAddressRequest` | `src/Activecampaign/Requests/Addresses/CreateAnAddressRequest.cs` |
| `AddressesRequest` | `src/Activecampaign/Models/AddressesRequest.cs` |
| `AddressesResponse` | `src/Activecampaign/Models/AddressesResponse.cs` |
| `CreateAnAddressError` | `src/Activecampaign/Errors/CreateAnAddressError.cs` |

### DeleteAnAddress

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteAnAddress(DeleteAnAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteAnAddressError>` — **Case A (typed)**
- **Error accessors**: `TryGetAddresses404ErrorModel([NotNullWhen(true)] out Addresses404ErrorModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAnAddressRequest` | `src/Activecampaign/Requests/Addresses/DeleteAnAddressRequest.cs` |
| `DeleteAnAddressError` | `src/Activecampaign/Errors/DeleteAnAddressError.cs` |
| `Addresses404ErrorModel` | `src/Activecampaign/Models/Addresses404ErrorModel.cs` |

### DeleteAnAddressgroup

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteAnAddressgroup(DeleteAnAddressgroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteAnAddressgroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetAddressGroups404ErrorDeleteAnAddressgroup([NotNullWhen(true)] out AddressGroups404ErrorDeleteAnAddressgroup? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAnAddressgroupRequest` | `src/Activecampaign/Requests/Addresses/DeleteAnAddressgroupRequest.cs` |
| `DeleteAnAddressgroupError` | `src/Activecampaign/Errors/DeleteAnAddressgroupError.cs` |
| `AddressGroups404ErrorDeleteAnAddressgroup` | `src/Activecampaign/Models/AddressGroups404ErrorDeleteAnAddressgroup.cs` |

### DeleteAnAddresslist

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteAnAddresslist(DeleteAnAddresslistRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteAnAddresslistError>` — **Case A (typed)**
- **Error accessors**: `TryGetAddressLists404ErrorDeleteAnAddresslist([NotNullWhen(true)] out AddressLists404ErrorDeleteAnAddresslist? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAnAddresslistRequest` | `src/Activecampaign/Requests/Addresses/DeleteAnAddresslistRequest.cs` |
| `DeleteAnAddresslistError` | `src/Activecampaign/Errors/DeleteAnAddresslistError.cs` |
| `AddressLists404ErrorDeleteAnAddresslist` | `src/Activecampaign/Models/AddressLists404ErrorDeleteAnAddresslist.cs` |

### ListAllAddresses

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllAddresses(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AddressesResponseListAllAddresses`
- **Error**: `ApiException<ListAllAddressesError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddressesResponseListAllAddresses` | `src/Activecampaign/Models/AddressesResponseListAllAddresses.cs` |
| `ListAllAddressesError` | `src/Activecampaign/Errors/ListAllAddressesError.cs` |

### RetrieveAnAddress

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveAnAddress(RetrieveAnAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AddressesResponseRetrieveAnAddress`
- **Error**: `ApiException<RetrieveAnAddressError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveAnAddressRequest` | `src/Activecampaign/Requests/Addresses/RetrieveAnAddressRequest.cs` |
| `AddressesResponseRetrieveAnAddress` | `src/Activecampaign/Models/AddressesResponseRetrieveAnAddress.cs` |
| `RetrieveAnAddressError` | `src/Activecampaign/Errors/RetrieveAnAddressError.cs` |

### UpdateAnAddress

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateAnAddress(UpdateAnAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AddressesResponseUpdateAnAddress`
- **Error**: `ApiException<UpdateAnAddressError>` — **Case A (typed)**
- **Error accessors**: `TryGetAddresses404ErrorModel([NotNullWhen(true)] out Addresses404ErrorModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAnAddressRequest` | `src/Activecampaign/Requests/Addresses/UpdateAnAddressRequest.cs` |
| `AddressesRequest` | `src/Activecampaign/Models/AddressesRequest.cs` |
| `AddressesResponseUpdateAnAddress` | `src/Activecampaign/Models/AddressesResponseUpdateAnAddress.cs` |
| `UpdateAnAddressError` | `src/Activecampaign/Errors/UpdateAnAddressError.cs` |
| `Addresses404ErrorModel` | `src/Activecampaign/Models/Addresses404ErrorModel.cs` |

