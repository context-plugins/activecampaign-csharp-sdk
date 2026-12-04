<!-- Generated file — do not edit; regenerated with the SDK. -->

# Users — operations

Accessor: `client.Users` · Source: `src/Activecampaign/Api/Users.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateUser

- **Auth**: `options.ApiToken`
- **Signature**: `CreateUser(CreateUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UsersResponse`
- **Error**: `ApiException<CreateUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateUserRequest` | `src/Activecampaign/Requests/Users/CreateUserRequest.cs` |
| `UsersRequest` | `src/Activecampaign/Models/UsersRequest.cs` |
| `UsersResponse` | `src/Activecampaign/Models/UsersResponse.cs` |
| `CreateUserError` | `src/Activecampaign/Errors/CreateUserError.cs` |

### DeleteUser

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteUser(DeleteUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteUserRequest` | `src/Activecampaign/Requests/Users/DeleteUserRequest.cs` |
| `DeleteUserError` | `src/Activecampaign/Errors/DeleteUserError.cs` |

### GetUser

- **Auth**: `options.ApiToken`
- **Signature**: `GetUser(GetUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `UsersResponseGetUser`
- **Error**: `ApiException<GetUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetUserRequest` | `src/Activecampaign/Requests/Users/GetUserRequest.cs` |
| `UsersResponseGetUser` | `src/Activecampaign/Models/UsersResponseGetUser.cs` |
| `GetUserError` | `src/Activecampaign/Errors/GetUserError.cs` |

### GetUserEmail

- **Auth**: `options.ApiToken`
- **Signature**: `GetUserEmail(GetUserEmailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Email`
- **Returns**: `UsersEmailResponse`
- **Error**: `ApiException<GetUserEmailError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetUserEmailRequest` | `src/Activecampaign/Requests/Users/GetUserEmailRequest.cs` |
| `UsersEmailResponse` | `src/Activecampaign/Models/UsersEmailResponse.cs` |
| `GetUserEmailError` | `src/Activecampaign/Errors/GetUserEmailError.cs` |

### GetUserLoggedin

- **Auth**: `options.ApiToken`
- **Signature**: `GetUserLoggedin(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UsersMeResponse`
- **Error**: `ApiException<GetUserLoggedinError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UsersMeResponse` | `src/Activecampaign/Models/UsersMeResponse.cs` |
| `GetUserLoggedinError` | `src/Activecampaign/Errors/GetUserLoggedinError.cs` |

### GetUserUsername

- **Auth**: `options.ApiToken`
- **Signature**: `GetUserUsername(GetUserUsernameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Username`
- **Returns**: `UsersUsernameResponse`
- **Error**: `ApiException<GetUserUsernameError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetUserUsernameRequest` | `src/Activecampaign/Requests/Users/GetUserUsernameRequest.cs` |
| `UsersUsernameResponse` | `src/Activecampaign/Models/UsersUsernameResponse.cs` |
| `GetUserUsernameError` | `src/Activecampaign/Errors/GetUserUsernameError.cs` |

### ListAllUsers

- **Auth**: `options.ApiToken`
- **Signature**: `ListAllUsers(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UsersResponseListAllUsers`
- **Error**: `ApiException<ListAllUsersError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UsersResponseListAllUsers` | `src/Activecampaign/Models/UsersResponseListAllUsers.cs` |
| `ListAllUsersError` | `src/Activecampaign/Errors/ListAllUsersError.cs` |

### UpdateUser

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateUser(UpdateUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `UsersResponseUpdateUser`
- **Error**: `ApiException<UpdateUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateUserRequest` | `src/Activecampaign/Requests/Users/UpdateUserRequest.cs` |
| `UsersRequestUpdateUser` | `src/Activecampaign/Models/UsersRequestUpdateUser.cs` |
| `UsersResponseUpdateUser` | `src/Activecampaign/Models/UsersResponseUpdateUser.cs` |
| `UpdateUserError` | `src/Activecampaign/Errors/UpdateUserError.cs` |

