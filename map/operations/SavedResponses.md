<!-- Generated file — do not edit; regenerated with the SDK. -->

# SavedResponses — operations

Accessor: `client.SavedResponses` · Source: `src/Activecampaign/Api/SavedResponses.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetASavedresponse

- **Auth**: `options.ApiToken`
- **Signature**: `GetASavedresponse(GetASavedresponseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `SavedResponsesResponseGetASavedresponse`
- **Error**: `ApiException<GetASavedresponseError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetASavedresponseRequest` | `src/Activecampaign/Requests/SavedResponses/GetASavedresponseRequest.cs` |
| `SavedResponsesResponseGetASavedresponse` | `src/Activecampaign/Models/SavedResponsesResponseGetASavedresponse.cs` |
| `GetASavedresponseError` | `src/Activecampaign/Errors/GetASavedresponseError.cs` |

### ListAllSavedResponses

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllSavedResponses(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SavedResponsesResponseListAllSavedResponses`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `SavedResponsesResponseListAllSavedResponses` | `src/Activecampaign/Models/SavedResponsesResponseListAllSavedResponses.cs` |

### RetrieveASavedresponse

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveASavedresponse(RetrieveASavedresponseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RetrieveASavedresponseError>` — **Case A (typed)**
- **Error accessors**: `TryGetSavedResponses404ErrorRetrieveASavedresponse([NotNullWhen(true)] out SavedResponses404ErrorRetrieveASavedresponse? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveASavedresponseRequest` | `src/Activecampaign/Requests/SavedResponses/RetrieveASavedresponseRequest.cs` |
| `RetrieveASavedresponseError` | `src/Activecampaign/Errors/RetrieveASavedresponseError.cs` |
| `SavedResponses404ErrorRetrieveASavedresponse` | `src/Activecampaign/Models/SavedResponses404ErrorRetrieveASavedresponse.cs` |

### SavedResponsesInvoke

- **Auth**: `options.ApiToken`
- **Signature**: `SavedResponsesInvoke(SavedResponsesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SavedResponsesResponse`
- **Error**: `ApiException<SavedResponsesError>` — **Case A (typed)**
- **Error accessors**: `TryGetSavedResponses422ErrorSavedResponses([NotNullWhen(true)] out SavedResponses422ErrorSavedResponses? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SavedResponsesOperationRequest` | `src/Activecampaign/Requests/SavedResponses/SavedResponsesOperationRequest.cs` |
| `SavedResponsesRequest` | `src/Activecampaign/Models/SavedResponsesRequest.cs` |
| `SavedResponsesResponse` | `src/Activecampaign/Models/SavedResponsesResponse.cs` |
| `SavedResponsesError` | `src/Activecampaign/Errors/SavedResponsesError.cs` |
| `SavedResponses422ErrorSavedResponses` | `src/Activecampaign/Models/SavedResponses422ErrorSavedResponses.cs` |

### UpdateASavedResponse

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateASavedResponse(UpdateASavedResponseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `SavedResponsesResponseUpdateASavedResponse`
- **Error**: `ApiException<UpdateASavedResponseError>` — **Case A (typed)**
- **Error accessors**: `TryGetSavedResponses422ErrorUpdateASavedResponseModel([NotNullWhen(true)] out SavedResponses422ErrorUpdateASavedResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateASavedResponseRequest` | `src/Activecampaign/Requests/SavedResponses/UpdateASavedResponseRequest.cs` |
| `SavedResponsesRequestUpdateASavedResponse` | `src/Activecampaign/Models/SavedResponsesRequestUpdateASavedResponse.cs` |
| `SavedResponsesResponseUpdateASavedResponse` | `src/Activecampaign/Models/SavedResponsesResponseUpdateASavedResponse.cs` |
| `UpdateASavedResponseError` | `src/Activecampaign/Errors/UpdateASavedResponseError.cs` |
| `SavedResponses422ErrorUpdateASavedResponseModel` | `src/Activecampaign/Models/SavedResponses422ErrorUpdateASavedResponseModel.cs` |

