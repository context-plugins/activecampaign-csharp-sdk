<!-- Generated file — do not edit; regenerated with the SDK. -->

# Messages — operations

Accessor: `client.Messages` · Source: `src/Activecampaign/Api/Messages.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateANewMessage

- **Auth**: `options.ApiToken`
- **Signature**: `CreateANewMessage(CreateANewMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `MessagesResponse`
- **Error**: `ApiException<CreateANewMessageError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateANewMessageRequest` | `src/Activecampaign/Requests/Messages/CreateANewMessageRequest.cs` |
| `MessagesRequest` | `src/Activecampaign/Models/MessagesRequest.cs` |
| `MessagesResponse` | `src/Activecampaign/Models/MessagesResponse.cs` |
| `CreateANewMessageError` | `src/Activecampaign/Errors/CreateANewMessageError.cs` |

### DeleteAMessage

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteAMessage(DeleteAMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteAMessageError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAMessageRequest` | `src/Activecampaign/Requests/Messages/DeleteAMessageRequest.cs` |
| `DeleteAMessageError` | `src/Activecampaign/Errors/DeleteAMessageError.cs` |

### ListAllMessages

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllMessages(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `MessagesResponseListAllMessages`
- **Error**: `ApiException<ListAllMessagesError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MessagesResponseListAllMessages` | `src/Activecampaign/Models/MessagesResponseListAllMessages.cs` |
| `ListAllMessagesError` | `src/Activecampaign/Errors/ListAllMessagesError.cs` |

### RetrieveAMessage

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveAMessage(RetrieveAMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `MessagesResponseRetrieveAMessage`
- **Error**: `ApiException<RetrieveAMessageError>` — **Case A (typed)**
- **Error accessors**: `TryGetMessages404ErrorModel([NotNullWhen(true)] out Messages404ErrorModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveAMessageRequest` | `src/Activecampaign/Requests/Messages/RetrieveAMessageRequest.cs` |
| `MessagesResponseRetrieveAMessage` | `src/Activecampaign/Models/MessagesResponseRetrieveAMessage.cs` |
| `RetrieveAMessageError` | `src/Activecampaign/Errors/RetrieveAMessageError.cs` |
| `Messages404ErrorModel` | `src/Activecampaign/Models/Messages404ErrorModel.cs` |

### UpdateAMessage

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateAMessage(UpdateAMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `MessagesResponseUpdateAMessage`
- **Error**: `ApiException<UpdateAMessageError>` — **Case A (typed)**
- **Error accessors**: `TryGetMessages404ErrorModel([NotNullWhen(true)] out Messages404ErrorModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAMessageRequest` | `src/Activecampaign/Requests/Messages/UpdateAMessageRequest.cs` |
| `MessagesRequestUpdateAMessage` | `src/Activecampaign/Models/MessagesRequestUpdateAMessage.cs` |
| `MessagesResponseUpdateAMessage` | `src/Activecampaign/Models/MessagesResponseUpdateAMessage.cs` |
| `UpdateAMessageError` | `src/Activecampaign/Errors/UpdateAMessageError.cs` |
| `Messages404ErrorModel` | `src/Activecampaign/Models/Messages404ErrorModel.cs` |

