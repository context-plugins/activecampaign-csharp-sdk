<!-- Generated file — do not edit; regenerated with the SDK. -->

# AiCustomizationProfiles — operations

Accessor: `client.AiCustomizationProfiles` · Source: `src/Activecampaign/Api/AiCustomizationProfiles.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteAiCustomizationsProfilesDelete

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerApiKey` OR `options.PartnerJwtBearerAuth`
- **Signature**: `DeleteAiCustomizationsProfilesDelete(DeleteAiCustomizationsProfilesDeleteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteAiCustomizationsProfilesDeleteError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400, 404] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAiCustomizationsProfilesDeleteRequest` | `src/Activecampaign/Requests/AiCustomizationProfiles/DeleteAiCustomizationsProfilesDeleteRequest.cs` |
| `DeleteAiCustomizationsProfilesDeleteError` | `src/Activecampaign/Errors/DeleteAiCustomizationsProfilesDeleteError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

### GetAiCustomizationsProfilesGet

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerApiKey` OR `options.PartnerJwtBearerAuth`
- **Signature**: `GetAiCustomizationsProfilesGet(GetAiCustomizationsProfilesGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ProfileResponse`
- **Error**: `ApiException<GetAiCustomizationsProfilesGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400, 404] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAiCustomizationsProfilesGetRequest` | `src/Activecampaign/Requests/AiCustomizationProfiles/GetAiCustomizationsProfilesGetRequest.cs` |
| `ProfileResponse` | `src/Activecampaign/Models/ProfileResponse.cs` |
| `GetAiCustomizationsProfilesGetError` | `src/Activecampaign/Errors/GetAiCustomizationsProfilesGetError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

### GetAiCustomizationsProfilesGetByChildAccount

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerJwtBearerAuth`
- **Signature**: `GetAiCustomizationsProfilesGetByChildAccount(GetAiCustomizationsProfilesGetByChildAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChildAccountId`
- **Returns**: `ApiAiCustomizationsV1ProfilesChildAccountsResponse`
- **Error**: `ApiException<GetAiCustomizationsProfilesGetByChildAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400, 404] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAiCustomizationsProfilesGetByChildAccountRequest` | `src/Activecampaign/Requests/AiCustomizationProfiles/GetAiCustomizationsProfilesGetByChildAccountRequest.cs` |
| `ApiAiCustomizationsV1ProfilesChildAccountsResponse` | `src/Activecampaign/Models/ApiAiCustomizationsV1ProfilesChildAccountsResponse.cs` |
| `GetAiCustomizationsProfilesGetByChildAccountError` | `src/Activecampaign/Errors/GetAiCustomizationsProfilesGetByChildAccountError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

### GetAiCustomizationsProfilesList

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerApiKey` OR `options.PartnerJwtBearerAuth`
- **Signature**: `GetAiCustomizationsProfilesList(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ProfileListResponse`
- **Error**: `ApiException<GetAiCustomizationsProfilesListError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400, 404] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ProfileListResponse` | `src/Activecampaign/Models/ProfileListResponse.cs` |
| `GetAiCustomizationsProfilesListError` | `src/Activecampaign/Errors/GetAiCustomizationsProfilesListError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

### PatchAiCustomizationsProfilesAssignAccounts

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerApiKey` OR `options.PartnerJwtBearerAuth`
- **Signature**: `PatchAiCustomizationsProfilesAssignAccounts(PatchAiCustomizationsProfilesAssignAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PatchAiCustomizationsProfilesAssignAccountsError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400, 403, 404, 422] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchAiCustomizationsProfilesAssignAccountsRequest` | `src/Activecampaign/Requests/AiCustomizationProfiles/PatchAiCustomizationsProfilesAssignAccountsRequest.cs` |
| `AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsOneOf` | `src/Activecampaign/Models/AnyOf/AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsOneOf.cs` |
| `PatchAiCustomizationsProfilesAssignAccountsError` | `src/Activecampaign/Errors/PatchAiCustomizationsProfilesAssignAccountsError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

### PatchAiCustomizationsProfilesUpdate

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerApiKey` OR `options.PartnerJwtBearerAuth`
- **Signature**: `PatchAiCustomizationsProfilesUpdate(PatchAiCustomizationsProfilesUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `ProfileResponse`
- **Error**: `ApiException<PatchAiCustomizationsProfilesUpdateError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400, 404, 409, 422] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchAiCustomizationsProfilesUpdateRequest` | `src/Activecampaign/Requests/AiCustomizationProfiles/PatchAiCustomizationsProfilesUpdateRequest.cs` |
| `UpdateProfileRequest` | `src/Activecampaign/Models/UpdateProfileRequest.cs` |
| `ProfileResponse` | `src/Activecampaign/Models/ProfileResponse.cs` |
| `PatchAiCustomizationsProfilesUpdateError` | `src/Activecampaign/Errors/PatchAiCustomizationsProfilesUpdateError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

### PostAiCustomizationsProfilesCreate

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerApiKey` OR `options.PartnerJwtBearerAuth`
- **Signature**: `PostAiCustomizationsProfilesCreate(PostAiCustomizationsProfilesCreateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `CreateProfileResponse`
- **Error**: `ApiException<PostAiCustomizationsProfilesCreateError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400, 404, 409, 422] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostAiCustomizationsProfilesCreateRequest` | `src/Activecampaign/Requests/AiCustomizationProfiles/PostAiCustomizationsProfilesCreateRequest.cs` |
| `CreateProfileRequest` | `src/Activecampaign/Models/CreateProfileRequest.cs` |
| `CreateProfileResponse` | `src/Activecampaign/Models/CreateProfileResponse.cs` |
| `PostAiCustomizationsProfilesCreateError` | `src/Activecampaign/Errors/PostAiCustomizationsProfilesCreateError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

