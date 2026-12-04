<!-- Generated file — do not edit; regenerated with the SDK. -->

# Personalizations — operations

Accessor: `client.Personalizations` · Source: `src/Activecampaign/Api/Personalizations.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BulkDeleteVariables

- **Auth**: `options.ApiToken`
- **Signature**: `BulkDeleteVariables(BulkDeleteVariablesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `ids` ← `Ids`
- **Returns**: `JsonElement`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `BulkDeleteVariablesRequest` | `src/Activecampaign/Requests/Personalizations/BulkDeleteVariablesRequest.cs` |

### CreateVariable

- **Auth**: `options.ApiToken`
- **Signature**: `CreateVariable(CreateVariableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `PersonalizationsResponseCreateVariable`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateVariableRequest` | `src/Activecampaign/Requests/Personalizations/CreateVariableRequest.cs` |
| `PersonalizationsRequest` | `src/Activecampaign/Models/PersonalizationsRequest.cs` |
| `PersonalizationsResponseCreateVariable` | `src/Activecampaign/Models/PersonalizationsResponseCreateVariable.cs` |

### DeleteVariable

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteVariable(DeleteVariableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VariableId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteVariableError>` — **Case A (typed)**
- **Error accessors**: `TryGetPersonalizations400ErrorDeleteVariable([NotNullWhen(true)] out Personalizations400ErrorDeleteVariable? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteVariableRequest` | `src/Activecampaign/Requests/Personalizations/DeleteVariableRequest.cs` |
| `DeleteVariableError` | `src/Activecampaign/Errors/DeleteVariableError.cs` |
| `Personalizations400ErrorDeleteVariable` | `src/Activecampaign/Models/Personalizations400ErrorDeleteVariable.cs` |

### EditVariable

- **Auth**: `options.ApiToken`
- **Signature**: `EditVariable(EditVariableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VariableId`
- **Returns**: `PersonalizationsResponseEditVariable`
- **Error**: `ApiException<EditVariableError>` — **Case A (typed)**
- **Error accessors**: `TryGetPersonalizations404ErrorModel([NotNullWhen(true)] out Personalizations404ErrorModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EditVariableRequest` | `src/Activecampaign/Requests/Personalizations/EditVariableRequest.cs` |
| `PersonalizationsRequest` | `src/Activecampaign/Models/PersonalizationsRequest.cs` |
| `PersonalizationsResponseEditVariable` | `src/Activecampaign/Models/PersonalizationsResponseEditVariable.cs` |
| `EditVariableError` | `src/Activecampaign/Errors/EditVariableError.cs` |
| `Personalizations404ErrorModel` | `src/Activecampaign/Models/Personalizations404ErrorModel.cs` |

### GetPersonalizationIdLock

- **Auth**: `options.ApiToken`
- **Signature**: `GetPersonalizationIdLock(GetPersonalizationIdLockRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VariableId`
- **Returns**: `PersonalizationsLockResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetPersonalizationIdLockRequest` | `src/Activecampaign/Requests/Personalizations/GetPersonalizationIdLockRequest.cs` |
| `PersonalizationsLockResponse` | `src/Activecampaign/Models/PersonalizationsLockResponse.cs` |

### ListVariables

- **Auth**: `options.ApiToken`
- **Signature**: `ListVariables(ListVariablesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `orders[format]` ← `OrdersFormat`, `orders[tag]` ← `OrdersTag`, `orders[name]` ← `OrdersName`, `orders[content]` ← `OrdersContent`, `filter[name]` ← `FilterName`, `filter[tag]` ← `FilterTag`, `filter[listName]` ← `FilterListName`, `filter[content]` ← `FilterContent`, `filter[format]` ← `FilterFormat`, `limit` ← `Limit`
- **Returns**: `PersonalizationsResponse`
- **Error**: `ApiException<ListVariablesError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListVariablesRequest` | `src/Activecampaign/Requests/Personalizations/ListVariablesRequest.cs` |
| `PersonalizationsResponse` | `src/Activecampaign/Models/PersonalizationsResponse.cs` |
| `ListVariablesError` | `src/Activecampaign/Errors/ListVariablesError.cs` |

### PatchNewEndpoint

- **Auth**: `options.ApiToken`
- **Signature**: `PatchNewEndpoint(PatchNewEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VariableId`
- **Returns**: `PersonalizationsUnlockResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `PatchNewEndpointRequest` | `src/Activecampaign/Requests/Personalizations/PatchNewEndpointRequest.cs` |
| `PersonalizationsUnlockResponse` | `src/Activecampaign/Models/PersonalizationsUnlockResponse.cs` |

### RetrieveVariable

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveVariable(RetrieveVariableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VariableId`
- **Returns**: `PersonalizationsResponseRetrieveVariable`
- **Error**: `ApiException<RetrieveVariableError>` — **Case A (typed)**
- **Error accessors**: `TryGetPersonalizations404ErrorModel([NotNullWhen(true)] out Personalizations404ErrorModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveVariableRequest` | `src/Activecampaign/Requests/Personalizations/RetrieveVariableRequest.cs` |
| `PersonalizationsResponseRetrieveVariable` | `src/Activecampaign/Models/PersonalizationsResponseRetrieveVariable.cs` |
| `RetrieveVariableError` | `src/Activecampaign/Errors/RetrieveVariableError.cs` |
| `Personalizations404ErrorModel` | `src/Activecampaign/Models/Personalizations404ErrorModel.cs` |

