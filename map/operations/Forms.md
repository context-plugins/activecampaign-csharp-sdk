<!-- Generated file — do not edit; regenerated with the SDK. -->

# Forms — operations

Accessor: `client.Forms` · Source: `src/Activecampaign/Api/Forms.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteFormsId

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteFormsId(DeleteFormsIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `JsonElement`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteFormsIdRequest` | `src/Activecampaign/Requests/Forms/DeleteFormsIdRequest.cs` |

### Forms1

- **Auth**: `options.ApiToken`
- **Signature**: `Forms1(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `FormsResponseForms1`
- **Error**: `ApiException<Forms1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `FormsResponseForms1` | `src/Activecampaign/Models/FormsResponseForms1.cs` |
| `Forms1Error` | `src/Activecampaign/Errors/Forms1Error.cs` |

### PostFormoptin

- **Auth**: `options.ApiToken`
- **Signature**: `PostFormoptin(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

### PostForms

- **Auth**: `options.ApiToken`
- **Signature**: `PostForms(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

### PutFormsId

- **Auth**: `options.ApiToken`
- **Signature**: `PutFormsId(PutFormsIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `PutFormsIdRequest` | `src/Activecampaign/Requests/Forms/PutFormsIdRequest.cs` |

### RetrieveForms

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveForms(RetrieveFormsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `FormsResponse`
- **Error**: `ApiException<RetrieveFormsError>` — **Case A (typed)**
- **Error accessors**: `TryGetForms403ErrorRetrieveForms([NotNullWhen(true)] out Forms403ErrorRetrieveForms? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveFormsRequest` | `src/Activecampaign/Requests/Forms/RetrieveFormsRequest.cs` |
| `FormsResponse` | `src/Activecampaign/Models/FormsResponse.cs` |
| `RetrieveFormsError` | `src/Activecampaign/Errors/RetrieveFormsError.cs` |
| `Forms403ErrorRetrieveForms` | `src/Activecampaign/Models/Forms403ErrorRetrieveForms.cs` |

