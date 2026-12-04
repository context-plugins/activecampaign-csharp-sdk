<!-- Generated file — do not edit; regenerated with the SDK. -->

# Groups — operations

Accessor: `client.Groups` · Source: `src/Activecampaign/Api/Groups.cs` · 12 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddCustomFieldToFieldGroup

- **Auth**: `options.ApiToken`
- **Signature**: `AddCustomFieldToFieldGroup(AddCustomFieldToFieldGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GroupMembersResponse`
- **Error**: `ApiException<AddCustomFieldToFieldGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetGroupMembers403ErrorModel([NotNullWhen(true)] out GroupMembers403ErrorModel? value)` [403] · `TryGetGroupMembers404ErrorModel([NotNullWhen(true)] out GroupMembers404ErrorModel? value)` [404] · `TryGetGroupMembers422ErrorModel([NotNullWhen(true)] out GroupMembers422ErrorModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddCustomFieldToFieldGroupRequest` | `src/Activecampaign/Requests/Groups/AddCustomFieldToFieldGroupRequest.cs` |
| `GroupMembersRequest` | `src/Activecampaign/Models/GroupMembersRequest.cs` |
| `GroupMembersResponse` | `src/Activecampaign/Models/GroupMembersResponse.cs` |
| `AddCustomFieldToFieldGroupError` | `src/Activecampaign/Errors/AddCustomFieldToFieldGroupError.cs` |
| `GroupMembers403ErrorModel` | `src/Activecampaign/Models/GroupMembers403ErrorModel.cs` |
| `GroupMembers404ErrorModel` | `src/Activecampaign/Models/GroupMembers404ErrorModel.cs` |
| `GroupMembers422ErrorModel` | `src/Activecampaign/Models/GroupMembers422ErrorModel.cs` |

### CreateACustomFieldGroup

