<!-- Generated file — do not edit; regenerated with the SDK. -->

# Tasks — operations

Accessor: `client.Tasks` · Source: `src/Activecampaign/Api/Tasks.cs` · 11 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateATaskOutcome

- **Auth**: `options.ApiToken`
- **Signature**: `CreateATaskOutcome(CreateATaskOutcomeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `TaskOutcomesResponse`
- **Error**: `ApiException<CreateATaskOutcomeError>` — **Case A (typed)**
- **Error accessors**: `TryGetTaskOutcomes422ErrorCreateATaskOutcome([NotNullWhen(true)] out TaskOutcomes422ErrorCreateATaskOutcome? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateATaskOutcomeRequest` | `src/Activecampaign/Requests/Tasks/CreateATaskOutcomeRequest.cs` |
| `TaskOutcomesRequest` | `src/Activecampaign/Models/TaskOutcomesRequest.cs` |
| `TaskOutcomesResponse` | `src/Activecampaign/Models/TaskOutcomesResponse.cs` |
| `CreateATaskOutcomeError` | `src/Activecampaign/Errors/CreateATaskOutcomeError.cs` |
| `TaskOutcomes422ErrorCreateATaskOutcome` | `src/Activecampaign/Models/TaskOutcomes422ErrorCreateATaskOutcome.cs` |

### CreateATaskOutcome1

- **Auth**: `options.ApiToken`
- **Signature**: `CreateATaskOutcome1(CreateATaskOutcome1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `TasktypeOutcomeRelsResponse`
- **Error**: `ApiException<CreateATaskOutcome1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetTasktypeOutcomeRels422ErrorCreateATaskOutcome1([NotNullWhen(true)] out TasktypeOutcomeRels422ErrorCreateATaskOutcome1? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateATaskOutcome1Request` | `src/Activecampaign/Requests/Tasks/CreateATaskOutcome1Request.cs` |
| `TasktypeOutcomeRelsRequest` | `src/Activecampaign/Models/TasktypeOutcomeRelsRequest.cs` |
| `TasktypeOutcomeRelsResponse` | `src/Activecampaign/Models/TasktypeOutcomeRelsResponse.cs` |
| `CreateATaskOutcome1Error` | `src/Activecampaign/Errors/CreateATaskOutcome1Error.cs` |
| `TasktypeOutcomeRels422ErrorCreateATaskOutcome1` | `src/Activecampaign/Models/TasktypeOutcomeRels422ErrorCreateATaskOutcome1.cs` |

### CreateATaskReminder

- **Auth**: `options.ApiToken`
- **Signature**: `CreateATaskReminder(CreateATaskReminderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonElement`
- **Error**: `ApiException<CreateATaskReminderError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateATaskReminderRequest` | `src/Activecampaign/Requests/Tasks/CreateATaskReminderRequest.cs` |
| `TaskNotificationsRequest` | `src/Activecampaign/Models/TaskNotificationsRequest.cs` |
| `CreateATaskReminderError` | `src/Activecampaign/Errors/CreateATaskReminderError.cs` |

### DeleteATaskOutcome

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteATaskOutcome(DeleteATaskOutcomeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteATaskOutcomeError>` — **Case A (typed)**
- **Error accessors**: `TryGetTaskOutccomes404ErrorDeleteATaskOutcome([NotNullWhen(true)] out TaskOutccomes404ErrorDeleteATaskOutcome? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteATaskOutcomeRequest` | `src/Activecampaign/Requests/Tasks/DeleteATaskOutcomeRequest.cs` |
| `DeleteATaskOutcomeError` | `src/Activecampaign/Errors/DeleteATaskOutcomeError.cs` |
| `TaskOutccomes404ErrorDeleteATaskOutcome` | `src/Activecampaign/Models/TaskOutccomes404ErrorDeleteATaskOutcome.cs` |

### DeleteATaskTypeOutcomeRelation

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteATaskTypeOutcomeRelation(DeleteATaskTypeOutcomeRelationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteATaskTypeOutcomeRelationError>` — **Case A (typed)**
- **Error accessors**: `TryGetTasktypeOutcomeRels404ErrorModel([NotNullWhen(true)] out TasktypeOutcomeRels404ErrorModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteATaskTypeOutcomeRelationRequest` | `src/Activecampaign/Requests/Tasks/DeleteATaskTypeOutcomeRelationRequest.cs` |
| `DeleteATaskTypeOutcomeRelationError` | `src/Activecampaign/Errors/DeleteATaskTypeOutcomeRelationError.cs` |
| `TasktypeOutcomeRels404ErrorModel` | `src/Activecampaign/Models/TasktypeOutcomeRels404ErrorModel.cs` |

### ListAllTaskOutcomes

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllTaskOutcomes(ListAllTaskOutcomesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `filters[sentiment]` ← `FiltersSentiment`
- **Returns**: `TaskOutcomesResponseListAllTaskOutcomes`
- **Error**: `ApiException<ListAllTaskOutcomesError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAllTaskOutcomesRequest` | `src/Activecampaign/Requests/Tasks/ListAllTaskOutcomesRequest.cs` |
| `FiltersSentiment` | `src/Activecampaign/Models/Enums/FiltersSentiment.cs` |
| `TaskOutcomesResponseListAllTaskOutcomes` | `src/Activecampaign/Models/TaskOutcomesResponseListAllTaskOutcomes.cs` |
| `ListAllTaskOutcomesError` | `src/Activecampaign/Errors/ListAllTaskOutcomesError.cs` |

### ListAllTaskTypeOutcomeRelations

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllTaskTypeOutcomeRelations(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `TasktypeOutcomeRelsResponseListAllTaskTypeOutcomeRelations`
- **Error**: `ApiException<ListAllTaskTypeOutcomeRelationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasktypeOutcomeRelsResponseListAllTaskTypeOutcomeRelations` | `src/Activecampaign/Models/TasktypeOutcomeRelsResponseListAllTaskTypeOutcomeRelations.cs` |
| `ListAllTaskTypeOutcomeRelationsError` | `src/Activecampaign/Errors/ListAllTaskTypeOutcomeRelationsError.cs` |

### RetrieveATaskOutcome

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveATaskOutcome(RetrieveATaskOutcomeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `TaskOutcomesResponseRetrieveATaskOutcome`
- **Error**: `ApiException<RetrieveATaskOutcomeError>` — **Case A (typed)**
- **Error accessors**: `TryGetTaskOutcomes404ErrorRetrieveATaskOutcome([NotNullWhen(true)] out TaskOutcomes404ErrorRetrieveATaskOutcome? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveATaskOutcomeRequest` | `src/Activecampaign/Requests/Tasks/RetrieveATaskOutcomeRequest.cs` |
| `TaskOutcomesResponseRetrieveATaskOutcome` | `src/Activecampaign/Models/TaskOutcomesResponseRetrieveATaskOutcome.cs` |
| `RetrieveATaskOutcomeError` | `src/Activecampaign/Errors/RetrieveATaskOutcomeError.cs` |
| `TaskOutcomes404ErrorRetrieveATaskOutcome` | `src/Activecampaign/Models/TaskOutcomes404ErrorRetrieveATaskOutcome.cs` |

### RetrieveATaskTypeOutcomeRelation

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveATaskTypeOutcomeRelation(RetrieveATaskTypeOutcomeRelationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `TasktypeOutcomeRelsResponseRetrieveATaskTypeOutcomeRelation`
- **Error**: `ApiException<RetrieveATaskTypeOutcomeRelationError>` — **Case A (typed)**
- **Error accessors**: `TryGetTasktypeOutcomeRels404ErrorModel([NotNullWhen(true)] out TasktypeOutcomeRels404ErrorModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveATaskTypeOutcomeRelationRequest` | `src/Activecampaign/Requests/Tasks/RetrieveATaskTypeOutcomeRelationRequest.cs` |
| `TasktypeOutcomeRelsResponseRetrieveATaskTypeOutcomeRelation` | `src/Activecampaign/Models/TasktypeOutcomeRelsResponseRetrieveATaskTypeOutcomeRelation.cs` |
| `RetrieveATaskTypeOutcomeRelationError` | `src/Activecampaign/Errors/RetrieveATaskTypeOutcomeRelationError.cs` |
| `TasktypeOutcomeRels404ErrorModel` | `src/Activecampaign/Models/TasktypeOutcomeRels404ErrorModel.cs` |

### UpdateATaskOutcome

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateATaskOutcome(UpdateATaskOutcomeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `TaskOutccomesResponse`
- **Error**: `ApiException<UpdateATaskOutcomeError>` — **Case A (typed)**
- **Error accessors**: `TryGetTaskOutccomes422ErrorUpdateATaskOutcome([NotNullWhen(true)] out TaskOutccomes422ErrorUpdateATaskOutcome? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateATaskOutcomeRequest` | `src/Activecampaign/Requests/Tasks/UpdateATaskOutcomeRequest.cs` |
| `TaskOutccomesRequest` | `src/Activecampaign/Models/TaskOutccomesRequest.cs` |
| `TaskOutccomesResponse` | `src/Activecampaign/Models/TaskOutccomesResponse.cs` |
| `UpdateATaskOutcomeError` | `src/Activecampaign/Errors/UpdateATaskOutcomeError.cs` |
| `TaskOutccomes422ErrorUpdateATaskOutcome` | `src/Activecampaign/Models/TaskOutccomes422ErrorUpdateATaskOutcome.cs` |

### UpdateATaskOutcome1

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateATaskOutcome1(UpdateATaskOutcome1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `TasktypeOutcomeRelsResponseUpdateATaskOutcome1`
- **Error**: `ApiException<UpdateATaskOutcome1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetTasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf([NotNullWhen(true)] out TasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateATaskOutcome1Request` | `src/Activecampaign/Requests/Tasks/UpdateATaskOutcome1Request.cs` |
| `TasktypeOutcomeRelsRequestUpdateATaskOutcome1` | `src/Activecampaign/Models/TasktypeOutcomeRelsRequestUpdateATaskOutcome1.cs` |
| `TasktypeOutcomeRelsResponseUpdateATaskOutcome1` | `src/Activecampaign/Models/TasktypeOutcomeRelsResponseUpdateATaskOutcome1.cs` |
| `UpdateATaskOutcome1Error` | `src/Activecampaign/Errors/UpdateATaskOutcome1Error.cs` |
| `TasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf` | `src/Activecampaign/Models/AnyOf/TasktypeOutcomeRelsResponseUpdateATaskOutcome1OneOf.cs` |

