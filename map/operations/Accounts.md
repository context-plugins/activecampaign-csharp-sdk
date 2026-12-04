<!-- Generated file — do not edit; regenerated with the SDK. -->

# Accounts — operations

Accessor: `client.Accounts` · Source: `src/Activecampaign/Api/Accounts.cs` · 25 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BulkCreateACustomAccountFieldValue

- **Auth**: `options.ApiToken`
- **Signature**: `BulkCreateACustomAccountFieldValue(BulkCreateACustomAccountFieldValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AccountCustomFieldDataBulkCreateResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `BulkCreateACustomAccountFieldValueRequest` | `src/Activecampaign/Requests/Accounts/BulkCreateACustomAccountFieldValueRequest.cs` |
| `AccountCustomFieldDataBulkCreateRequest` | `src/Activecampaign/Models/AccountCustomFieldDataBulkCreateRequest.cs` |
| `AccountCustomFieldDataBulkCreateResponse` | `src/Activecampaign/Models/AccountCustomFieldDataBulkCreateResponse.cs` |

### BulkDeleteAccounts

- **Auth**: `options.ApiToken`
- **Signature**: `BulkDeleteAccounts(BulkDeleteAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `[]ids` ← `Ids`
- **Returns**: `AccountsBulkDeleteResponse`
- **Error**: `ApiException<BulkDeleteAccountsError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BulkDeleteAccountsRequest` | `src/Activecampaign/Requests/Accounts/BulkDeleteAccountsRequest.cs` |
| `AccountsBulkDeleteResponse` | `src/Activecampaign/Models/AccountsBulkDeleteResponse.cs` |
| `BulkDeleteAccountsError` | `src/Activecampaign/Errors/BulkDeleteAccountsError.cs` |

### BulkUpdateACustomAccountFieldValue

- **Auth**: `options.ApiToken`
- **Signature**: `BulkUpdateACustomAccountFieldValue(BulkUpdateACustomAccountFieldValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AccountCustomFieldDataBulkUpdateResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `BulkUpdateACustomAccountFieldValueRequest` | `src/Activecampaign/Requests/Accounts/BulkUpdateACustomAccountFieldValueRequest.cs` |
| `AccountCustomFieldDataBulkUpdateRequest` | `src/Activecampaign/Models/AccountCustomFieldDataBulkUpdateRequest.cs` |
| `AccountCustomFieldDataBulkUpdateResponse` | `src/Activecampaign/Models/AccountCustomFieldDataBulkUpdateResponse.cs` |

### CreateACustomFieldValue

- **Auth**: `options.ApiToken`
- **Signature**: `CreateACustomFieldValue(CreateACustomFieldValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AccountCustomFieldDataResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateACustomFieldValueRequest` | `src/Activecampaign/Requests/Accounts/CreateACustomFieldValueRequest.cs` |
| `AccountCustomFieldDataRequest` | `src/Activecampaign/Models/AccountCustomFieldDataRequest.cs` |
| `AccountCustomFieldDataResponse` | `src/Activecampaign/Models/AccountCustomFieldDataResponse.cs` |

### CreateACustomfieldmeta

- **Auth**: `options.ApiToken`
- **Signature**: `CreateACustomfieldmeta(CreateACustomfieldmetaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AccountCustomFieldMetaResponse`
- **Error**: `ApiException<CreateACustomfieldmetaError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateACustomfieldmetaRequest` | `src/Activecampaign/Requests/Accounts/CreateACustomfieldmetaRequest.cs` |
| `AccountCustomFieldMetaRequest` | `src/Activecampaign/Models/AccountCustomFieldMetaRequest.cs` |
| `AccountCustomFieldMetaResponse` | `src/Activecampaign/Models/AccountCustomFieldMetaResponse.cs` |
| `CreateACustomfieldmetaError` | `src/Activecampaign/Errors/CreateACustomfieldmetaError.cs` |

### CreateAnAccount1

- **Auth**: `options.ApiToken`
- **Signature**: `CreateAnAccount1(CreateAnAccount1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AccountContactsResponse`
- **Error**: `ApiException<CreateAnAccount1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountContacts422ErrorCreateAnAccount1([NotNullWhen(true)] out AccountContacts422ErrorCreateAnAccount1? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAnAccount1Request` | `src/Activecampaign/Requests/Accounts/CreateAnAccount1Request.cs` |
| `AccountContactsRequest` | `src/Activecampaign/Models/AccountContactsRequest.cs` |
| `AccountContactsResponse` | `src/Activecampaign/Models/AccountContactsResponse.cs` |
| `CreateAnAccount1Error` | `src/Activecampaign/Errors/CreateAnAccount1Error.cs` |
| `AccountContacts422ErrorCreateAnAccount1` | `src/Activecampaign/Models/AccountContacts422ErrorCreateAnAccount1.cs` |

### CreateAnAccountNew

- **Auth**: `options.ApiToken`
- **Signature**: `CreateAnAccountNew(CreateAnAccountNewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AccountsResponse`
- **Error**: `ApiException<CreateAnAccountNewError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccounts422ErrorCreateAnAccountNew([NotNullWhen(true)] out Accounts422ErrorCreateAnAccountNew? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAnAccountNewRequest` | `src/Activecampaign/Requests/Accounts/CreateAnAccountNewRequest.cs` |
| `AccountsRequest` | `src/Activecampaign/Models/AccountsRequest.cs` |
| `AccountsResponse` | `src/Activecampaign/Models/AccountsResponse.cs` |
| `CreateAnAccountNewError` | `src/Activecampaign/Errors/CreateAnAccountNewError.cs` |
| `Accounts422ErrorCreateAnAccountNew` | `src/Activecampaign/Models/Accounts422ErrorCreateAnAccountNew.cs` |

### CreateAnAccountNote

- **Auth**: `options.ApiToken`
- **Signature**: `CreateAnAccountNote(CreateAnAccountNoteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AccountsNotesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateAnAccountNoteRequest` | `src/Activecampaign/Requests/Accounts/CreateAnAccountNoteRequest.cs` |
| `AccountsNotesRequest` | `src/Activecampaign/Models/AccountsNotesRequest.cs` |
| `AccountsNotesResponse` | `src/Activecampaign/Models/AccountsNotesResponse.cs` |

### DeleteACustomField

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteACustomField(DeleteACustomFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AccountCustomFieldMetaResponseDeleteACustomField`
- **Error**: `ApiException<DeleteACustomFieldError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountCustomFieldMeta404ErrorModel([NotNullWhen(true)] out AccountCustomFieldMeta404ErrorModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteACustomFieldRequest` | `src/Activecampaign/Requests/Accounts/DeleteACustomFieldRequest.cs` |
| `AccountCustomFieldMetaResponseDeleteACustomField` | `src/Activecampaign/Models/AccountCustomFieldMetaResponseDeleteACustomField.cs` |
| `DeleteACustomFieldError` | `src/Activecampaign/Errors/DeleteACustomFieldError.cs` |
| `AccountCustomFieldMeta404ErrorModel` | `src/Activecampaign/Models/AccountCustomFieldMeta404ErrorModel.cs` |

### DeleteACustomFieldValue

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteACustomFieldValue(DeleteACustomFieldValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AccountCustomFieldDataResponseDeleteACustomFieldValue`
- **Error**: `ApiException<DeleteACustomFieldValueError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountCustomFieldData404ErrorModel([NotNullWhen(true)] out AccountCustomFieldData404ErrorModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteACustomFieldValueRequest` | `src/Activecampaign/Requests/Accounts/DeleteACustomFieldValueRequest.cs` |
| `AccountCustomFieldDataResponseDeleteACustomFieldValue` | `src/Activecampaign/Models/AccountCustomFieldDataResponseDeleteACustomFieldValue.cs` |
| `DeleteACustomFieldValueError` | `src/Activecampaign/Errors/DeleteACustomFieldValueError.cs` |
| `AccountCustomFieldData404ErrorModel` | `src/Activecampaign/Models/AccountCustomFieldData404ErrorModel.cs` |

### DeleteAnAccount

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteAnAccount(DeleteAnAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteAnAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAnAccountRequest` | `src/Activecampaign/Requests/Accounts/DeleteAnAccountRequest.cs` |
| `DeleteAnAccountError` | `src/Activecampaign/Errors/DeleteAnAccountError.cs` |

### DeleteAnAssociation1

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteAnAssociation1(DeleteAnAssociation1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteAnAssociation1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountContacts404ErrorModel([NotNullWhen(true)] out AccountContacts404ErrorModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAnAssociation1Request` | `src/Activecampaign/Requests/Accounts/DeleteAnAssociation1Request.cs` |
| `DeleteAnAssociation1Error` | `src/Activecampaign/Errors/DeleteAnAssociation1Error.cs` |
| `AccountContacts404ErrorModel` | `src/Activecampaign/Models/AccountContacts404ErrorModel.cs` |

### ListAllAccounts

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllAccounts(ListAllAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `search` ← `Search`, `count_deals` ← `CountDeals`
- **Returns**: `JsonElement`
- **Error**: `ApiException<ListAllAccountsError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAllAccountsRequest` | `src/Activecampaign/Requests/Accounts/ListAllAccountsRequest.cs` |
| `ListAllAccountsError` | `src/Activecampaign/Errors/ListAllAccountsError.cs` |

### ListAllAssociations1

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllAssociations1(ListAllAssociations1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `filters[contact]` ← `FiltersContact`, `filters[account]` ← `FiltersAccount`
- **Returns**: `AccountContactsResponseListAllAssociations1`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListAllAssociations1Request` | `src/Activecampaign/Requests/Accounts/ListAllAssociations1Request.cs` |
| `AccountContactsResponseListAllAssociations1` | `src/Activecampaign/Models/AccountContactsResponseListAllAssociations1.cs` |

### ListAllCustomFieldValues2

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllCustomFieldValues2(ListAllCustomFieldValues2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `filters[customerAccountId]` ← `FiltersCustomerAccountId`
- **Returns**: `AccountCustomFieldDataResponseListAllCustomFieldValues2`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListAllCustomFieldValues2Request` | `src/Activecampaign/Requests/Accounts/ListAllCustomFieldValues2Request.cs` |
| `AccountCustomFieldDataResponseListAllCustomFieldValues2` | `src/Activecampaign/Models/AccountCustomFieldDataResponseListAllCustomFieldValues2.cs` |

### ListAllCustomFieldsMeta

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllCustomFieldsMeta(ListAllCustomFieldsMetaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`
- **Returns**: `AccountCustomFieldMetaResponseListAllCustomFieldsMeta`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListAllCustomFieldsMetaRequest` | `src/Activecampaign/Requests/Accounts/ListAllCustomFieldsMetaRequest.cs` |
| `AccountCustomFieldMetaResponseListAllCustomFieldsMeta` | `src/Activecampaign/Models/AccountCustomFieldMetaResponseListAllCustomFieldsMeta.cs` |

### RetrieveACustomFieldMeta

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveACustomFieldMeta(RetrieveACustomFieldMetaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AccountCustomFieldMetaResponse`
- **Error**: `ApiException<RetrieveACustomFieldMetaError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountCustomFieldMeta404ErrorModel([NotNullWhen(true)] out AccountCustomFieldMeta404ErrorModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveACustomFieldMetaRequest` | `src/Activecampaign/Requests/Accounts/RetrieveACustomFieldMetaRequest.cs` |
| `AccountCustomFieldMetaResponse` | `src/Activecampaign/Models/AccountCustomFieldMetaResponse.cs` |
| `RetrieveACustomFieldMetaError` | `src/Activecampaign/Errors/RetrieveACustomFieldMetaError.cs` |
| `AccountCustomFieldMeta404ErrorModel` | `src/Activecampaign/Models/AccountCustomFieldMeta404ErrorModel.cs` |

### RetrieveACustomFieldValue

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveACustomFieldValue(RetrieveACustomFieldValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AccountCustomFieldDataResponseRetrieveACustomFieldValue`
- **Error**: `ApiException<RetrieveACustomFieldValueError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountCustomFieldData404ErrorModel([NotNullWhen(true)] out AccountCustomFieldData404ErrorModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveACustomFieldValueRequest` | `src/Activecampaign/Requests/Accounts/RetrieveACustomFieldValueRequest.cs` |
| `AccountCustomFieldDataResponseRetrieveACustomFieldValue` | `src/Activecampaign/Models/AccountCustomFieldDataResponseRetrieveACustomFieldValue.cs` |
| `RetrieveACustomFieldValueError` | `src/Activecampaign/Errors/RetrieveACustomFieldValueError.cs` |
| `AccountCustomFieldData404ErrorModel` | `src/Activecampaign/Models/AccountCustomFieldData404ErrorModel.cs` |

### RetrieveAnAccount

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveAnAccount(RetrieveAnAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AccountsResponseRetrieveAnAccount`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `RetrieveAnAccountRequest` | `src/Activecampaign/Requests/Accounts/RetrieveAnAccountRequest.cs` |
| `AccountsResponseRetrieveAnAccount` | `src/Activecampaign/Models/AccountsResponseRetrieveAnAccount.cs` |

### RetrieveAnAssociation

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveAnAssociation(RetrieveAnAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AccountContactsResponseRetrieveAnAssociation`
- **Error**: `ApiException<RetrieveAnAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountContacts404ErrorModel([NotNullWhen(true)] out AccountContacts404ErrorModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveAnAssociationRequest` | `src/Activecampaign/Requests/Accounts/RetrieveAnAssociationRequest.cs` |
| `AccountContactsResponseRetrieveAnAssociation` | `src/Activecampaign/Models/AccountContactsResponseRetrieveAnAssociation.cs` |
| `RetrieveAnAssociationError` | `src/Activecampaign/Errors/RetrieveAnAssociationError.cs` |
| `AccountContacts404ErrorModel` | `src/Activecampaign/Models/AccountContacts404ErrorModel.cs` |

### UpdateAAccountNote

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateAAccountNote(UpdateAAccountNoteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Noteid`
- **Returns**: `AccountsNotesResponseUpdateAAccountNote`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateAAccountNoteRequest` | `src/Activecampaign/Requests/Accounts/UpdateAAccountNoteRequest.cs` |
| `AccountsNotesRequest` | `src/Activecampaign/Models/AccountsNotesRequest.cs` |
| `AccountsNotesResponseUpdateAAccountNote` | `src/Activecampaign/Models/AccountsNotesResponseUpdateAAccountNote.cs` |

### UpdateACustomField

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateACustomField(UpdateACustomFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AccountCustomFieldMetaResponse`
- **Error**: `ApiException<UpdateACustomFieldError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountCustomFieldMeta404ErrorModel([NotNullWhen(true)] out AccountCustomFieldMeta404ErrorModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateACustomFieldRequest` | `src/Activecampaign/Requests/Accounts/UpdateACustomFieldRequest.cs` |
| `AccountCustomFieldMetaRequestUpdateACustomField` | `src/Activecampaign/Models/AccountCustomFieldMetaRequestUpdateACustomField.cs` |
| `AccountCustomFieldMetaResponse` | `src/Activecampaign/Models/AccountCustomFieldMetaResponse.cs` |
| `UpdateACustomFieldError` | `src/Activecampaign/Errors/UpdateACustomFieldError.cs` |
| `AccountCustomFieldMeta404ErrorModel` | `src/Activecampaign/Models/AccountCustomFieldMeta404ErrorModel.cs` |

### UpdateACustomFieldValue

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateACustomFieldValue(UpdateACustomFieldValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AccountCustomFieldDataResponseUpdateACustomFieldValue`
- **Error**: `ApiException<UpdateACustomFieldValueError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountCustomFieldData404ErrorModel([NotNullWhen(true)] out AccountCustomFieldData404ErrorModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateACustomFieldValueRequest` | `src/Activecampaign/Requests/Accounts/UpdateACustomFieldValueRequest.cs` |
| `AccountCustomFieldDataRequestUpdateACustomFieldValue` | `src/Activecampaign/Models/AccountCustomFieldDataRequestUpdateACustomFieldValue.cs` |
| `AccountCustomFieldDataResponseUpdateACustomFieldValue` | `src/Activecampaign/Models/AccountCustomFieldDataResponseUpdateACustomFieldValue.cs` |
| `UpdateACustomFieldValueError` | `src/Activecampaign/Errors/UpdateACustomFieldValueError.cs` |
| `AccountCustomFieldData404ErrorModel` | `src/Activecampaign/Models/AccountCustomFieldData404ErrorModel.cs` |

### UpdateAnAccountNew

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateAnAccountNew(UpdateAnAccountNewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AccountsResponse`
- **Error**: `ApiException<UpdateAnAccountNewError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAnAccountNewRequest` | `src/Activecampaign/Requests/Accounts/UpdateAnAccountNewRequest.cs` |
| `AccountsRequestUpdateAnAccountNew` | `src/Activecampaign/Models/AccountsRequestUpdateAnAccountNew.cs` |
| `AccountsResponse` | `src/Activecampaign/Models/AccountsResponse.cs` |
| `UpdateAnAccountNewError` | `src/Activecampaign/Errors/UpdateAnAccountNewError.cs` |

### UpdateAnAssociation1

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateAnAssociation1(UpdateAnAssociation1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AccountContactsResponseUpdateAnAssociation1`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateAnAssociation1Request` | `src/Activecampaign/Requests/Accounts/UpdateAnAssociation1Request.cs` |
| `AccountContactsRequest` | `src/Activecampaign/Models/AccountContactsRequest.cs` |
| `AccountContactsResponseUpdateAnAssociation1` | `src/Activecampaign/Models/AccountContactsResponseUpdateAnAssociation1.cs` |

