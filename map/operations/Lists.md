<!-- Generated file — do not edit; regenerated with the SDK. -->

# Lists — operations

Accessor: `client.Lists` · Source: `src/Activecampaign/Api/Lists.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAListGroupPermission

- **Auth**: `options.ApiToken`
- **Signature**: `CreateAListGroupPermission(CreateAListGroupPermissionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListGroupsResponse`
- **Error**: `ApiException<CreateAListGroupPermissionError>` — **Case A (typed)**
- **Error accessors**: `TryGetListGroups403ErrorCreateAListGroupPermission([NotNullWhen(true)] out ListGroups403ErrorCreateAListGroupPermission? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAListGroupPermissionRequest` | `src/Activecampaign/Requests/Lists/CreateAListGroupPermissionRequest.cs` |
| `ListGroupsRequest` | `src/Activecampaign/Models/ListGroupsRequest.cs` |
| `ListGroupsResponse` | `src/Activecampaign/Models/ListGroupsResponse.cs` |
| `CreateAListGroupPermissionError` | `src/Activecampaign/Errors/CreateAListGroupPermissionError.cs` |
| `ListGroups403ErrorCreateAListGroupPermission` | `src/Activecampaign/Models/ListGroups403ErrorCreateAListGroupPermission.cs` |

### CreateNewList

- **Auth**: `options.ApiToken`
- **Signature**: `CreateNewList(CreateNewListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListsResponse`
- **Error**: `ApiException<CreateNewListError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetLists403ErrorModel([NotNullWhen(true)] out Lists403ErrorModel? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateNewListRequest` | `src/Activecampaign/Requests/Lists/CreateNewListRequest.cs` |
| `ListsRequest` | `src/Activecampaign/Models/ListsRequest.cs` |
| `ListsResponse` | `src/Activecampaign/Models/ListsResponse.cs` |
| `CreateNewListError` | `src/Activecampaign/Errors/CreateNewListError.cs` |
| `Lists403ErrorModel` | `src/Activecampaign/Models/Lists403ErrorModel.cs` |

### DeleteAList

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteAList(DeleteAListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteAListError>` — **Case A (typed)**
- **Error accessors**: `TryGetLists403ErrorDeleteAListModel([NotNullWhen(true)] out Lists403ErrorDeleteAListModel? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAListRequest` | `src/Activecampaign/Requests/Lists/DeleteAListRequest.cs` |
| `DeleteAListError` | `src/Activecampaign/Errors/DeleteAListError.cs` |
| `Lists403ErrorDeleteAListModel` | `src/Activecampaign/Models/Lists403ErrorDeleteAListModel.cs` |

### ExclusionsRetrieveAList

- **Auth**: `options.ApiToken`
- **Signature**: `ExclusionsRetrieveAList(ExclusionsRetrieveAListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `filters[matchPhrase]` ← `FiltersMatchPhrase`, `filters[lists]` ← `FiltersLists`, `orders[matchPhrase]` ← `OrdersMatchPhrase`, `orders[lists]` ← `OrdersLists`
- **Returns**: `ListsExclusionsResponseExclusionsRetrieveAList`
- **Error**: `ApiException<ExclusionsRetrieveAListError>` — **Case A (typed)**
- **Error accessors**: `TryGetListsExclusions422ErrorModel([NotNullWhen(true)] out ListsExclusions422ErrorModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExclusionsRetrieveAListRequest` | `src/Activecampaign/Requests/Lists/ExclusionsRetrieveAListRequest.cs` |
| `OrdersMatchPhrase` | `src/Activecampaign/Models/Enums/OrdersMatchPhrase.cs` |
| `OrdersLists` | `src/Activecampaign/Models/Enums/OrdersLists.cs` |
| `ListsExclusionsResponseExclusionsRetrieveAList` | `src/Activecampaign/Models/ListsExclusionsResponseExclusionsRetrieveAList.cs` |
| `ExclusionsRetrieveAListError` | `src/Activecampaign/Errors/ExclusionsRetrieveAListError.cs` |
| `ListsExclusions422ErrorModel` | `src/Activecampaign/Models/ListsExclusions422ErrorModel.cs` |

### ExclusionsRetrieveAnExclusion

- **Auth**: `options.ApiToken`
- **Signature**: `ExclusionsRetrieveAnExclusion(ExclusionsRetrieveAnExclusionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ListsExclusionsResponse`
- **Error**: `ApiException<ExclusionsRetrieveAnExclusionError>` — **Case A (typed)**
- **Error accessors**: `TryGetListsExclusions404ErrorModel([NotNullWhen(true)] out ListsExclusions404ErrorModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExclusionsRetrieveAnExclusionRequest` | `src/Activecampaign/Requests/Lists/ExclusionsRetrieveAnExclusionRequest.cs` |
| `ListsExclusionsResponse` | `src/Activecampaign/Models/ListsExclusionsResponse.cs` |
| `ExclusionsRetrieveAnExclusionError` | `src/Activecampaign/Errors/ExclusionsRetrieveAnExclusionError.cs` |
| `ListsExclusions404ErrorModel` | `src/Activecampaign/Models/ListsExclusions404ErrorModel.cs` |

### RetrieveAList

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveAList(RetrieveAListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ListsResponseRetrieveAList`
- **Error**: `ApiException<RetrieveAListError>` — **Case A (typed)**
- **Error accessors**: `TryGetLists403ErrorModel([NotNullWhen(true)] out Lists403ErrorModel? value)` [403] · `TryGetLists404ErrorRetrieveAList([NotNullWhen(true)] out Lists404ErrorRetrieveAList? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveAListRequest` | `src/Activecampaign/Requests/Lists/RetrieveAListRequest.cs` |
| `ListsResponseRetrieveAList` | `src/Activecampaign/Models/ListsResponseRetrieveAList.cs` |
| `RetrieveAListError` | `src/Activecampaign/Errors/RetrieveAListError.cs` |
| `Lists403ErrorModel` | `src/Activecampaign/Models/Lists403ErrorModel.cs` |
| `Lists404ErrorRetrieveAList` | `src/Activecampaign/Models/Lists404ErrorRetrieveAList.cs` |

### RetrieveAllLists

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveAllLists(RetrieveAllListsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `filters[name]` ← `FiltersName`, `limit` ← `Limit`, `filters[name][<operator>]` ← `FiltersNameOperator`, `orders[name]` ← `OrdersName`
- **Returns**: `ListsResponseRetrieveAllLists`
- **Error**: `ApiException<RetrieveAllListsError>` — **Case A (typed)**
- **Error accessors**: `TryGetLists403ErrorModel([NotNullWhen(true)] out Lists403ErrorModel? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveAllListsRequest` | `src/Activecampaign/Requests/Lists/RetrieveAllListsRequest.cs` |
| `ListsResponseRetrieveAllLists` | `src/Activecampaign/Models/ListsResponseRetrieveAllLists.cs` |
| `RetrieveAllListsError` | `src/Activecampaign/Errors/RetrieveAllListsError.cs` |
| `Lists403ErrorModel` | `src/Activecampaign/Models/Lists403ErrorModel.cs` |

### UpdateAnExclusion

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateAnExclusion(UpdateAnExclusionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ListsExclusionsResponse`
- **Error**: `ApiException<UpdateAnExclusionError>` — **Case A (typed)**
- **Error accessors**: `TryGetListsExclusions403ErrorUpdateAnExclusion([NotNullWhen(true)] out ListsExclusions403ErrorUpdateAnExclusion? value)` [403] · `TryGetListsExclusions404ErrorModel([NotNullWhen(true)] out ListsExclusions404ErrorModel? value)` [404] · `TryGetListsExclusions422ErrorModel([NotNullWhen(true)] out ListsExclusions422ErrorModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAnExclusionRequest` | `src/Activecampaign/Requests/Lists/UpdateAnExclusionRequest.cs` |
| `ListsExclusionsRequest` | `src/Activecampaign/Models/ListsExclusionsRequest.cs` |
| `ListsExclusionsResponse` | `src/Activecampaign/Models/ListsExclusionsResponse.cs` |
| `UpdateAnExclusionError` | `src/Activecampaign/Errors/UpdateAnExclusionError.cs` |
| `ListsExclusions403ErrorUpdateAnExclusion` | `src/Activecampaign/Models/ListsExclusions403ErrorUpdateAnExclusion.cs` |
| `ListsExclusions404ErrorModel` | `src/Activecampaign/Models/ListsExclusions404ErrorModel.cs` |
| `ListsExclusions422ErrorModel` | `src/Activecampaign/Models/ListsExclusions422ErrorModel.cs` |

