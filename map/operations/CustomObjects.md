<!-- Generated file — do not edit; regenerated with the SDK. -->

# CustomObjects — operations

Accessor: `client.CustomObjects` · Source: `src/Activecampaign/Api/CustomObjects.cs` · 13 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAChildSchema

- **Auth**: `options.ApiToken`
- **Signature**: `CreateAChildSchema(CreateAChildSchemaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `CustomObjectsSchemasChildResponse`
- **Error**: `ApiException<CreateAChildSchemaError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAChildSchemaRequest` | `src/Activecampaign/Requests/CustomObjects/CreateAChildSchemaRequest.cs` |
| `CustomObjectsSchemasChildResponse` | `src/Activecampaign/Models/CustomObjectsSchemasChildResponse.cs` |
| `CreateAChildSchemaError` | `src/Activecampaign/Errors/CreateAChildSchemaError.cs` |

### CreateAPublicSchema

- **Auth**: `options.ApiToken`
- **Signature**: `CreateAPublicSchema(CreateAPublicSchemaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CustomObjectsSchemasPublicResponse`
- **Error**: `ApiException<CreateAPublicSchemaError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAPublicSchemaRequest` | `src/Activecampaign/Requests/CustomObjects/CreateAPublicSchemaRequest.cs` |
| `CustomObjectsSchemasPublicRequest` | `src/Activecampaign/Models/CustomObjectsSchemasPublicRequest.cs` |
| `CustomObjectsSchemasPublicResponse` | `src/Activecampaign/Models/CustomObjectsSchemasPublicResponse.cs` |
| `CreateAPublicSchemaError` | `src/Activecampaign/Errors/CreateAPublicSchemaError.cs` |

### CreateASchema

- **Auth**: `options.ApiToken`
- **Signature**: `CreateASchema(CreateASchemaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CustomObjectsSchemasResponseWithSchema`
- **Error**: `ApiException<CreateASchemaError>` — **Case A (typed)**
- **Error accessors**: `TryGetCustomObjectsSchemasResponseCreateASchema([NotNullWhen(true)] out CustomObjectsSchemasResponseCreateASchema? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateASchemaRequest` | `src/Activecampaign/Requests/CustomObjects/CreateASchemaRequest.cs` |
| `CustomObjectsSchemasRequest` | `src/Activecampaign/Models/CustomObjectsSchemasRequest.cs` |
| `CustomObjectsSchemasResponseWithSchema` | `src/Activecampaign/Models/CustomObjectsSchemasResponseWithSchema.cs` |
| `CreateASchemaError` | `src/Activecampaign/Errors/CreateASchemaError.cs` |
| `CustomObjectsSchemasResponseCreateASchema` | `src/Activecampaign/Models/AnyOf/CustomObjectsSchemasResponseCreateASchema.cs` |

### CreateOrUpdateRecord

- **Auth**: `options.ApiToken`
- **Signature**: `CreateOrUpdateRecord(CreateOrUpdateRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SchemaId`
- **Returns**: `CustomObjectsRecordsResponseCreateOrUpdateRecord`
- **Error**: `ApiException<CreateOrUpdateRecordError>` — **Case A (typed)**
- **Error accessors**: `TryGetCustomObjectsRecords400ErrorModel([NotNullWhen(true)] out CustomObjectsRecords400ErrorModel? value)` [400] · `TryGetCustomObjectsRecords422ErrorCreateOrUpdateRecord([NotNullWhen(true)] out CustomObjectsRecords422ErrorCreateOrUpdateRecord? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateOrUpdateRecordRequest` | `src/Activecampaign/Requests/CustomObjects/CreateOrUpdateRecordRequest.cs` |
| `CustomObjectsRecordsRequest` | `src/Activecampaign/Models/CustomObjectsRecordsRequest.cs` |
| `CustomObjectsRecordsResponseCreateOrUpdateRecord` | `src/Activecampaign/Models/CustomObjectsRecordsResponseCreateOrUpdateRecord.cs` |
| `CreateOrUpdateRecordError` | `src/Activecampaign/Errors/CreateOrUpdateRecordError.cs` |
| `CustomObjectsRecords400ErrorModel` | `src/Activecampaign/Models/CustomObjectsRecords400ErrorModel.cs` |
| `CustomObjectsRecords422ErrorCreateOrUpdateRecord` | `src/Activecampaign/Models/CustomObjectsRecords422ErrorCreateOrUpdateRecord.cs` |

### DeleteAField1

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteAField1(DeleteAField1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SchemaId`, `FieldId`
- **Query params (wire ← C#)**: `showFields` ← `ShowFields`
- **Returns**: `CustomObjectsSchemasFieldsResponseDeleteAField1`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteAField1Request` | `src/Activecampaign/Requests/CustomObjects/DeleteAField1Request.cs` |
| `CustomObjectsSchemasFieldsResponseDeleteAField1` | `src/Activecampaign/Models/AnyOf/CustomObjectsSchemasFieldsResponseDeleteAField1.cs` |

### DeleteARecord

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteARecord(DeleteARecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SchemaId`, `RecordId`
- **Returns**: `JsonElement`
- **Error**: `ApiException<DeleteARecordError>` — **Case A (typed)**
- **Error accessors**: `TryGetCustomObjectsRecords400ErrorModel([NotNullWhen(true)] out CustomObjectsRecords400ErrorModel? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteARecordRequest` | `src/Activecampaign/Requests/CustomObjects/DeleteARecordRequest.cs` |
| `DeleteARecordError` | `src/Activecampaign/Errors/DeleteARecordError.cs` |
| `CustomObjectsRecords400ErrorModel` | `src/Activecampaign/Models/CustomObjectsRecords400ErrorModel.cs` |

### DeleteARecordByExternalId

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteARecordByExternalId(DeleteARecordByExternalIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SchemaId`, `ExternalId`
- **Returns**: `JsonElement`
- **Error**: `ApiException<DeleteARecordByExternalIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetCustomObjectsRecordsExternal400ErrorDeleteARecordByExternalId([NotNullWhen(true)] out CustomObjectsRecordsExternal400ErrorDeleteARecordByExternalId? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteARecordByExternalIdRequest` | `src/Activecampaign/Requests/CustomObjects/DeleteARecordByExternalIdRequest.cs` |
| `DeleteARecordByExternalIdError` | `src/Activecampaign/Errors/DeleteARecordByExternalIdError.cs` |
| `CustomObjectsRecordsExternal400ErrorDeleteARecordByExternalId` | `src/Activecampaign/Models/CustomObjectsRecordsExternal400ErrorDeleteARecordByExternalId.cs` |

### DeleteASchema

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteASchema(DeleteASchemaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `JsonElement`
- **Error**: `ApiException<DeleteASchemaError>` — **Case A (typed)**
- **Error accessors**: `TryGetCustomObjectsSchemas404ErrorModel([NotNullWhen(true)] out CustomObjectsSchemas404ErrorModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteASchemaRequest` | `src/Activecampaign/Requests/CustomObjects/DeleteASchemaRequest.cs` |
| `DeleteASchemaError` | `src/Activecampaign/Errors/DeleteASchemaError.cs` |
| `CustomObjectsSchemas404ErrorModel` | `src/Activecampaign/Models/CustomObjectsSchemas404ErrorModel.cs` |

### GetASingleRecord

- **Auth**: `options.ApiToken`
- **Signature**: `GetASingleRecord(GetASingleRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SchemaId`, `RecordId`
- **Returns**: `CustomObjectsRecordsResponseGetASingleRecord`
- **Error**: `ApiException<GetASingleRecordError>` — **Case A (typed)**
- **Error accessors**: `TryGetCustomObjectsRecords400ErrorModel([NotNullWhen(true)] out CustomObjectsRecords400ErrorModel? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetASingleRecordRequest` | `src/Activecampaign/Requests/CustomObjects/GetASingleRecordRequest.cs` |
| `CustomObjectsRecordsResponseGetASingleRecord` | `src/Activecampaign/Models/CustomObjectsRecordsResponseGetASingleRecord.cs` |
| `GetASingleRecordError` | `src/Activecampaign/Errors/GetASingleRecordError.cs` |
| `CustomObjectsRecords400ErrorModel` | `src/Activecampaign/Models/CustomObjectsRecords400ErrorModel.cs` |

### ListAllSchemas

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllSchemas(ListAllSchemasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `offset` ← `Offset`, `orders` ← `Orders`, `filters` ← `Filters`, `showFields` ← `ShowFields`
- **Returns**: `CustomObjectsSchemasResponse`
- **Error**: `ApiException<ListAllSchemasError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAllSchemasRequest` | `src/Activecampaign/Requests/CustomObjects/ListAllSchemasRequest.cs` |
| `CustomObjectsSchemasResponse` | `src/Activecampaign/Models/CustomObjectsSchemasResponse.cs` |
| `ListAllSchemasError` | `src/Activecampaign/Errors/ListAllSchemasError.cs` |

### ListRecordsCreatedFromASchema

- **Auth**: `options.ApiToken`
- **Signature**: `ListRecordsCreatedFromASchema(ListRecordsCreatedFromASchemaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SchemaId`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `offset` ← `Offset`, `filters` ← `Filters`
- **Returns**: `CustomObjectsRecordsResponse`
- **Error**: `ApiException<ListRecordsCreatedFromASchemaError>` — **Case A (typed)**
- **Error accessors**: `TryGetCustomObjectsRecords400ErrorModel([NotNullWhen(true)] out CustomObjectsRecords400ErrorModel? value)` [400] · `TryGetCustomObjectsRecords404ErrorListRecordsCreatedFromASchema([NotNullWhen(true)] out CustomObjectsRecords404ErrorListRecordsCreatedFromASchema? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRecordsCreatedFromASchemaRequest` | `src/Activecampaign/Requests/CustomObjects/ListRecordsCreatedFromASchemaRequest.cs` |
| `CustomObjectsRecordsResponse` | `src/Activecampaign/Models/CustomObjectsRecordsResponse.cs` |
| `ListRecordsCreatedFromASchemaError` | `src/Activecampaign/Errors/ListRecordsCreatedFromASchemaError.cs` |
| `CustomObjectsRecords400ErrorModel` | `src/Activecampaign/Models/CustomObjectsRecords400ErrorModel.cs` |
| `CustomObjectsRecords404ErrorListRecordsCreatedFromASchema` | `src/Activecampaign/Models/CustomObjectsRecords404ErrorListRecordsCreatedFromASchema.cs` |

### RetrieveASchema

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveASchema(RetrieveASchemaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `showFields` ← `ShowFields`
- **Returns**: `CustomObjectsSchemasResponseWithSchema`
- **Error**: `ApiException<RetrieveASchemaError>` — **Case A (typed)**
- **Error accessors**: `TryGetCustomObjectsSchemas404ErrorModel([NotNullWhen(true)] out CustomObjectsSchemas404ErrorModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveASchemaRequest` | `src/Activecampaign/Requests/CustomObjects/RetrieveASchemaRequest.cs` |
| `CustomObjectsSchemasResponseWithSchema` | `src/Activecampaign/Models/CustomObjectsSchemasResponseWithSchema.cs` |
| `RetrieveASchemaError` | `src/Activecampaign/Errors/RetrieveASchemaError.cs` |
| `CustomObjectsSchemas404ErrorModel` | `src/Activecampaign/Models/CustomObjectsSchemas404ErrorModel.cs` |

### UpdateASchema

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateASchema(UpdateASchemaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SchemaId`
- **Query params (wire ← C#)**: `showFields` ← `ShowFields`
- **Returns**: `CustomObjectsSchemasResponseUpdateASchema`
- **Error**: `ApiException<UpdateASchemaError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [404] · `TryGetCustomObjectsSchemas422ErrorUpdateASchema([NotNullWhen(true)] out CustomObjectsSchemas422ErrorUpdateASchema? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateASchemaRequest` | `src/Activecampaign/Requests/CustomObjects/UpdateASchemaRequest.cs` |
| `CustomObjectsSchemasRequestUpdateASchema` | `src/Activecampaign/Models/CustomObjectsSchemasRequestUpdateASchema.cs` |
| `CustomObjectsSchemasResponseUpdateASchema` | `src/Activecampaign/Models/CustomObjectsSchemasResponseUpdateASchema.cs` |
| `UpdateASchemaError` | `src/Activecampaign/Errors/UpdateASchemaError.cs` |
| `CustomObjectsSchemas422ErrorUpdateASchema` | `src/Activecampaign/Models/CustomObjectsSchemas422ErrorUpdateASchema.cs` |