- **Auth**: `options.ApiToken`
- **Signature**: `CreateACustomFieldGroup(CreateACustomFieldGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `groupDefinition.label` ← `GroupDefinitionLabel`, `groupDefinition.ordernum` ← `GroupDefinitionOrdernum`, `groupDefinition.groupType` ← `GroupDefinitionGroupType`
- **Returns**: `GroupDefinitionsResponse`
- **Error**: `ApiException<CreateACustomFieldGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateACustomFieldGroupRequest` | `src/Activecampaign/Requests/Groups/CreateACustomFieldGroupRequest.cs` |
| `GroupDefinitionsRequest` | `src/Activecampaign/Models/GroupDefinitionsRequest.cs` |
| `GroupDefinitionsResponse` | `src/Activecampaign/Models/GroupDefinitionsResponse.cs` |
| `CreateACustomFieldGroupError` | `src/Activecampaign/Errors/CreateACustomFieldGroupError.cs` |

### CreateANewGroup

- **Auth**: `options.ApiToken`
- **Signature**: `CreateANewGroup(CreateANewGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GroupsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateANewGroupRequest` | `src/Activecampaign/Requests/Groups/CreateANewGroupRequest.cs` |
| `GroupsRequest` | `src/Activecampaign/Models/GroupsRequest.cs` |
| `GroupsResponse` | `src/Activecampaign/Models/GroupsResponse.cs` |

### DeleteAGroup1

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteAGroup1(DeleteAGroup1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteAGroup1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAGroup1Request` | `src/Activecampaign/Requests/Groups/DeleteAGroup1Request.cs` |
| `DeleteAGroup1Error` | `src/Activecampaign/Errors/DeleteAGroup1Error.cs` |

### DeleteCustomFieldFieldGroup

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteCustomFieldFieldGroup(DeleteCustomFieldFieldGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteCustomFieldFieldGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetGroupMembers404ErrorWithErrorsModel([NotNullWhen(true)] out GroupMembers404ErrorWithErrorsModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCustomFieldFieldGroupRequest` | `src/Activecampaign/Requests/Groups/DeleteCustomFieldFieldGroupRequest.cs` |
| `DeleteCustomFieldFieldGroupError` | `src/Activecampaign/Errors/DeleteCustomFieldFieldGroupError.cs` |
| `GroupMembers404ErrorWithErrorsModel` | `src/Activecampaign/Models/GroupMembers404ErrorWithErrorsModel.cs` |

### GetAllCustomFieldGroups

- **Auth**: `options.ApiToken`
- **Signature**: `GetAllCustomFieldGroups(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GroupMembersResponseGetAllCustomFieldGroups`
- **Error**: `ApiException<GetAllCustomFieldGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GroupMembersResponseGetAllCustomFieldGroups` | `src/Activecampaign/Models/GroupMembersResponseGetAllCustomFieldGroups.cs` |
| `GetAllCustomFieldGroupsError` | `src/Activecampaign/Errors/GetAllCustomFieldGroupsError.cs` |

### GetCustomFieldToFieldGroup

- **Auth**: `options.ApiToken`
- **Signature**: `GetCustomFieldToFieldGroup(GetCustomFieldToFieldGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`
- **Returns**: `GroupMembersResponseGetCustomFieldToFieldGroup`
- **Error**: `ApiException<GetCustomFieldToFieldGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetGroupMembers404ErrorWithErrorsModel([NotNullWhen(true)] out GroupMembers404ErrorWithErrorsModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCustomFieldToFieldGroupRequest` | `src/Activecampaign/Requests/Groups/GetCustomFieldToFieldGroupRequest.cs` |
| `GroupMembersResponseGetCustomFieldToFieldGroup` | `src/Activecampaign/Models/GroupMembersResponseGetCustomFieldToFieldGroup.cs` |
| `GetCustomFieldToFieldGroupError` | `src/Activecampaign/Errors/GetCustomFieldToFieldGroupError.cs` |
| `GroupMembers404ErrorWithErrorsModel` | `src/Activecampaign/Models/GroupMembers404ErrorWithErrorsModel.cs` |

### ListAllGroupLimits

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllGroupLimits(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GroupLimitsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GroupLimitsResponse` | `src/Activecampaign/Models/GroupLimitsResponse.cs` |

### ListAllGroups

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllGroups(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GroupsResponseListAllGroups`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GroupsResponseListAllGroups` | `src/Activecampaign/Models/GroupsResponseListAllGroups.cs` |

### RetrieveAGroup

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveAGroup(RetrieveAGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `GroupsResponseRetrieveAGroup`
- **Error**: `ApiException<RetrieveAGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetGroups403ErrorModel([NotNullWhen(true)] out Groups403ErrorModel? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveAGroupRequest` | `src/Activecampaign/Requests/Groups/RetrieveAGroupRequest.cs` |
| `GroupsResponseRetrieveAGroup` | `src/Activecampaign/Models/GroupsResponseRetrieveAGroup.cs` |
| `RetrieveAGroupError` | `src/Activecampaign/Errors/RetrieveAGroupError.cs` |
| `Groups403ErrorModel` | `src/Activecampaign/Models/Groups403ErrorModel.cs` |

### UpdateAGroup

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateAGroup(UpdateAGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `GroupsResponse`
- **Error**: `ApiException<UpdateAGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetGroups403ErrorModel([NotNullWhen(true)] out Groups403ErrorModel? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAGroupRequest` | `src/Activecampaign/Requests/Groups/UpdateAGroupRequest.cs` |
| `GroupsRequestUpdateAGroup` | `src/Activecampaign/Models/GroupsRequestUpdateAGroup.cs` |
| `GroupsResponse` | `src/Activecampaign/Models/GroupsResponse.cs` |
| `UpdateAGroupError` | `src/Activecampaign/Errors/UpdateAGroupError.cs` |
| `Groups403ErrorModel` | `src/Activecampaign/Models/Groups403ErrorModel.cs` |

### UpdateCustomFieldFieldGroup

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateCustomFieldFieldGroup(UpdateCustomFieldFieldGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`
- **Returns**: `GroupMembersResponse`
- **Error**: `ApiException<UpdateCustomFieldFieldGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetGroupMembers403ErrorModel([NotNullWhen(true)] out GroupMembers403ErrorModel? value)` [403] · `TryGetGroupMembers404ErrorModel([NotNullWhen(true)] out GroupMembers404ErrorModel? value)` [404] · `TryGetGroupMembers422ErrorModel([NotNullWhen(true)] out GroupMembers422ErrorModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCustomFieldFieldGroupRequest` | `src/Activecampaign/Requests/Groups/UpdateCustomFieldFieldGroupRequest.cs` |
| `GroupMembersRequestUpdateCustomFieldFieldGroup` | `src/Activecampaign/Models/GroupMembersRequestUpdateCustomFieldFieldGroup.cs` |
| `GroupMembersResponse` | `src/Activecampaign/Models/GroupMembersResponse.cs` |
| `UpdateCustomFieldFieldGroupError` | `src/Activecampaign/Errors/UpdateCustomFieldFieldGroupError.cs` |
| `GroupMembers403ErrorModel` | `src/Activecampaign/Models/GroupMembers403ErrorModel.cs` |
| `GroupMembers404ErrorModel` | `src/Activecampaign/Models/GroupMembers404ErrorModel.cs` |
| `GroupMembers422ErrorModel` | `src/Activecampaign/Models/GroupMembers422ErrorModel.cs` |

