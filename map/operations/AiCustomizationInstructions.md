<!-- Generated file — do not edit; regenerated with the SDK. -->

# AiCustomizationInstructions — operations

Accessor: `client.AiCustomizationInstructions` · Source: `src/Activecampaign/Api/AiCustomizationInstructions.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteAiCustomizationsInstructionsDelete

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerApiKey` OR `options.PartnerJwtBearerAuth`
- **Signature**: `DeleteAiCustomizationsInstructionsDelete(DeleteAiCustomizationsInstructionsDeleteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfileId`, `InstructionId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteAiCustomizationsInstructionsDeleteError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400, 404] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAiCustomizationsInstructionsDeleteRequest` | `src/Activecampaign/Requests/AiCustomizationInstructions/DeleteAiCustomizationsInstructionsDeleteRequest.cs` |
| `DeleteAiCustomizationsInstructionsDeleteError` | `src/Activecampaign/Errors/DeleteAiCustomizationsInstructionsDeleteError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

### GetAiCustomizationsInstructionsGet

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerApiKey` OR `options.PartnerJwtBearerAuth`
- **Signature**: `GetAiCustomizationsInstructionsGet(GetAiCustomizationsInstructionsGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfileId`, `InstructionId`
- **Returns**: `CustomInstructionResponse`
- **Error**: `ApiException<GetAiCustomizationsInstructionsGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400, 404] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAiCustomizationsInstructionsGetRequest` | `src/Activecampaign/Requests/AiCustomizationInstructions/GetAiCustomizationsInstructionsGetRequest.cs` |
| `CustomInstructionResponse` | `src/Activecampaign/Models/CustomInstructionResponse.cs` |
| `GetAiCustomizationsInstructionsGetError` | `src/Activecampaign/Errors/GetAiCustomizationsInstructionsGetError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

### GetAiCustomizationsInstructionsList

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerApiKey` OR `options.PartnerJwtBearerAuth`
- **Signature**: `GetAiCustomizationsInstructionsList(GetAiCustomizationsInstructionsListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfileId`
- **Returns**: `CustomInstructionListResponse`
- **Error**: `ApiException<GetAiCustomizationsInstructionsListError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400, 404] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAiCustomizationsInstructionsListRequest` | `src/Activecampaign/Requests/AiCustomizationInstructions/GetAiCustomizationsInstructionsListRequest.cs` |
| `CustomInstructionListResponse` | `src/Activecampaign/Models/CustomInstructionListResponse.cs` |
| `GetAiCustomizationsInstructionsListError` | `src/Activecampaign/Errors/GetAiCustomizationsInstructionsListError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

### PatchAiCustomizationsInstructionsUpdate

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerApiKey` OR `options.PartnerJwtBearerAuth`
- **Signature**: `PatchAiCustomizationsInstructionsUpdate(PatchAiCustomizationsInstructionsUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfileId`, `InstructionId`, `Body`
- **Returns**: `CustomInstructionResponse`
- **Error**: `ApiException<PatchAiCustomizationsInstructionsUpdateError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400, 404, 422] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchAiCustomizationsInstructionsUpdateRequest` | `src/Activecampaign/Requests/AiCustomizationInstructions/PatchAiCustomizationsInstructionsUpdateRequest.cs` |
| `UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateOneOf` | `src/Activecampaign/Models/AnyOf/UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateOneOf.cs` |
| `CustomInstructionResponse` | `src/Activecampaign/Models/CustomInstructionResponse.cs` |
| `PatchAiCustomizationsInstructionsUpdateError` | `src/Activecampaign/Errors/PatchAiCustomizationsInstructionsUpdateError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

### PostAiCustomizationsInstructionsCreate

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerApiKey` OR `options.PartnerJwtBearerAuth`
- **Signature**: `PostAiCustomizationsInstructionsCreate(PostAiCustomizationsInstructionsCreateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfileId`, `Body`
- **Returns**: `CreateCustomInstructionResponse`
- **Error**: `ApiException<PostAiCustomizationsInstructionsCreateError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400, 404, 422] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostAiCustomizationsInstructionsCreateRequest` | `src/Activecampaign/Requests/AiCustomizationInstructions/PostAiCustomizationsInstructionsCreateRequest.cs` |
| `CreateCustomInstructionRequest` | `src/Activecampaign/Models/CreateCustomInstructionRequest.cs` |
| `CreateCustomInstructionResponse` | `src/Activecampaign/Models/CreateCustomInstructionResponse.cs` |
| `PostAiCustomizationsInstructionsCreateError` | `src/Activecampaign/Errors/PostAiCustomizationsInstructionsCreateError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

