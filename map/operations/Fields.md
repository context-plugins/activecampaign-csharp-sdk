<!-- Generated file — do not edit; regenerated with the SDK. -->

# Fields — operations

Accessor: `client.Fields` · Source: `src/Activecampaign/Api/Fields.cs` · 13 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAContactCustomField

- **Auth**: `options.ApiToken`
- **Signature**: `CreateAContactCustomField(CreateAContactCustomFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `FieldsResponse`
- **Error**: `ApiException<CreateAContactCustomFieldError>` — **Case A (typed)**
- **Error accessors**: `TryGetFields403ErrorModel([NotNullWhen(true)] out Fields403ErrorModel? value)` [403] · `TryGetFieldsResponseCreateAContactCustomFieldOneOf([NotNullWhen(true)] out FieldsResponseCreateAContactCustomFieldOneOf? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAContactCustomFieldRequest` | `src/Activecampaign/Requests/Fields/CreateAContactCustomFieldRequest.cs` |
| `FieldsRequest` | `src/Activecampaign/Models/FieldsRequest.cs` |
| `FieldsResponse` | `src/Activecampaign/Models/FieldsResponse.cs` |
| `CreateAContactCustomFieldError` | `src/Activecampaign/Errors/CreateAContactCustomFieldError.cs` |
| `Fields403ErrorModel` | `src/Activecampaign/Models/Fields403ErrorModel.cs` |
| `FieldsResponseCreateAContactCustomFieldOneOf` | `src/Activecampaign/Models/AnyOf/FieldsResponseCreateAContactCustomFieldOneOf.cs` |

### CreateACustomFieldRelationshipToLists

- **Auth**: `options.ApiToken`
- **Signature**: `CreateACustomFieldRelationshipToLists(CreateACustomFieldRelationshipToListsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `FieldRelsResponse`
- **Error**: `ApiException<CreateACustomFieldRelationshipToListsError>` — **Case A (typed)**
- **Error accessors**: `TryGetFieldRels403ErrorModel([NotNullWhen(true)] out FieldRels403ErrorModel? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateACustomFieldRelationshipToListsRequest` | `src/Activecampaign/Requests/Fields/CreateACustomFieldRelationshipToListsRequest.cs` |
| `FieldRelsRequest` | `src/Activecampaign/Models/FieldRelsRequest.cs` |
| `FieldRelsResponse` | `src/Activecampaign/Models/FieldRelsResponse.cs` |
| `CreateACustomFieldRelationshipToListsError` | `src/Activecampaign/Errors/CreateACustomFieldRelationshipToListsError.cs` |
| `FieldRels403ErrorModel` | `src/Activecampaign/Models/FieldRels403ErrorModel.cs` |

### CreateCustomFieldOptions

- **Auth**: `options.ApiToken`
- **Signature**: `CreateCustomFieldOptions(CreateCustomFieldOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `FieldOptionBulkResponse`
- **Error**: `ApiException<CreateCustomFieldOptionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetFieldOptionBulk422ErrorCreateCustomFieldOptions([NotNullWhen(true)] out FieldOptionBulk422ErrorCreateCustomFieldOptions? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCustomFieldOptionsRequest` | `src/Activecampaign/Requests/Fields/CreateCustomFieldOptionsRequest.cs` |
| `FieldOptionBulkRequest` | `src/Activecampaign/Models/FieldOptionBulkRequest.cs` |
| `FieldOptionBulkResponse` | `src/Activecampaign/Models/FieldOptionBulkResponse.cs` |
| `CreateCustomFieldOptionsError` | `src/Activecampaign/Errors/CreateCustomFieldOptionsError.cs` |
| `FieldOptionBulk422ErrorCreateCustomFieldOptions` | `src/Activecampaign/Models/FieldOptionBulk422ErrorCreateCustomFieldOptions.cs` |

### CreateFieldvalue

- **Auth**: `options.ApiToken`
- **Signature**: `CreateFieldvalue(CreateFieldvalueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `FieldValuesResponse`
- **Error**: `ApiException<CreateFieldvalueError>` — **Case A (typed)**
- **Error accessors**: `TryGetFieldValues403ErrorModel([NotNullWhen(true)] out FieldValues403ErrorModel? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateFieldvalueRequest` | `src/Activecampaign/Requests/Fields/CreateFieldvalueRequest.cs` |
| `FieldValuesRequest` | `src/Activecampaign/Models/FieldValuesRequest.cs` |
| `FieldValuesResponse` | `src/Activecampaign/Models/FieldValuesResponse.cs` |
| `CreateFieldvalueError` | `src/Activecampaign/Errors/CreateFieldvalueError.cs` |
| `FieldValues403ErrorModel` | `src/Activecampaign/Models/FieldValues403ErrorModel.cs` |

### DeleteACustomFieldRelationshipToLists

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteACustomFieldRelationshipToLists(DeleteACustomFieldRelationshipToListsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FieldRelId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteACustomFieldRelationshipToListsError>` — **Case A (typed)**
- **Error accessors**: `TryGetFieldRels403ErrorModel([NotNullWhen(true)] out FieldRels403ErrorModel? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteACustomFieldRelationshipToListsRequest` | `src/Activecampaign/Requests/Fields/DeleteACustomFieldRelationshipToListsRequest.cs` |
| `DeleteACustomFieldRelationshipToListsError` | `src/Activecampaign/Errors/DeleteACustomFieldRelationshipToListsError.cs` |
| `FieldRels403ErrorModel` | `src/Activecampaign/Models/FieldRels403ErrorModel.cs` |

### DeleteAField

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteAField(DeleteAFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteAFieldError>` — **Case A (typed)**
- **Error accessors**: `TryGetFields404ErrorDeleteAField([NotNullWhen(true)] out Fields404ErrorDeleteAField? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAFieldRequest` | `src/Activecampaign/Requests/Fields/DeleteAFieldRequest.cs` |
| `DeleteAFieldError` | `src/Activecampaign/Errors/DeleteAFieldError.cs` |
| `Fields404ErrorDeleteAField` | `src/Activecampaign/Models/Fields404ErrorDeleteAField.cs` |

### DeleteAFieldvalue1

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteAFieldvalue1(DeleteAFieldvalue1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteAFieldvalue1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetFieldValues403ErrorModel([NotNullWhen(true)] out FieldValues403ErrorModel? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAFieldvalue1Request` | `src/Activecampaign/Requests/Fields/DeleteAFieldvalue1Request.cs` |
| `DeleteAFieldvalue1Error` | `src/Activecampaign/Errors/DeleteAFieldvalue1Error.cs` |
| `FieldValues403ErrorModel` | `src/Activecampaign/Models/FieldValues403ErrorModel.cs` |

### ListAllCustomFieldValues

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllCustomFieldValues(ListAllCustomFieldValuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `filters[fieldid]` ← `FiltersFieldid`, `filters[val]` ← `FiltersVal`
- **Returns**: `FieldValuesResponseListAllCustomFieldValues`
- **Error**: `ApiException<ListAllCustomFieldValuesError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAllCustomFieldValuesRequest` | `src/Activecampaign/Requests/Fields/ListAllCustomFieldValuesRequest.cs` |
| `FieldValuesResponseListAllCustomFieldValues` | `src/Activecampaign/Models/FieldValuesResponseListAllCustomFieldValues.cs` |
| `ListAllCustomFieldValuesError` | `src/Activecampaign/Errors/ListAllCustomFieldValuesError.cs` |

### RetrieveACustomFieldContact

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveACustomFieldContact(RetrieveACustomFieldContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `FieldsResponseRetrieveACustomFieldContact`
- **Error**: `ApiException<RetrieveACustomFieldContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveACustomFieldContactRequest` | `src/Activecampaign/Requests/Fields/RetrieveACustomFieldContactRequest.cs` |
| `FieldsResponseRetrieveACustomFieldContact` | `src/Activecampaign/Models/FieldsResponseRetrieveACustomFieldContact.cs` |
| `RetrieveACustomFieldContactError` | `src/Activecampaign/Errors/RetrieveACustomFieldContactError.cs` |

### RetrieveAFieldvalues

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveAFieldvalues(RetrieveAFieldvaluesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `FieldValuesResponseRetrieveAFieldvalues`
- **Error**: `ApiException<RetrieveAFieldvaluesError>` — **Case A (typed)**
- **Error accessors**: `TryGetFieldValues403ErrorModel([NotNullWhen(true)] out FieldValues403ErrorModel? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveAFieldvaluesRequest` | `src/Activecampaign/Requests/Fields/RetrieveAFieldvaluesRequest.cs` |
| `FieldValuesResponseRetrieveAFieldvalues` | `src/Activecampaign/Models/FieldValuesResponseRetrieveAFieldvalues.cs` |
| `RetrieveAFieldvaluesError` | `src/Activecampaign/Errors/RetrieveAFieldvaluesError.cs` |
| `FieldValues403ErrorModel` | `src/Activecampaign/Models/FieldValues403ErrorModel.cs` |

### RetrieveFields

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveFields(RetrieveFieldsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `filters[perstag]` ← `FiltersPerstag`
- **Returns**: `FieldsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `RetrieveFieldsRequest` | `src/Activecampaign/Requests/Fields/RetrieveFieldsRequest.cs` |
| `FieldsResponse` | `src/Activecampaign/Models/FieldsResponse.cs` |

### UpdateACustomFieldValueForContact

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateACustomFieldValueForContact(UpdateACustomFieldValueForContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `FieldValuesResponseUpdateACustomFieldValueForContact`
- **Error**: `ApiException<UpdateACustomFieldValueForContactError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateACustomFieldValueForContactRequest` | `src/Activecampaign/Requests/Fields/UpdateACustomFieldValueForContactRequest.cs` |
| `FieldValuesRequestUpdateACustomFieldValueForContact` | `src/Activecampaign/Models/FieldValuesRequestUpdateACustomFieldValueForContact.cs` |
| `FieldValuesResponseUpdateACustomFieldValueForContact` | `src/Activecampaign/Models/FieldValuesResponseUpdateACustomFieldValueForContact.cs` |
| `UpdateACustomFieldValueForContactError` | `src/Activecampaign/Errors/UpdateACustomFieldValueForContactError.cs` |

### UpdateAField

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateAField(UpdateAFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `FieldsResponseUpdateAField`
- **Error**: `ApiException<UpdateAFieldError>` — **Case A (typed)**
- **Error accessors**: `TryGetFields403ErrorModel([NotNullWhen(true)] out Fields403ErrorModel? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAFieldRequest` | `src/Activecampaign/Requests/Fields/UpdateAFieldRequest.cs` |
| `FieldsRequestUpdateAField` | `src/Activecampaign/Models/FieldsRequestUpdateAField.cs` |
| `FieldsResponseUpdateAField` | `src/Activecampaign/Models/FieldsResponseUpdateAField.cs` |
| `UpdateAFieldError` | `src/Activecampaign/Errors/UpdateAFieldError.cs` |
| `Fields403ErrorModel` | `src/Activecampaign/Models/Fields403ErrorModel.cs` |

