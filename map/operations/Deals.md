<!-- Generated file — do not edit; regenerated with the SDK. -->

# Deals — operations

Accessor: `client.Deals` · Source: `src/Activecampaign/Api/Deals.cs` · 47 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BulkCreateACustomDealFieldValue

- **Auth**: `options.ApiToken`
- **Signature**: `BulkCreateACustomDealFieldValue(BulkCreateACustomDealFieldValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DealCustomFieldDataBulkCreateResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `BulkCreateACustomDealFieldValueRequest` | `src/Activecampaign/Requests/Deals/BulkCreateACustomDealFieldValueRequest.cs` |
| `DealCustomFieldDataBulkCreateRequest` | `src/Activecampaign/Models/DealCustomFieldDataBulkCreateRequest.cs` |
| `DealCustomFieldDataBulkCreateResponse` | `src/Activecampaign/Models/DealCustomFieldDataBulkCreateResponse.cs` |

### BulkUpdateACustomFieldValue

- **Auth**: `options.ApiToken`
- **Signature**: `BulkUpdateACustomFieldValue(BulkUpdateACustomFieldValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DealCustomFieldDataBulkUpdateResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `BulkUpdateACustomFieldValueRequest` | `src/Activecampaign/Requests/Deals/BulkUpdateACustomFieldValueRequest.cs` |
| `DealCustomFieldDataBulkUpdateRequest` | `src/Activecampaign/Models/DealCustomFieldDataBulkUpdateRequest.cs` |
| `DealCustomFieldDataBulkUpdateResponse` | `src/Activecampaign/Models/DealCustomFieldDataBulkUpdateResponse.cs` |

### BulkUpdateDealOwners

- **Auth**: `options.ApiToken`
- **Signature**: `BulkUpdateDealOwners(BulkUpdateDealOwnersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DealsBulkUpdateResponse`
- **Error**: `ApiException<BulkUpdateDealOwnersError>` — **Case A (typed)**
- **Error accessors**: `TryGetDealsBulkUpdate422ErrorBulkUpdateDealOwners([NotNullWhen(true)] out DealsBulkUpdate422ErrorBulkUpdateDealOwners? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BulkUpdateDealOwnersRequest` | `src/Activecampaign/Requests/Deals/BulkUpdateDealOwnersRequest.cs` |
| `DealsBulkUpdateRequest` | `src/Activecampaign/Models/DealsBulkUpdateRequest.cs` |
| `DealsBulkUpdateResponse` | `src/Activecampaign/Models/DealsBulkUpdateResponse.cs` |
| `BulkUpdateDealOwnersError` | `src/Activecampaign/Errors/BulkUpdateDealOwnersError.cs` |
| `DealsBulkUpdate422ErrorBulkUpdateDealOwners` | `src/Activecampaign/Models/DealsBulkUpdate422ErrorBulkUpdateDealOwners.cs` |

### CreateADealNew

- **Auth**: `options.ApiToken`
- **Signature**: `CreateADealNew(CreateADealNewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<CreateADealNewError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateADealNewRequest` | `src/Activecampaign/Requests/Deals/CreateADealNewRequest.cs` |
| `DealsRequest` | `src/Activecampaign/Models/DealsRequest.cs` |
| `CreateADealNewError` | `src/Activecampaign/Errors/CreateADealNewError.cs` |

### CreateADealNote

- **Auth**: `options.ApiToken`
- **Signature**: `CreateADealNote(CreateADealNoteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `DealsNotesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateADealNoteRequest` | `src/Activecampaign/Requests/Deals/CreateADealNoteRequest.cs` |
| `DealsNotesRequest` | `src/Activecampaign/Models/DealsNotesRequest.cs` |
| `DealsNotesResponse` | `src/Activecampaign/Models/DealsNotesResponse.cs` |

### CreateADealRole

- **Auth**: `options.ApiToken`
- **Signature**: `CreateADealRole(CreateADealRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DealRolesResponseCreateADealRole`
- **Error**: `ApiException<CreateADealRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateADealRoleRequest` | `src/Activecampaign/Requests/Deals/CreateADealRoleRequest.cs` |
| `DealRolesRequest` | `src/Activecampaign/Models/DealRolesRequest.cs` |
| `DealRolesResponseCreateADealRole` | `src/Activecampaign/Models/DealRolesResponseCreateADealRole.cs` |
| `CreateADealRoleError` | `src/Activecampaign/Errors/CreateADealRoleError.cs` |

### CreateADealStage

- **Auth**: `options.ApiToken`
- **Signature**: `CreateADealStage(CreateADealStageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `reorder` ← `Reorder`
- **Returns**: `DealStagesResponse`
- **Error**: `ApiException<CreateADealStageError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateADealStageRequest` | `src/Activecampaign/Requests/Deals/CreateADealStageRequest.cs` |
| `DealStagesRequest` | `src/Activecampaign/Models/DealStagesRequest.cs` |
| `DealStagesResponse` | `src/Activecampaign/Models/DealStagesResponse.cs` |
| `CreateADealStageError` | `src/Activecampaign/Errors/CreateADealStageError.cs` |

### CreateADealTaskType

- **Auth**: `options.ApiToken`
- **Signature**: `CreateADealTaskType(CreateADealTaskTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DealTasktypesResponse`
- **Error**: `ApiException<CreateADealTaskTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateADealTaskTypeRequest` | `src/Activecampaign/Requests/Deals/CreateADealTaskTypeRequest.cs` |
| `DealTasktypesRequest` | `src/Activecampaign/Models/DealTasktypesRequest.cs` |
| `DealTasktypesResponse` | `src/Activecampaign/Models/DealTasktypesResponse.cs` |
| `CreateADealTaskTypeError` | `src/Activecampaign/Errors/CreateADealTaskTypeError.cs` |

### CreateAPipeline

- **Auth**: `options.ApiToken`
- **Signature**: `CreateAPipeline(CreateAPipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DealGroupsResponse`
- **Error**: `ApiException<CreateAPipelineError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAPipelineRequest` | `src/Activecampaign/Requests/Deals/CreateAPipelineRequest.cs` |
| `DealGroupsRequest` | `src/Activecampaign/Models/DealGroupsRequest.cs` |
| `DealGroupsResponse` | `src/Activecampaign/Models/DealGroupsResponse.cs` |
| `CreateAPipelineError` | `src/Activecampaign/Errors/CreateAPipelineError.cs` |

### CreateCustomDealFieldMeta

- **Auth**: `options.ApiToken`
- **Signature**: `CreateCustomDealFieldMeta(CreateCustomDealFieldMetaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DealCustomFieldMetaResponse`
- **Error**: `ApiException<CreateCustomDealFieldMetaError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCustomDealFieldMetaRequest` | `src/Activecampaign/Requests/Deals/CreateCustomDealFieldMetaRequest.cs` |
| `DealCustomFieldMetaRequest` | `src/Activecampaign/Models/DealCustomFieldMetaRequest.cs` |
| `DealCustomFieldMetaResponse` | `src/Activecampaign/Models/DealCustomFieldMetaResponse.cs` |
| `CreateCustomDealFieldMetaError` | `src/Activecampaign/Errors/CreateCustomDealFieldMetaError.cs` |

### CreateCustomDealFieldValue

- **Auth**: `options.ApiToken`
- **Signature**: `CreateCustomDealFieldValue(CreateCustomDealFieldValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DealCustomFieldDataResponse`
- **Error**: `ApiException<CreateCustomDealFieldValueError>` — **Case A (typed)**
- **Error accessors**: `TryGetDealCustomFieldDataResponseCreateCustomDealFieldValueOneOf([NotNullWhen(true)] out DealCustomFieldDataResponseCreateCustomDealFieldValueOneOf? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCustomDealFieldValueRequest` | `src/Activecampaign/Requests/Deals/CreateCustomDealFieldValueRequest.cs` |
| `DealCustomFieldDataRequest` | `src/Activecampaign/Models/DealCustomFieldDataRequest.cs` |
| `DealCustomFieldDataResponse` | `src/Activecampaign/Models/DealCustomFieldDataResponse.cs` |
| `CreateCustomDealFieldValueError` | `src/Activecampaign/Errors/CreateCustomDealFieldValueError.cs` |
| `DealCustomFieldDataResponseCreateCustomDealFieldValueOneOf` | `src/Activecampaign/Models/AnyOf/DealCustomFieldDataResponseCreateCustomDealFieldValueOneOf.cs` |

### CreateTask

- **Auth**: `options.ApiToken`
- **Signature**: `CreateTask(CreateTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<CreateTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateTaskRequest` | `src/Activecampaign/Requests/Deals/CreateTaskRequest.cs` |
| `DealTasksRequest` | `src/Activecampaign/Models/DealTasksRequest.cs` |
| `CreateTaskError` | `src/Activecampaign/Errors/CreateTaskError.cs` |

### DeleteACustomDealFieldData

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteACustomDealFieldData(DeleteACustomDealFieldDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `DealCustomFieldDataResponseDeleteACustomDealFieldData`
- **Error**: `ApiException<DeleteACustomDealFieldDataError>` — **Case A (typed)**
- **Error accessors**: `TryGetDealCustomFieldData404ErrorModel([NotNullWhen(true)] out DealCustomFieldData404ErrorModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteACustomDealFieldDataRequest` | `src/Activecampaign/Requests/Deals/DeleteACustomDealFieldDataRequest.cs` |
| `DealCustomFieldDataResponseDeleteACustomDealFieldData` | `src/Activecampaign/Models/DealCustomFieldDataResponseDeleteACustomDealFieldData.cs` |
| `DeleteACustomDealFieldDataError` | `src/Activecampaign/Errors/DeleteACustomDealFieldDataError.cs` |
| `DealCustomFieldData404ErrorModel` | `src/Activecampaign/Models/DealCustomFieldData404ErrorModel.cs` |

### DeleteACustomDealFieldMeta

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteACustomDealFieldMeta(DeleteACustomDealFieldMetaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `DealCustomFieldMetaResponseDeleteACustomDealFieldMeta`
- **Error**: `ApiException<DeleteACustomDealFieldMetaError>` — **Case A (typed)**
- **Error accessors**: `TryGetDealCustomFieldMeta404ErrorModel([NotNullWhen(true)] out DealCustomFieldMeta404ErrorModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteACustomDealFieldMetaRequest` | `src/Activecampaign/Requests/Deals/DeleteACustomDealFieldMetaRequest.cs` |
| `DealCustomFieldMetaResponseDeleteACustomDealFieldMeta` | `src/Activecampaign/Models/DealCustomFieldMetaResponseDeleteACustomDealFieldMeta.cs` |
| `DeleteACustomDealFieldMetaError` | `src/Activecampaign/Errors/DeleteACustomDealFieldMetaError.cs` |
| `DealCustomFieldMeta404ErrorModel` | `src/Activecampaign/Models/DealCustomFieldMeta404ErrorModel.cs` |

### DeleteADeal

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteADeal(DeleteADealRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `JsonElement`
- **Error**: `ApiException<DeleteADealError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteADealRequest` | `src/Activecampaign/Requests/Deals/DeleteADealRequest.cs` |
| `DeleteADealError` | `src/Activecampaign/Errors/DeleteADealError.cs` |

### DeleteADealRole

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteADealRole(DeleteADealRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteADealRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteADealRoleRequest` | `src/Activecampaign/Requests/Deals/DeleteADealRoleRequest.cs` |
| `DeleteADealRoleError` | `src/Activecampaign/Errors/DeleteADealRoleError.cs` |

### DeleteADealStage

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteADealStage(DeleteADealStageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteADealStageRequest` | `src/Activecampaign/Requests/Deals/DeleteADealStageRequest.cs` |

### DeleteADealTaskType

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteADealTaskType(DeleteADealTaskTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteADealTaskTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteADealTaskTypeRequest` | `src/Activecampaign/Requests/Deals/DeleteADealTaskTypeRequest.cs` |
| `DeleteADealTaskTypeError` | `src/Activecampaign/Errors/DeleteADealTaskTypeError.cs` |

### DeleteAPipeline

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteAPipeline(DeleteAPipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `JsonElement`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteAPipelineRequest` | `src/Activecampaign/Requests/Deals/DeleteAPipelineRequest.cs` |

### DeleteTask

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteTask(DeleteTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteTaskRequest` | `src/Activecampaign/Requests/Deals/DeleteTaskRequest.cs` |
| `DeleteTaskError` | `src/Activecampaign/Errors/DeleteTaskError.cs` |

### GetTask

- **Auth**: `options.ApiToken`
- **Signature**: `GetTask(GetTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `DealTasksResponseGetTask`
- **Error**: `ApiException<GetTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTaskRequest` | `src/Activecampaign/Requests/Deals/GetTaskRequest.cs` |
| `DealTasksResponseGetTask` | `src/Activecampaign/Models/DealTasksResponseGetTask.cs` |
| `GetTaskError` | `src/Activecampaign/Errors/GetTaskError.cs` |

### ListAllCustomFielddataFieldValues

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllCustomFielddataFieldValues(ListAllCustomFielddataFieldValuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `filters[dealId]` ← `FiltersDealId`
- **Returns**: `DealCustomFieldDataResponseListAllCustomFielddataFieldValues`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListAllCustomFielddataFieldValuesRequest` | `src/Activecampaign/Requests/Deals/ListAllCustomFielddataFieldValuesRequest.cs` |
| `DealCustomFieldDataResponseListAllCustomFielddataFieldValues` | `src/Activecampaign/Models/DealCustomFieldDataResponseListAllCustomFielddataFieldValues.cs` |

### ListAllDealActivities

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllDealActivities(ListAllDealActivitiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `exclude` ← `Exclude`, `deal` ← `Deal`, `filters[data_type]` ← `FiltersDataType`, `filters[data_id]` ← `FiltersDataId`
- **Returns**: `JsonElement`
- **Error**: `ApiException<ListAllDealActivitiesError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAllDealActivitiesRequest` | `src/Activecampaign/Requests/Deals/ListAllDealActivitiesRequest.cs` |
| `ListAllDealActivitiesError` | `src/Activecampaign/Errors/ListAllDealActivitiesError.cs` |

### ListAllDealRoles

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllDealRoles(ListAllDealRolesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `search` ← `Search`
- **Returns**: `DealRolesResponse`
- **Error**: `ApiException<ListAllDealRolesError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAllDealRolesRequest` | `src/Activecampaign/Requests/Deals/ListAllDealRolesRequest.cs` |
| `DealRolesResponse` | `src/Activecampaign/Models/DealRolesResponse.cs` |
| `ListAllDealRolesError` | `src/Activecampaign/Errors/ListAllDealRolesError.cs` |

### ListAllDealStages

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllDealStages(ListAllDealStagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `filters[title]` ← `FiltersTitle`, `filters[d_groupid]` ← `FiltersDGroupid`, `orders[title]` ← `OrdersTitle`
- **Returns**: `DealStagesResponseListAllDealStages`
- **Error**: `ApiException<ListAllDealStagesError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAllDealStagesRequest` | `src/Activecampaign/Requests/Deals/ListAllDealStagesRequest.cs` |
| `DealStagesResponseListAllDealStages` | `src/Activecampaign/Models/DealStagesResponseListAllDealStages.cs` |
| `ListAllDealStagesError` | `src/Activecampaign/Errors/ListAllDealStagesError.cs` |

### ListAllDealTaskTypes

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllDealTaskTypes(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DealTasktypesResponseListAllDealTaskTypes`
- **Error**: `ApiException<ListAllDealTaskTypesError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DealTasktypesResponseListAllDealTaskTypes` | `src/Activecampaign/Models/DealTasktypesResponseListAllDealTaskTypes.cs` |
| `ListAllDealTaskTypesError` | `src/Activecampaign/Errors/ListAllDealTaskTypesError.cs` |

### ListAllDeals

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllDeals(ListAllDealsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `filters[search]` ← `FiltersSearch`, `filters[search_field]` ← `FiltersSearchField`, `filters[title]` ← `FiltersTitle`, `filters[stage]` ← `FiltersStage`, `filters[group]` ← `FiltersGroup`, `filters[status]` ← `FiltersStatus`, `filters[owner]` ← `FiltersOwner`, `filters[nextdate_range]` ← `FiltersNextdateRange`, `filters[tag]` ← `FiltersTag`, `filters[tasktype]` ← `FiltersTasktype`, `filters[created_before]` ← `FiltersCreatedBefore`, `filters[created_after]` ← `FiltersCreatedAfter`, `filters[updated_before]` ← `FiltersUpdatedBefore`, `filters[updated_after]` ← `FiltersUpdatedAfter`, `filters[organization]` ← `FiltersOrganization`, `filters[minimum_value]` ← `FiltersMinimumValue`, `filters[maximum_value]` ← `FiltersMaximumValue`, `filters[score_greater_than]` ← `FiltersScoreGreaterThan`, `filters[score_less_than]` ← `FiltersScoreLessThan`, `filters[score]` ← `FiltersScore`, `orders[title]` ← `OrdersTitle`, `orders[value]` ← `OrdersValue`, `orders[cdate]` ← `OrdersCdate`, `orders[contact_name]` ← `OrdersContactName`, `orders[contact_orgname]` ← `OrdersContactOrgname`, `orders[next-action]` ← `OrdersNextAction`
- **Returns**: `DealsResponse`
- **Error**: `ApiException<ListAllDealsError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAllDealsRequest` | `src/Activecampaign/Requests/Deals/ListAllDealsRequest.cs` |
| `DealsResponse` | `src/Activecampaign/Models/DealsResponse.cs` |
| `ListAllDealsError` | `src/Activecampaign/Errors/ListAllDealsError.cs` |

### ListAllPipelines

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllPipelines(ListAllPipelinesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `filters[title]` ← `FiltersTitle`, `filters[have_stages]` ← `FiltersHaveStages`, `orders[title]` ← `OrdersTitle`, `orders[popular]` ← `OrdersPopular`
- **Returns**: `DealGroupsResponseListAllPipelines`
- **Error**: `ApiException<ListAllPipelinesError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAllPipelinesRequest` | `src/Activecampaign/Requests/Deals/ListAllPipelinesRequest.cs` |
| `DealGroupsResponseListAllPipelines` | `src/Activecampaign/Models/DealGroupsResponseListAllPipelines.cs` |
| `ListAllPipelinesError` | `src/Activecampaign/Errors/ListAllPipelinesError.cs` |

### ListAllTasks

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllTasks(ListAllTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `filters[title]` ← `FiltersTitle`, `filters[reltype]` ← `FiltersReltype`, `filters[relid]` ← `FiltersRelid`, `filters[status]` ← `FiltersStatus`, `filters[note]` ← `FiltersNote`, `filters[duedate]` ← `FiltersDuedate`, `filters[d_tasktypeid]` ← `FiltersDTasktypeid`, `filters[userid]` ← `FiltersUserid`, `filters[due_after]` ← `FiltersDueAfter`, `Fitlers[due_before]` ← `FitlersDueBefore`, `filters[duedate_range]` ← `FiltersDuedateRange`, `filters[assignee_userid]` ← `FiltersAssigneeUserid`, `filters[outcome_id]` ← `FiltersOutcomeId`
- **Returns**: `DealTasksResponse`
- **Error**: `ApiException<ListAllTasksError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAllTasksRequest` | `src/Activecampaign/Requests/Deals/ListAllTasksRequest.cs` |
| `DealTasksResponse` | `src/Activecampaign/Models/DealTasksResponse.cs` |
| `ListAllTasksError` | `src/Activecampaign/Errors/ListAllTasksError.cs` |

### MoveDealTasksToAnotherDealTaskType

- **Auth**: `options.ApiToken`
- **Signature**: `MoveDealTasksToAnotherDealTaskType(MoveDealTasksToAnotherDealTaskTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `DealTasktypesDealTasksResponse`
- **Error**: `ApiException<MoveDealTasksToAnotherDealTaskTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MoveDealTasksToAnotherDealTaskTypeRequest` | `src/Activecampaign/Requests/Deals/MoveDealTasksToAnotherDealTaskTypeRequest.cs` |
| `DealTasktypesDealTasksRequest` | `src/Activecampaign/Models/DealTasktypesDealTasksRequest.cs` |
| `DealTasktypesDealTasksResponse` | `src/Activecampaign/Models/DealTasktypesDealTasksResponse.cs` |
| `MoveDealTasksToAnotherDealTaskTypeError` | `src/Activecampaign/Errors/MoveDealTasksToAnotherDealTaskTypeError.cs` |

### MoveDealsToAnotherDealStage

- **Auth**: `options.ApiToken`
- **Signature**: `MoveDealsToAnotherDealStage(MoveDealsToAnotherDealStageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `DealStagesDealsResponse`
- **Error**: `ApiException<MoveDealsToAnotherDealStageError>` — **Case A (typed)**
- **Error accessors**: `TryGetDealStagesDeals422ErrorMoveDealsToAnotherDealStage([NotNullWhen(true)] out DealStagesDeals422ErrorMoveDealsToAnotherDealStage? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MoveDealsToAnotherDealStageRequest` | `src/Activecampaign/Requests/Deals/MoveDealsToAnotherDealStageRequest.cs` |
| `DealStagesDealsRequest` | `src/Activecampaign/Models/DealStagesDealsRequest.cs` |
| `DealStagesDealsResponse` | `src/Activecampaign/Models/DealStagesDealsResponse.cs` |
| `MoveDealsToAnotherDealStageError` | `src/Activecampaign/Errors/MoveDealsToAnotherDealStageError.cs` |
| `DealStagesDeals422ErrorMoveDealsToAnotherDealStage` | `src/Activecampaign/Models/DealStagesDeals422ErrorMoveDealsToAnotherDealStage.cs` |

### RetrieveACustomDealFieldMeta

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveACustomDealFieldMeta(RetrieveACustomDealFieldMetaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `DealCustomFieldMetaResponse`
- **Error**: `ApiException<RetrieveACustomDealFieldMetaError>` — **Case A (typed)**
- **Error accessors**: `TryGetDealCustomFieldMeta404ErrorModel([NotNullWhen(true)] out DealCustomFieldMeta404ErrorModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveACustomDealFieldMetaRequest` | `src/Activecampaign/Requests/Deals/RetrieveACustomDealFieldMetaRequest.cs` |
| `DealCustomFieldMetaResponse` | `src/Activecampaign/Models/DealCustomFieldMetaResponse.cs` |
| `RetrieveACustomDealFieldMetaError` | `src/Activecampaign/Errors/RetrieveACustomDealFieldMetaError.cs` |
| `DealCustomFieldMeta404ErrorModel` | `src/Activecampaign/Models/DealCustomFieldMeta404ErrorModel.cs` |

### RetrieveACustomDealFieldValue

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveACustomDealFieldValue(RetrieveACustomDealFieldValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `DealCustomFieldDataResponse`
- **Error**: `ApiException<RetrieveACustomDealFieldValueError>` — **Case A (typed)**
- **Error accessors**: `TryGetDealCustomFieldData404ErrorModel([NotNullWhen(true)] out DealCustomFieldData404ErrorModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveACustomDealFieldValueRequest` | `src/Activecampaign/Requests/Deals/RetrieveACustomDealFieldValueRequest.cs` |
| `DealCustomFieldDataResponse` | `src/Activecampaign/Models/DealCustomFieldDataResponse.cs` |
| `RetrieveACustomDealFieldValueError` | `src/Activecampaign/Errors/RetrieveACustomDealFieldValueError.cs` |
| `DealCustomFieldData404ErrorModel` | `src/Activecampaign/Models/DealCustomFieldData404ErrorModel.cs` |

### RetrieveADeal

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveADeal(RetrieveADealRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `DealsResponseRetrieveADeal`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `RetrieveADealRequest` | `src/Activecampaign/Requests/Deals/RetrieveADealRequest.cs` |
| `DealsResponseRetrieveADeal` | `src/Activecampaign/Models/DealsResponseRetrieveADeal.cs` |

### RetrieveADealStage

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveADealStage(RetrieveADealStageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `DealStagesResponseRetrieveADealStage`
- **Error**: `ApiException<RetrieveADealStageError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveADealStageRequest` | `src/Activecampaign/Requests/Deals/RetrieveADealStageRequest.cs` |
| `DealStagesResponseRetrieveADealStage` | `src/Activecampaign/Models/DealStagesResponseRetrieveADealStage.cs` |
| `RetrieveADealStageError` | `src/Activecampaign/Errors/RetrieveADealStageError.cs` |

### RetrieveADealTaskType

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveADealTaskType(RetrieveADealTaskTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `DealTasktypesResponse`
- **Error**: `ApiException<RetrieveADealTaskTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveADealTaskTypeRequest` | `src/Activecampaign/Requests/Deals/RetrieveADealTaskTypeRequest.cs` |
| `DealTasktypesResponse` | `src/Activecampaign/Models/DealTasktypesResponse.cs` |
| `RetrieveADealTaskTypeError` | `src/Activecampaign/Errors/RetrieveADealTaskTypeError.cs` |

### RetrieveAPipeline

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveAPipeline(RetrieveAPipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `DealGroupsResponseRetrieveAPipeline`
- **Error**: `ApiException<RetrieveAPipelineError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveAPipelineRequest` | `src/Activecampaign/Requests/Deals/RetrieveAPipelineRequest.cs` |
| `DealGroupsResponseRetrieveAPipeline` | `src/Activecampaign/Models/DealGroupsResponseRetrieveAPipeline.cs` |
| `RetrieveAPipelineError` | `src/Activecampaign/Errors/RetrieveAPipelineError.cs` |

### RetrieveAllCustomDealFieldMeta

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveAllCustomDealFieldMeta(RetrieveAllCustomDealFieldMetaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`
- **Returns**: `DealCustomFieldMetaResponseRetrieveAllCustomDealFieldMeta`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `RetrieveAllCustomDealFieldMetaRequest` | `src/Activecampaign/Requests/Deals/RetrieveAllCustomDealFieldMetaRequest.cs` |
| `DealCustomFieldMetaResponseRetrieveAllCustomDealFieldMeta` | `src/Activecampaign/Models/DealCustomFieldMetaResponseRetrieveAllCustomDealFieldMeta.cs` |

### RetrieveInaccessiblePipelinesByUser

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveInaccessiblePipelinesByUser(RetrieveInaccessiblePipelinesByUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DealIds`, `UserId`
- **Query params (wire ← C#)**: `dealIds[]` ← `DealIds`, `userId` ← `UserId`
- **Returns**: `DealGroupGetInaccessibleDealGroupsResponse`
- **Error**: `ApiException<RetrieveInaccessiblePipelinesByUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetDealGroupGetInaccessibleDealGroups422ErrorRetrieveInaccessiblePipelinesByUser([NotNullWhen(true)] out DealGroupGetInaccessibleDealGroups422ErrorRetrieveInaccessiblePipelinesByUser? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveInaccessiblePipelinesByUserRequest` | `src/Activecampaign/Requests/Deals/RetrieveInaccessiblePipelinesByUserRequest.cs` |
| `DealGroupGetInaccessibleDealGroupsResponse` | `src/Activecampaign/Models/DealGroupGetInaccessibleDealGroupsResponse.cs` |
| `RetrieveInaccessiblePipelinesByUserError` | `src/Activecampaign/Errors/RetrieveInaccessiblePipelinesByUserError.cs` |
| `DealGroupGetInaccessibleDealGroups422ErrorRetrieveInaccessiblePipelinesByUser` | `src/Activecampaign/Models/DealGroupGetInaccessibleDealGroups422ErrorRetrieveInaccessiblePipelinesByUser.cs` |

### UpdateACustomDealFieldMeta

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateACustomDealFieldMeta(UpdateACustomDealFieldMetaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `DealCustomFieldMetaResponse`
- **Error**: `ApiException<UpdateACustomDealFieldMetaError>` — **Case A (typed)**
- **Error accessors**: `TryGetDealCustomFieldMeta404ErrorModel([NotNullWhen(true)] out DealCustomFieldMeta404ErrorModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateACustomDealFieldMetaRequest` | `src/Activecampaign/Requests/Deals/UpdateACustomDealFieldMetaRequest.cs` |
| `DealCustomFieldMetaRequestUpdateACustomDealFieldMeta` | `src/Activecampaign/Models/DealCustomFieldMetaRequestUpdateACustomDealFieldMeta.cs` |
| `DealCustomFieldMetaResponse` | `src/Activecampaign/Models/DealCustomFieldMetaResponse.cs` |
| `UpdateACustomDealFieldMetaError` | `src/Activecampaign/Errors/UpdateACustomDealFieldMetaError.cs` |
| `DealCustomFieldMeta404ErrorModel` | `src/Activecampaign/Models/DealCustomFieldMeta404ErrorModel.cs` |

### UpdateACustomDealFieldValue

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateACustomDealFieldValue(UpdateACustomDealFieldValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `DealCustomFieldDataResponse`
- **Error**: `ApiException<UpdateACustomDealFieldValueError>` — **Case A (typed)**
- **Error accessors**: `TryGetDealCustomFieldData404ErrorModel([NotNullWhen(true)] out DealCustomFieldData404ErrorModel? value)` [404] · `TryGetDealCustomFieldData422ErrorUpdateACustomDealFieldValue([NotNullWhen(true)] out DealCustomFieldData422ErrorUpdateACustomDealFieldValue? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateACustomDealFieldValueRequest` | `src/Activecampaign/Requests/Deals/UpdateACustomDealFieldValueRequest.cs` |
| `DealCustomFieldDataRequestUpdateACustomDealFieldValue` | `src/Activecampaign/Models/DealCustomFieldDataRequestUpdateACustomDealFieldValue.cs` |
| `DealCustomFieldDataResponse` | `src/Activecampaign/Models/DealCustomFieldDataResponse.cs` |
| `UpdateACustomDealFieldValueError` | `src/Activecampaign/Errors/UpdateACustomDealFieldValueError.cs` |
| `DealCustomFieldData404ErrorModel` | `src/Activecampaign/Models/DealCustomFieldData404ErrorModel.cs` |
| `DealCustomFieldData422ErrorUpdateACustomDealFieldValue` | `src/Activecampaign/Models/DealCustomFieldData422ErrorUpdateACustomDealFieldValue.cs` |

### UpdateADealNew

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateADealNew(UpdateADealNewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `JsonElement`
- **Error**: `ApiException<UpdateADealNewError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateADealNewRequest` | `src/Activecampaign/Requests/Deals/UpdateADealNewRequest.cs` |
| `DealsRequestUpdateADealNew` | `src/Activecampaign/Models/DealsRequestUpdateADealNew.cs` |
| `UpdateADealNewError` | `src/Activecampaign/Errors/UpdateADealNewError.cs` |

### UpdateADealNote

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateADealNote(UpdateADealNoteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `NoteId`
- **Returns**: `DealsNotesResponseUpdateADealNote`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateADealNoteRequest` | `src/Activecampaign/Requests/Deals/UpdateADealNoteRequest.cs` |
| `DealsNotesRequestUpdateADealNote` | `src/Activecampaign/Models/DealsNotesRequestUpdateADealNote.cs` |
| `DealsNotesResponseUpdateADealNote` | `src/Activecampaign/Models/DealsNotesResponseUpdateADealNote.cs` |

### UpdateADealStage

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateADealStage(UpdateADealStageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `reorder` ← `Reorder`
- **Returns**: `DealStagesResponse`
- **Error**: `ApiException<UpdateADealStageError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateADealStageRequest` | `src/Activecampaign/Requests/Deals/UpdateADealStageRequest.cs` |
| `DealStagesRequestUpdateADealStage` | `src/Activecampaign/Models/DealStagesRequestUpdateADealStage.cs` |
| `DealStagesResponse` | `src/Activecampaign/Models/DealStagesResponse.cs` |
| `UpdateADealStageError` | `src/Activecampaign/Errors/UpdateADealStageError.cs` |

### UpdateADealTaskType

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateADealTaskType(UpdateADealTaskTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `DealTasktypesResponse`
- **Error**: `ApiException<UpdateADealTaskTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateADealTaskTypeRequest` | `src/Activecampaign/Requests/Deals/UpdateADealTaskTypeRequest.cs` |
| `DealTasktypesRequestUpdateADealTaskType` | `src/Activecampaign/Models/DealTasktypesRequestUpdateADealTaskType.cs` |
| `DealTasktypesResponse` | `src/Activecampaign/Models/DealTasktypesResponse.cs` |
| `UpdateADealTaskTypeError` | `src/Activecampaign/Errors/UpdateADealTaskTypeError.cs` |

### UpdateAPipeline

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateAPipeline(UpdateAPipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `DealGroupsResponseUpdateAPipeline`
- **Error**: `ApiException<UpdateAPipelineError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAPipelineRequest` | `src/Activecampaign/Requests/Deals/UpdateAPipelineRequest.cs` |
| `DealGroupsRequestUpdateAPipeline` | `src/Activecampaign/Models/DealGroupsRequestUpdateAPipeline.cs` |
| `DealGroupsResponseUpdateAPipeline` | `src/Activecampaign/Models/DealGroupsResponseUpdateAPipeline.cs` |
| `UpdateAPipelineError` | `src/Activecampaign/Errors/UpdateAPipelineError.cs` |

### UpdateTask

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateTask(UpdateTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `JsonElement`
- **Error**: `ApiException<UpdateTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateTaskRequest` | `src/Activecampaign/Requests/Deals/UpdateTaskRequest.cs` |
| `DealTasksRequestUpdateTask` | `src/Activecampaign/Models/DealTasksRequestUpdateTask.cs` |
| `UpdateTaskError` | `src/Activecampaign/Errors/UpdateTaskError.cs` |

