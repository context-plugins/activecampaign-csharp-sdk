# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [ActivecampaignClient](src/Activecampaign/ActivecampaignClient.cs)

## Ai

> Source: [Ai](src/Activecampaign/Api/Ai.cs)

<details>
<summary><code>Task&lt;AiBroadcastResponse&gt; CreateAiBroadcast(CreateAiBroadcastRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a broadcast using AI based on prompt and tone

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ai.CreateAiBroadcast(new CreateAiBroadcastRequest
    {
        Body = new AiBroadcastRequest
        {
            Source = SourceActiveCampaignSmsBroadcastAiApi.AiIndex,
            Prompt = "some example string",
            Tone = "some example string",
        },
    });
    // TODO: Handle 'response' of type AiBroadcastResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAiBroadcastRequest](src/Activecampaign/Requests/Ai/CreateAiBroadcastRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AiBroadcastResponse](src/Activecampaign/Models/AiBroadcastResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AiBroadcastStatus&gt; GetAiBroadcastStatus(GetAiBroadcastStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the current status of the AI process execution

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ai.GetAiBroadcastStatus(new GetAiBroadcastStatusRequest { Id = "some example string" });
    // TODO: Handle 'response' of type AiBroadcastStatus
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAiBroadcastStatusRequest](src/Activecampaign/Requests/Ai/GetAiBroadcastStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AiBroadcastStatus](src/Activecampaign/Models/AiBroadcastStatus.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AiBroadcastResponse&gt; UpdateAiBroadcast(UpdateAiBroadcastRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing broadcast using AI

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ai.UpdateAiBroadcast(new UpdateAiBroadcastRequest
    {
        Body = new AiBroadcastUpdateRequest
        {
            Source = SourceActiveCampaignSmsBroadcastAiApi.AiIndex,
            Prompt = "some example string",
            Tone = "some example string",
            BroadcastId = 1,
        },
    });
    // TODO: Handle 'response' of type AiBroadcastResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAiBroadcastRequest](src/Activecampaign/Requests/Ai/UpdateAiBroadcastRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AiBroadcastResponse](src/Activecampaign/Models/AiBroadcastResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AiCustomizationDocuments

> Source: [AiCustomizationDocuments](src/Activecampaign/Api/AiCustomizationDocuments.cs)

<details>
<summary><code>Task DeleteAiCustomizationsDocumentsDelete(DeleteAiCustomizationsDocumentsDeleteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AiCustomizationDocuments.DeleteAiCustomizationsDocumentsDelete(
        new DeleteAiCustomizationsDocumentsDeleteRequest { ProfileId = 1, DocumentId = 1 });
}
catch (ApiException<DeleteAiCustomizationsDocumentsDeleteError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAiCustomizationsDocumentsDeleteRequest](src/Activecampaign/Requests/AiCustomizationDocuments/DeleteAiCustomizationsDocumentsDeleteRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteAiCustomizationsDocumentsDeleteError](src/Activecampaign/Errors/DeleteAiCustomizationsDocumentsDeleteError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DocumentDownloadUrlResponse&gt; GetAiCustomizationsDocumentsDownload(GetAiCustomizationsDocumentsDownloadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AiCustomizationDocuments.GetAiCustomizationsDocumentsDownload(
        new GetAiCustomizationsDocumentsDownloadRequest { ProfileId = 1, DocumentId = 1 });
    // TODO: Handle 'response' of type DocumentDownloadUrlResponse
}
catch (ApiException<GetAiCustomizationsDocumentsDownloadError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAiCustomizationsDocumentsDownloadRequest](src/Activecampaign/Requests/AiCustomizationDocuments/GetAiCustomizationsDocumentsDownloadRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DocumentDownloadUrlResponse](src/Activecampaign/Models/DocumentDownloadUrlResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetAiCustomizationsDocumentsDownloadError](src/Activecampaign/Errors/GetAiCustomizationsDocumentsDownloadError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ProfileDocumentResponse&gt; GetAiCustomizationsDocumentsGet(GetAiCustomizationsDocumentsGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AiCustomizationDocuments.GetAiCustomizationsDocumentsGet(
        new GetAiCustomizationsDocumentsGetRequest { ProfileId = 1, DocumentId = 1 });
    // TODO: Handle 'response' of type ProfileDocumentResponse
}
catch (ApiException<GetAiCustomizationsDocumentsGetError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAiCustomizationsDocumentsGetRequest](src/Activecampaign/Requests/AiCustomizationDocuments/GetAiCustomizationsDocumentsGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ProfileDocumentResponse](src/Activecampaign/Models/ProfileDocumentResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetAiCustomizationsDocumentsGetError](src/Activecampaign/Errors/GetAiCustomizationsDocumentsGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ProfileDocumentListResponse&gt; GetAiCustomizationsDocumentsList(GetAiCustomizationsDocumentsListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AiCustomizationDocuments.GetAiCustomizationsDocumentsList(
        new GetAiCustomizationsDocumentsListRequest { ProfileId = 1 });
    // TODO: Handle 'response' of type ProfileDocumentListResponse
}
catch (ApiException<GetAiCustomizationsDocumentsListError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAiCustomizationsDocumentsListRequest](src/Activecampaign/Requests/AiCustomizationDocuments/GetAiCustomizationsDocumentsListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ProfileDocumentListResponse](src/Activecampaign/Models/ProfileDocumentListResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetAiCustomizationsDocumentsListError](src/Activecampaign/Errors/GetAiCustomizationsDocumentsListError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ProfileDocumentResponse&gt; PatchAiCustomizationsDocumentsUpdate(PatchAiCustomizationsDocumentsUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AiCustomizationDocuments.PatchAiCustomizationsDocumentsUpdate(
        new PatchAiCustomizationsDocumentsUpdateRequest
        {
            ProfileId = 1,
            DocumentId = 1,
            Body = new UpdateDocumentRequest { IsEnabled = true },
        });
    // TODO: Handle 'response' of type ProfileDocumentResponse
}
catch (ApiException<PatchAiCustomizationsDocumentsUpdateError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchAiCustomizationsDocumentsUpdateRequest](src/Activecampaign/Requests/AiCustomizationDocuments/PatchAiCustomizationsDocumentsUpdateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ProfileDocumentResponse](src/Activecampaign/Models/ProfileDocumentResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[PatchAiCustomizationsDocumentsUpdateError](src/Activecampaign/Errors/PatchAiCustomizationsDocumentsUpdateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ProfileDocumentResponse&gt; PostAiCustomizationsDocumentsUpload(PostAiCustomizationsDocumentsUploadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AiCustomizationDocuments.PostAiCustomizationsDocumentsUpload(
        new PostAiCustomizationsDocumentsUploadRequest
        {
            ProfileId = "some example string",
            File = Array.Empty<byte>(),
            Description = "Product knowledge base for AI context",
        });
    // TODO: Handle 'response' of type ProfileDocumentResponse
}
catch (ApiException<PostAiCustomizationsDocumentsUploadError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostAiCustomizationsDocumentsUploadRequest](src/Activecampaign/Requests/AiCustomizationDocuments/PostAiCustomizationsDocumentsUploadRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ProfileDocumentResponse](src/Activecampaign/Models/ProfileDocumentResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[PostAiCustomizationsDocumentsUploadError](src/Activecampaign/Errors/PostAiCustomizationsDocumentsUploadError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AiCustomizationInstructions

> Source: [AiCustomizationInstructions](src/Activecampaign/Api/AiCustomizationInstructions.cs)

<details>
<summary><code>Task DeleteAiCustomizationsInstructionsDelete(DeleteAiCustomizationsInstructionsDeleteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AiCustomizationInstructions.DeleteAiCustomizationsInstructionsDelete(
        new DeleteAiCustomizationsInstructionsDeleteRequest { ProfileId = 1, InstructionId = 1 });
}
catch (ApiException<DeleteAiCustomizationsInstructionsDeleteError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAiCustomizationsInstructionsDeleteRequest](src/Activecampaign/Requests/AiCustomizationInstructions/DeleteAiCustomizationsInstructionsDeleteRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteAiCustomizationsInstructionsDeleteError](src/Activecampaign/Errors/DeleteAiCustomizationsInstructionsDeleteError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CustomInstructionResponse&gt; GetAiCustomizationsInstructionsGet(GetAiCustomizationsInstructionsGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AiCustomizationInstructions.GetAiCustomizationsInstructionsGet(
        new GetAiCustomizationsInstructionsGetRequest { ProfileId = 1, InstructionId = 1 });
    // TODO: Handle 'response' of type CustomInstructionResponse
}
catch (ApiException<GetAiCustomizationsInstructionsGetError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAiCustomizationsInstructionsGetRequest](src/Activecampaign/Requests/AiCustomizationInstructions/GetAiCustomizationsInstructionsGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CustomInstructionResponse](src/Activecampaign/Models/CustomInstructionResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetAiCustomizationsInstructionsGetError](src/Activecampaign/Errors/GetAiCustomizationsInstructionsGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CustomInstructionListResponse&gt; GetAiCustomizationsInstructionsList(GetAiCustomizationsInstructionsListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AiCustomizationInstructions.GetAiCustomizationsInstructionsList(
        new GetAiCustomizationsInstructionsListRequest { ProfileId = 1 });
    // TODO: Handle 'response' of type CustomInstructionListResponse
}
catch (ApiException<GetAiCustomizationsInstructionsListError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAiCustomizationsInstructionsListRequest](src/Activecampaign/Requests/AiCustomizationInstructions/GetAiCustomizationsInstructionsListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CustomInstructionListResponse](src/Activecampaign/Models/CustomInstructionListResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetAiCustomizationsInstructionsListError](src/Activecampaign/Errors/GetAiCustomizationsInstructionsListError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CustomInstructionResponse&gt; PatchAiCustomizationsInstructionsUpdate(PatchAiCustomizationsInstructionsUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AiCustomizationInstructions.PatchAiCustomizationsInstructionsUpdate(
        new PatchAiCustomizationsInstructionsUpdateRequest
        {
            ProfileId = 1,
            InstructionId = 1,
            Body = new UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateWithCustomInstruction
            {
                CustomInstruction = "some example string",
                IsEnabled = true,
            },
        });
    // TODO: Handle 'response' of type CustomInstructionResponse
}
catch (ApiException<PatchAiCustomizationsInstructionsUpdateError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchAiCustomizationsInstructionsUpdateRequest](src/Activecampaign/Requests/AiCustomizationInstructions/PatchAiCustomizationsInstructionsUpdateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CustomInstructionResponse](src/Activecampaign/Models/CustomInstructionResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[PatchAiCustomizationsInstructionsUpdateError](src/Activecampaign/Errors/PatchAiCustomizationsInstructionsUpdateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateCustomInstructionResponse&gt; PostAiCustomizationsInstructionsCreate(PostAiCustomizationsInstructionsCreateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AiCustomizationInstructions.PostAiCustomizationsInstructionsCreate(
        new PostAiCustomizationsInstructionsCreateRequest
        {
            ProfileId = 1,
            Body = new CreateCustomInstructionRequest { CustomInstruction = "some example string" },
        });
    // TODO: Handle 'response' of type CreateCustomInstructionResponse
}
catch (ApiException<PostAiCustomizationsInstructionsCreateError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostAiCustomizationsInstructionsCreateRequest](src/Activecampaign/Requests/AiCustomizationInstructions/PostAiCustomizationsInstructionsCreateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateCustomInstructionResponse](src/Activecampaign/Models/CreateCustomInstructionResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[PostAiCustomizationsInstructionsCreateError](src/Activecampaign/Errors/PostAiCustomizationsInstructionsCreateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AiCustomizationProfiles

> Source: [AiCustomizationProfiles](src/Activecampaign/Api/AiCustomizationProfiles.cs)

<details>
<summary><code>Task DeleteAiCustomizationsProfilesDelete(DeleteAiCustomizationsProfilesDeleteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AiCustomizationProfiles.DeleteAiCustomizationsProfilesDelete(
        new DeleteAiCustomizationsProfilesDeleteRequest { Id = 1 });
}
catch (ApiException<DeleteAiCustomizationsProfilesDeleteError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAiCustomizationsProfilesDeleteRequest](src/Activecampaign/Requests/AiCustomizationProfiles/DeleteAiCustomizationsProfilesDeleteRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteAiCustomizationsProfilesDeleteError](src/Activecampaign/Errors/DeleteAiCustomizationsProfilesDeleteError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ProfileResponse&gt; GetAiCustomizationsProfilesGet(GetAiCustomizationsProfilesGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AiCustomizationProfiles.GetAiCustomizationsProfilesGet(
        new GetAiCustomizationsProfilesGetRequest { Id = 1 });
    // TODO: Handle 'response' of type ProfileResponse
}
catch (ApiException<GetAiCustomizationsProfilesGetError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAiCustomizationsProfilesGetRequest](src/Activecampaign/Requests/AiCustomizationProfiles/GetAiCustomizationsProfilesGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ProfileResponse](src/Activecampaign/Models/ProfileResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetAiCustomizationsProfilesGetError](src/Activecampaign/Errors/GetAiCustomizationsProfilesGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiAiCustomizationsV1ProfilesChildAccountsResponse&gt; GetAiCustomizationsProfilesGetByChildAccount(GetAiCustomizationsProfilesGetByChildAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AiCustomizationProfiles.GetAiCustomizationsProfilesGetByChildAccount(
        new GetAiCustomizationsProfilesGetByChildAccountRequest { ChildAccountId = 1 });
    // TODO: Handle 'response' of type ApiAiCustomizationsV1ProfilesChildAccountsResponse
}
catch (ApiException<GetAiCustomizationsProfilesGetByChildAccountError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAiCustomizationsProfilesGetByChildAccountRequest](src/Activecampaign/Requests/AiCustomizationProfiles/GetAiCustomizationsProfilesGetByChildAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiAiCustomizationsV1ProfilesChildAccountsResponse](src/Activecampaign/Models/ApiAiCustomizationsV1ProfilesChildAccountsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetAiCustomizationsProfilesGetByChildAccountError](src/Activecampaign/Errors/GetAiCustomizationsProfilesGetByChildAccountError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ProfileListResponse&gt; GetAiCustomizationsProfilesList(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AiCustomizationProfiles.GetAiCustomizationsProfilesList();
    // TODO: Handle 'response' of type ProfileListResponse
}
catch (ApiException<GetAiCustomizationsProfilesListError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ProfileListResponse](src/Activecampaign/Models/ProfileListResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetAiCustomizationsProfilesListError](src/Activecampaign/Errors/GetAiCustomizationsProfilesListError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PatchAiCustomizationsProfilesAssignAccounts(PatchAiCustomizationsProfilesAssignAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AiCustomizationProfiles.PatchAiCustomizationsProfilesAssignAccounts(
        new PatchAiCustomizationsProfilesAssignAccountsRequest
        {
            Id = 1,
            Body = new AssignAccountsToProfileRequest { AccountIds = [1] },
        });
}
catch (ApiException<PatchAiCustomizationsProfilesAssignAccountsError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchAiCustomizationsProfilesAssignAccountsRequest](src/Activecampaign/Requests/AiCustomizationProfiles/PatchAiCustomizationsProfilesAssignAccountsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[PatchAiCustomizationsProfilesAssignAccountsError](src/Activecampaign/Errors/PatchAiCustomizationsProfilesAssignAccountsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ProfileResponse&gt; PatchAiCustomizationsProfilesUpdate(PatchAiCustomizationsProfilesUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AiCustomizationProfiles.PatchAiCustomizationsProfilesUpdate(
        new PatchAiCustomizationsProfilesUpdateRequest
        {
            Id = 1,
            Body = new UpdateProfileRequest { Name = "some example string" },
        });
    // TODO: Handle 'response' of type ProfileResponse
}
catch (ApiException<PatchAiCustomizationsProfilesUpdateError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchAiCustomizationsProfilesUpdateRequest](src/Activecampaign/Requests/AiCustomizationProfiles/PatchAiCustomizationsProfilesUpdateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ProfileResponse](src/Activecampaign/Models/ProfileResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[PatchAiCustomizationsProfilesUpdateError](src/Activecampaign/Errors/PatchAiCustomizationsProfilesUpdateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateProfileResponse&gt; PostAiCustomizationsProfilesCreate(PostAiCustomizationsProfilesCreateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AiCustomizationProfiles.PostAiCustomizationsProfilesCreate(
        new PostAiCustomizationsProfilesCreateRequest
        {
            Body = new CreateProfileRequest { Name = "some example string" },
        });
    // TODO: Handle 'response' of type CreateProfileResponse
}
catch (ApiException<PostAiCustomizationsProfilesCreateError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostAiCustomizationsProfilesCreateRequest](src/Activecampaign/Requests/AiCustomizationProfiles/PostAiCustomizationsProfilesCreateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateProfileResponse](src/Activecampaign/Models/CreateProfileResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[PostAiCustomizationsProfilesCreateError](src/Activecampaign/Errors/PostAiCustomizationsProfilesCreateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Accounts

> Source: [Accounts](src/Activecampaign/Api/Accounts.cs)

<details>
<summary><code>Task&lt;AccountCustomFieldDataBulkCreateResponse&gt; BulkCreateACustomAccountFieldValue(BulkCreateACustomAccountFieldValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.BulkCreateACustomAccountFieldValue(
        new BulkCreateACustomAccountFieldValueRequest());
    // TODO: Handle 'response' of type AccountCustomFieldDataBulkCreateResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BulkCreateACustomAccountFieldValueRequest](src/Activecampaign/Requests/Accounts/BulkCreateACustomAccountFieldValueRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccountCustomFieldDataBulkCreateResponse](src/Activecampaign/Models/AccountCustomFieldDataBulkCreateResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AccountsBulkDeleteResponse&gt; BulkDeleteAccounts(BulkDeleteAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an existing account

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.BulkDeleteAccounts(new BulkDeleteAccountsRequest());
    // TODO: Handle 'response' of type AccountsBulkDeleteResponse
}
catch (ApiException<BulkDeleteAccountsError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BulkDeleteAccountsRequest](src/Activecampaign/Requests/Accounts/BulkDeleteAccountsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccountsBulkDeleteResponse](src/Activecampaign/Models/AccountsBulkDeleteResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[BulkDeleteAccountsError](src/Activecampaign/Errors/BulkDeleteAccountsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AccountCustomFieldDataBulkUpdateResponse&gt; BulkUpdateACustomAccountFieldValue(BulkUpdateACustomAccountFieldValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.BulkUpdateACustomAccountFieldValue(
        new BulkUpdateACustomAccountFieldValueRequest());
    // TODO: Handle 'response' of type AccountCustomFieldDataBulkUpdateResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BulkUpdateACustomAccountFieldValueRequest](src/Activecampaign/Requests/Accounts/BulkUpdateACustomAccountFieldValueRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccountCustomFieldDataBulkUpdateResponse](src/Activecampaign/Models/AccountCustomFieldDataBulkUpdateResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AccountCustomFieldDataResponse&gt; CreateACustomFieldValue(CreateACustomFieldValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.CreateACustomFieldValue(new CreateACustomFieldValueRequest
    {
        Body = new AccountCustomFieldDataRequest
        {
            AccountCustomFieldDatum = new AccountCustomFieldDatum
            {
                CustomerAccountId = 2,
                CustomFieldId = 2,
                FieldValue = "||option 1||option 2||option 3||",
            },
        },
    });
    // TODO: Handle 'response' of type AccountCustomFieldDataResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateACustomFieldValueRequest](src/Activecampaign/Requests/Accounts/CreateACustomFieldValueRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccountCustomFieldDataResponse](src/Activecampaign/Models/AccountCustomFieldDataResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AccountCustomFieldMetaResponse&gt; CreateACustomfieldmeta(CreateACustomfieldmetaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.CreateACustomfieldmeta(new CreateACustomfieldmetaRequest());
    // TODO: Handle 'response' of type AccountCustomFieldMetaResponse
}
catch (ApiException<CreateACustomfieldmetaError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateACustomfieldmetaRequest](src/Activecampaign/Requests/Accounts/CreateACustomfieldmetaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccountCustomFieldMetaResponse](src/Activecampaign/Models/AccountCustomFieldMetaResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateACustomfieldmetaError](src/Activecampaign/Errors/CreateACustomfieldmetaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AccountContactsResponse&gt; CreateAnAccount1(CreateAnAccount1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new account association

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.CreateAnAccount1(new CreateAnAccount1Request
    {
        Body = new AccountContactsRequest
        {
            AccountContact = new AccountContact { Account = 1, Contact = 2, JobTitle = "Product Manager" },
        },
    });
    // TODO: Handle 'response' of type AccountContactsResponse
}
catch (ApiException<CreateAnAccount1Error> ex)
{
    if (ex.Error.TryGetAccountContacts422ErrorCreateAnAccount1(out var error))
    {
        // TODO: Handle 'error' of type AccountContacts422ErrorCreateAnAccount1
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAnAccount1Request](src/Activecampaign/Requests/Accounts/CreateAnAccount1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccountContactsResponse](src/Activecampaign/Models/AccountContactsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateAnAccount1Error](src/Activecampaign/Errors/CreateAnAccount1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AccountsResponse&gt; CreateAnAccountNew(CreateAnAccountNewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new account

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.CreateAnAccountNew(new CreateAnAccountNewRequest
    {
        Body = new AccountsRequest
        {
            Account = new Account
            {
                Name = "Example Account",
                AccountUrl = "https://www.example.com",
                Owner = 1,
                Fields = [
                    new Field { CustomFieldId = 9, FieldValue = "500-1000" },
                    new Field { CustomFieldId = 20, FieldValue = "1234", FieldCurrency = "GBP" },
                ],
            },
        },
    });
    // TODO: Handle 'response' of type AccountsResponse
}
catch (ApiException<CreateAnAccountNewError> ex)
{
    if (ex.Error.TryGetAccounts422ErrorCreateAnAccountNew(out var error))
    {
        // TODO: Handle 'error' of type Accounts422ErrorCreateAnAccountNew
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAnAccountNewRequest](src/Activecampaign/Requests/Accounts/CreateAnAccountNewRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccountsResponse](src/Activecampaign/Models/AccountsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateAnAccountNewError](src/Activecampaign/Errors/CreateAnAccountNewError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AccountsNotesResponse&gt; CreateAnAccountNote(CreateAnAccountNoteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new note for an account

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.CreateAnAccountNote(new CreateAnAccountNoteRequest
    {
        Id = "some example string",
        Body = new AccountsNotesRequest { Note = new Note { NoteValue = "Note for the account" } },
    });
    // TODO: Handle 'response' of type AccountsNotesResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAnAccountNoteRequest](src/Activecampaign/Requests/Accounts/CreateAnAccountNoteRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccountsNotesResponse](src/Activecampaign/Models/AccountsNotesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AccountCustomFieldMetaResponseDeleteACustomField&gt; DeleteACustomField(DeleteACustomFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.DeleteACustomField(new DeleteACustomFieldRequest { Id = 1 });
    // TODO: Handle 'response' of type AccountCustomFieldMetaResponseDeleteACustomField
}
catch (ApiException<DeleteACustomFieldError> ex)
{
    if (ex.Error.TryGetAccountCustomFieldMeta404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type AccountCustomFieldMeta404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteACustomFieldRequest](src/Activecampaign/Requests/Accounts/DeleteACustomFieldRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccountCustomFieldMetaResponseDeleteACustomField](src/Activecampaign/Models/AccountCustomFieldMetaResponseDeleteACustomField.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteACustomFieldError](src/Activecampaign/Errors/DeleteACustomFieldError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AccountCustomFieldDataResponseDeleteACustomFieldValue&gt; DeleteACustomFieldValue(DeleteACustomFieldValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.DeleteACustomFieldValue(new DeleteACustomFieldValueRequest { Id = 1 });
    // TODO: Handle 'response' of type AccountCustomFieldDataResponseDeleteACustomFieldValue
}
catch (ApiException<DeleteACustomFieldValueError> ex)
{
    if (ex.Error.TryGetAccountCustomFieldData404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type AccountCustomFieldData404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteACustomFieldValueRequest](src/Activecampaign/Requests/Accounts/DeleteACustomFieldValueRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccountCustomFieldDataResponseDeleteACustomFieldValue](src/Activecampaign/Models/AccountCustomFieldDataResponseDeleteACustomFieldValue.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteACustomFieldValueError](src/Activecampaign/Errors/DeleteACustomFieldValueError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAnAccount(DeleteAnAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an existing account

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.DeleteAnAccount(new DeleteAnAccountRequest { Id = 1 });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAnAccountError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAnAccountRequest](src/Activecampaign/Requests/Accounts/DeleteAnAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteAnAccountError](src/Activecampaign/Errors/DeleteAnAccountError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAnAssociation1(DeleteAnAssociation1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an existing account association

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.DeleteAnAssociation1(new DeleteAnAssociation1Request { Id = 1 });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAnAssociation1Error> ex)
{
    if (ex.Error.TryGetAccountContacts404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type AccountContacts404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAnAssociation1Request](src/Activecampaign/Requests/Accounts/DeleteAnAssociation1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteAnAssociation1Error](src/Activecampaign/Errors/DeleteAnAssociation1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; ListAllAccounts(ListAllAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve all existing account

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.ListAllAccounts(new ListAllAccountsRequest());
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<ListAllAccountsError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAllAccountsRequest](src/Activecampaign/Requests/Accounts/ListAllAccountsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[ListAllAccountsError](src/Activecampaign/Errors/ListAllAccountsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AccountContactsResponseListAllAssociations1&gt; ListAllAssociations1(ListAllAssociations1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve all existing account association

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.ListAllAssociations1(new ListAllAssociations1Request());
    // TODO: Handle 'response' of type AccountContactsResponseListAllAssociations1
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAllAssociations1Request](src/Activecampaign/Requests/Accounts/ListAllAssociations1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccountContactsResponseListAllAssociations1](src/Activecampaign/Models/AccountContactsResponseListAllAssociations1.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AccountCustomFieldDataResponseListAllCustomFieldValues2&gt; ListAllCustomFieldValues2(ListAllCustomFieldValues2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.ListAllCustomFieldValues2(new ListAllCustomFieldValues2Request());
    // TODO: Handle 'response' of type AccountCustomFieldDataResponseListAllCustomFieldValues2
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAllCustomFieldValues2Request](src/Activecampaign/Requests/Accounts/ListAllCustomFieldValues2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccountCustomFieldDataResponseListAllCustomFieldValues2](src/Activecampaign/Models/AccountCustomFieldDataResponseListAllCustomFieldValues2.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AccountCustomFieldMetaResponseListAllCustomFieldsMeta&gt; ListAllCustomFieldsMeta(ListAllCustomFieldsMetaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.ListAllCustomFieldsMeta(new ListAllCustomFieldsMetaRequest());
    // TODO: Handle 'response' of type AccountCustomFieldMetaResponseListAllCustomFieldsMeta
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAllCustomFieldsMetaRequest](src/Activecampaign/Requests/Accounts/ListAllCustomFieldsMetaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccountCustomFieldMetaResponseListAllCustomFieldsMeta](src/Activecampaign/Models/AccountCustomFieldMetaResponseListAllCustomFieldsMeta.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AccountCustomFieldMetaResponse&gt; RetrieveACustomFieldMeta(RetrieveACustomFieldMetaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.RetrieveACustomFieldMeta(new RetrieveACustomFieldMetaRequest { Id = 1 });
    // TODO: Handle 'response' of type AccountCustomFieldMetaResponse
}
catch (ApiException<RetrieveACustomFieldMetaError> ex)
{
    if (ex.Error.TryGetAccountCustomFieldMeta404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type AccountCustomFieldMeta404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveACustomFieldMetaRequest](src/Activecampaign/Requests/Accounts/RetrieveACustomFieldMetaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccountCustomFieldMetaResponse](src/Activecampaign/Models/AccountCustomFieldMetaResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveACustomFieldMetaError](src/Activecampaign/Errors/RetrieveACustomFieldMetaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AccountCustomFieldDataResponseRetrieveACustomFieldValue&gt; RetrieveACustomFieldValue(RetrieveACustomFieldValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.RetrieveACustomFieldValue(new RetrieveACustomFieldValueRequest { Id = 1 });
    // TODO: Handle 'response' of type AccountCustomFieldDataResponseRetrieveACustomFieldValue
}
catch (ApiException<RetrieveACustomFieldValueError> ex)
{
    if (ex.Error.TryGetAccountCustomFieldData404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type AccountCustomFieldData404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveACustomFieldValueRequest](src/Activecampaign/Requests/Accounts/RetrieveACustomFieldValueRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccountCustomFieldDataResponseRetrieveACustomFieldValue](src/Activecampaign/Models/AccountCustomFieldDataResponseRetrieveACustomFieldValue.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveACustomFieldValueError](src/Activecampaign/Errors/RetrieveACustomFieldValueError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AccountsResponseRetrieveAnAccount&gt; RetrieveAnAccount(RetrieveAnAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve an existing account

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.RetrieveAnAccount(new RetrieveAnAccountRequest { Id = 1 });
    // TODO: Handle 'response' of type AccountsResponseRetrieveAnAccount
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveAnAccountRequest](src/Activecampaign/Requests/Accounts/RetrieveAnAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccountsResponseRetrieveAnAccount](src/Activecampaign/Models/AccountsResponseRetrieveAnAccount.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AccountContactsResponseRetrieveAnAssociation&gt; RetrieveAnAssociation(RetrieveAnAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve an existing account association

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.RetrieveAnAssociation(new RetrieveAnAssociationRequest { Id = 1 });
    // TODO: Handle 'response' of type AccountContactsResponseRetrieveAnAssociation
}
catch (ApiException<RetrieveAnAssociationError> ex)
{
    if (ex.Error.TryGetAccountContacts404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type AccountContacts404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveAnAssociationRequest](src/Activecampaign/Requests/Accounts/RetrieveAnAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccountContactsResponseRetrieveAnAssociation](src/Activecampaign/Models/AccountContactsResponseRetrieveAnAssociation.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveAnAssociationError](src/Activecampaign/Errors/RetrieveAnAssociationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AccountsNotesResponseUpdateAAccountNote&gt; UpdateAAccountNote(UpdateAAccountNoteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an existing note for a account

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.UpdateAAccountNote(new UpdateAAccountNoteRequest
    {
        Id = "some example string",
        Noteid = "some example string",
        Body = new AccountsNotesRequest { Note = new Note { NoteValue = "Update with more info" } },
    });
    // TODO: Handle 'response' of type AccountsNotesResponseUpdateAAccountNote
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAAccountNoteRequest](src/Activecampaign/Requests/Accounts/UpdateAAccountNoteRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccountsNotesResponseUpdateAAccountNote](src/Activecampaign/Models/AccountsNotesResponseUpdateAAccountNote.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AccountCustomFieldMetaResponse&gt; UpdateACustomField(UpdateACustomFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.UpdateACustomField(new UpdateACustomFieldRequest { Id = 1 });
    // TODO: Handle 'response' of type AccountCustomFieldMetaResponse
}
catch (ApiException<UpdateACustomFieldError> ex)
{
    if (ex.Error.TryGetAccountCustomFieldMeta404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type AccountCustomFieldMeta404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateACustomFieldRequest](src/Activecampaign/Requests/Accounts/UpdateACustomFieldRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccountCustomFieldMetaResponse](src/Activecampaign/Models/AccountCustomFieldMetaResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[UpdateACustomFieldError](src/Activecampaign/Errors/UpdateACustomFieldError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AccountCustomFieldDataResponseUpdateACustomFieldValue&gt; UpdateACustomFieldValue(UpdateACustomFieldValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.UpdateACustomFieldValue(new UpdateACustomFieldValueRequest
    {
        Id = 1,
        Body = new AccountCustomFieldDataRequestUpdateACustomFieldValue
        {
            AccountCustomFieldDatum = new AccountCustomFieldDatumAccountCustomFieldDataRequest
            {
                FieldValue = "New title",
            },
        },
    });
    // TODO: Handle 'response' of type AccountCustomFieldDataResponseUpdateACustomFieldValue
}
catch (ApiException<UpdateACustomFieldValueError> ex)
{
    if (ex.Error.TryGetAccountCustomFieldData404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type AccountCustomFieldData404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateACustomFieldValueRequest](src/Activecampaign/Requests/Accounts/UpdateACustomFieldValueRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccountCustomFieldDataResponseUpdateACustomFieldValue](src/Activecampaign/Models/AccountCustomFieldDataResponseUpdateACustomFieldValue.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[UpdateACustomFieldValueError](src/Activecampaign/Errors/UpdateACustomFieldValueError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AccountsResponse&gt; UpdateAnAccountNew(UpdateAnAccountNewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an existing account

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.UpdateAnAccountNew(new UpdateAnAccountNewRequest
    {
        Id = 1,
        Body = new AccountsRequestUpdateAnAccountNew
        {
            Account = new AccountAccountsRequest
            {
                Name = "Exmaple Account",
                AccountUrl = "https://www.example.com",
                Fields = [
                    new Field { CustomFieldId = 9, FieldValue = "500-1000" },
                    new Field { CustomFieldId = 20, FieldValue = "1234", FieldCurrency = "GBP" },
                ],
            },
        },
    });
    // TODO: Handle 'response' of type AccountsResponse
}
catch (ApiException<UpdateAnAccountNewError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAnAccountNewRequest](src/Activecampaign/Requests/Accounts/UpdateAnAccountNewRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccountsResponse](src/Activecampaign/Models/AccountsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[UpdateAnAccountNewError](src/Activecampaign/Errors/UpdateAnAccountNewError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AccountContactsResponseUpdateAnAssociation1&gt; UpdateAnAssociation1(UpdateAnAssociation1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an existing account association

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.UpdateAnAssociation1(new UpdateAnAssociation1Request { Id = 1 });
    // TODO: Handle 'response' of type AccountContactsResponseUpdateAnAssociation1
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAnAssociation1Request](src/Activecampaign/Requests/Accounts/UpdateAnAssociation1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccountContactsResponseUpdateAnAssociation1](src/Activecampaign/Models/AccountContactsResponseUpdateAnAssociation1.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Addresses

> Source: [Addresses](src/Activecampaign/Api/Addresses.cs)

<details>
<summary><code>Task&lt;AddressesResponse&gt; CreateAnAddress(CreateAnAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Addresses.CreateAnAddress(new CreateAnAddressRequest
    {
        Body = new AddressesRequest
        {
            Address = new Address { CompanyName = "TEST NAME", Address1 = "TEST ADDRESS", Country = "US" },
        },
    });
    // TODO: Handle 'response' of type AddressesResponse
}
catch (ApiException<CreateAnAddressError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAnAddressRequest](src/Activecampaign/Requests/Addresses/CreateAnAddressRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddressesResponse](src/Activecampaign/Models/AddressesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateAnAddressError](src/Activecampaign/Errors/CreateAnAddressError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAnAddress(DeleteAnAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Addresses.DeleteAnAddress(new DeleteAnAddressRequest { Id = 1 });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAnAddressError> ex)
{
    if (ex.Error.TryGetAddresses404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Addresses404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAnAddressRequest](src/Activecampaign/Requests/Addresses/DeleteAnAddressRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteAnAddressError](src/Activecampaign/Errors/DeleteAnAddressError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAnAddressgroup(DeleteAnAddressgroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Addresses.DeleteAnAddressgroup(new DeleteAnAddressgroupRequest { Id = 1 });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAnAddressgroupError> ex)
{
    if (ex.Error.TryGetAddressGroups404ErrorDeleteAnAddressgroup(out var error))
    {
        // TODO: Handle 'error' of type AddressGroups404ErrorDeleteAnAddressgroup
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAnAddressgroupRequest](src/Activecampaign/Requests/Addresses/DeleteAnAddressgroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteAnAddressgroupError](src/Activecampaign/Errors/DeleteAnAddressgroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAnAddresslist(DeleteAnAddresslistRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Addresses.DeleteAnAddresslist(new DeleteAnAddresslistRequest { Id = 1 });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAnAddresslistError> ex)
{
    if (ex.Error.TryGetAddressLists404ErrorDeleteAnAddresslist(out var error))
    {
        // TODO: Handle 'error' of type AddressLists404ErrorDeleteAnAddresslist
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAnAddresslistRequest](src/Activecampaign/Requests/Addresses/DeleteAnAddresslistRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteAnAddresslistError](src/Activecampaign/Errors/DeleteAnAddresslistError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AddressesResponseListAllAddresses&gt; ListAllAddresses(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Addresses.ListAllAddresses();
    // TODO: Handle 'response' of type AddressesResponseListAllAddresses
}
catch (ApiException<ListAllAddressesError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddressesResponseListAllAddresses](src/Activecampaign/Models/AddressesResponseListAllAddresses.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[ListAllAddressesError](src/Activecampaign/Errors/ListAllAddressesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AddressesResponseRetrieveAnAddress&gt; RetrieveAnAddress(RetrieveAnAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Addresses.RetrieveAnAddress(new RetrieveAnAddressRequest { Id = 1 });
    // TODO: Handle 'response' of type AddressesResponseRetrieveAnAddress
}
catch (ApiException<RetrieveAnAddressError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveAnAddressRequest](src/Activecampaign/Requests/Addresses/RetrieveAnAddressRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddressesResponseRetrieveAnAddress](src/Activecampaign/Models/AddressesResponseRetrieveAnAddress.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveAnAddressError](src/Activecampaign/Errors/RetrieveAnAddressError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AddressesResponseUpdateAnAddress&gt; UpdateAnAddress(UpdateAnAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Addresses.UpdateAnAddress(new UpdateAnAddressRequest { Id = 1 });
    // TODO: Handle 'response' of type AddressesResponseUpdateAnAddress
}
catch (ApiException<UpdateAnAddressError> ex)
{
    if (ex.Error.TryGetAddresses404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Addresses404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAnAddressRequest](src/Activecampaign/Requests/Addresses/UpdateAnAddressRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddressesResponseUpdateAnAddress](src/Activecampaign/Models/AddressesResponseUpdateAnAddress.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[UpdateAnAddressError](src/Activecampaign/Errors/UpdateAnAddressError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Automations

> Source: [Automations](src/Activecampaign/Api/Automations.cs)

<details>
<summary><code>Task&lt;AutomationsResponseGetAutomationsById&gt; GetAutomationsById(GetAutomationsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Automations.GetAutomationsById(new GetAutomationsByIdRequest
    {
        Id = "ID of the automation to be retrieved",
    });
    // TODO: Handle 'response' of type AutomationsResponseGetAutomationsById
}
catch (ApiException<GetAutomationsByIdError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAutomationsByIdRequest](src/Activecampaign/Requests/Automations/GetAutomationsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AutomationsResponseGetAutomationsById](src/Activecampaign/Models/AutomationsResponseGetAutomationsById.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetAutomationsByIdError](src/Activecampaign/Errors/GetAutomationsByIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AutomationsResponse&gt; GetAutomations1(GetAutomations1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Automations.GetAutomations1(new GetAutomations1Request
    {
        AutomationId = "Id of the automation to be retrieved",
    });
    // TODO: Handle 'response' of type AutomationsResponse
}
catch (ApiException<GetAutomations1Error> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAutomations1Request](src/Activecampaign/Requests/Automations/GetAutomations1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AutomationsResponse](src/Activecampaign/Models/AutomationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetAutomations1Error](src/Activecampaign/Errors/GetAutomations1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AutomationsResponse&gt; ListAllAutomations(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Automations.ListAllAutomations();
    // TODO: Handle 'response' of type AutomationsResponse
}
catch (ApiException<ListAllAutomationsError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AutomationsResponse](src/Activecampaign/Models/AutomationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[ListAllAutomationsError](src/Activecampaign/Errors/ListAllAutomationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## BrandingApi

> Source: [BrandingApi](src/Activecampaign/Api/BrandingApi.cs)

<details>
<summary><code>Task&lt;BrandingsResponseBrandings&gt; Brandings(BrandingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all existing branding resources

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BrandingApi.Brandings(new BrandingsOperationRequest());
    // TODO: Handle 'response' of type BrandingsResponseBrandings
}
catch (ApiException<BrandingsError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BrandingsOperationRequest](src/Activecampaign/Requests/BrandingApi/BrandingsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BrandingsResponseBrandings](src/Activecampaign/Models/BrandingsResponseBrandings.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[BrandingsError](src/Activecampaign/Errors/BrandingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BrandingsResponse&gt; GetBranding(GetBrandingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve an existing branding resource

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BrandingApi.GetBranding(new GetBrandingRequest { Id = 1 });
    // TODO: Handle 'response' of type BrandingsResponse
}
catch (ApiException<GetBrandingError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBrandingRequest](src/Activecampaign/Requests/BrandingApi/GetBrandingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BrandingsResponse](src/Activecampaign/Models/BrandingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetBrandingError](src/Activecampaign/Errors/GetBrandingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BrandingsResponse&gt; UpdateBranding(UpdateBrandingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an existing branding resource

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BrandingApi.UpdateBranding(new UpdateBrandingRequest { Id = 1 });
    // TODO: Handle 'response' of type BrandingsResponse
}
catch (ApiException<UpdateBrandingError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateBrandingRequest](src/Activecampaign/Requests/BrandingApi/UpdateBrandingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BrandingsResponse](src/Activecampaign/Models/BrandingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[UpdateBrandingError](src/Activecampaign/Errors/UpdateBrandingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Broadcasts

> Source: [Broadcasts](src/Activecampaign/Api/Broadcasts.cs)

<details>
<summary><code>Task&lt;BroadcastMessage&gt; CreateBroadcast(CreateBroadcastRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new SMS broadcast message

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Broadcasts.CreateBroadcast(new CreateBroadcastRequest
    {
        Body = new BroadcastCreateRequest { Name = "some example string", Body = "some example string" },
    });
    // TODO: Handle 'response' of type BroadcastMessage
}
catch (ApiException<CreateBroadcastError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateBroadcastRequest](src/Activecampaign/Requests/Broadcasts/CreateBroadcastRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BroadcastMessage](src/Activecampaign/Models/BroadcastMessage.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateBroadcastError](src/Activecampaign/Errors/CreateBroadcastError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BroadcastMessage&gt; DeleteBroadcast(DeleteBroadcastRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Performs a soft-delete on the requested message

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Broadcasts.DeleteBroadcast(new DeleteBroadcastRequest { Id = 1 });
    // TODO: Handle 'response' of type BroadcastMessage
}
catch (ApiException<DeleteBroadcastError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteBroadcastRequest](src/Activecampaign/Requests/Broadcasts/DeleteBroadcastRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BroadcastMessage](src/Activecampaign/Models/BroadcastMessage.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteBroadcastError](src/Activecampaign/Errors/DeleteBroadcastError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BroadcastMessage&gt; GetBroadcast(GetBroadcastRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the full details for one broadcast message

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Broadcasts.GetBroadcast(new GetBroadcastRequest { Id = 1 });
    // TODO: Handle 'response' of type BroadcastMessage
}
catch (ApiException<GetBroadcastError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBroadcastRequest](src/Activecampaign/Requests/Broadcasts/GetBroadcastRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BroadcastMessage](src/Activecampaign/Models/BroadcastMessage.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetBroadcastError](src/Activecampaign/Errors/GetBroadcastError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BroadcastListsResponse&gt; ListBroadcastLists(ListBroadcastListsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a paged list of all broadcast lists (SMS channel)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Broadcasts.ListBroadcastLists(new ListBroadcastListsRequest());
    // TODO: Handle 'response' of type BroadcastListsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListBroadcastListsRequest](src/Activecampaign/Requests/Broadcasts/ListBroadcastListsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BroadcastListsResponse](src/Activecampaign/Models/BroadcastListsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BroadcastListResponse&gt; ListBroadcasts(ListBroadcastsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a paged list of all of a customer's broadcast messages with optional filtering

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Broadcasts.ListBroadcasts(new ListBroadcastsRequest());
    // TODO: Handle 'response' of type BroadcastListResponse
}
catch (ApiException<ListBroadcastsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListBroadcastsRequest](src/Activecampaign/Requests/Broadcasts/ListBroadcastsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BroadcastListResponse](src/Activecampaign/Models/BroadcastListResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[ListBroadcastsError](src/Activecampaign/Errors/ListBroadcastsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BroadcastMessage&gt; UpdateBroadcast(UpdateBroadcastRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing broadcast message

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Broadcasts.UpdateBroadcast(new UpdateBroadcastRequest
    {
        Id = 1,
        Body = new BroadcastUpdateRequest(),
    });
    // TODO: Handle 'response' of type BroadcastMessage
}
catch (ApiException<UpdateBroadcastError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateBroadcastRequest](src/Activecampaign/Requests/Broadcasts/UpdateBroadcastRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BroadcastMessage](src/Activecampaign/Models/BroadcastMessage.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[UpdateBroadcastError](src/Activecampaign/Errors/UpdateBroadcastError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## BulkImport

> Source: [BulkImport](src/Activecampaign/Api/BulkImport.cs)

<details>
<summary><code>Task&lt;ImportBulkImportResponse&gt; BulkImportContacts(BulkImportContactsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BulkImport.BulkImportContacts(new BulkImportContactsRequest
    {
        Body = new ImportBulkImportRequest
        {
            Contacts = [
                new Contact
                {
                    Email = "someone@somewhere.com",
                    FirstName = "Jane",
                    LastName = "Doe",
                    Phone = "123-456-7890",
                    CustomerAcctName = "ActiveCampaign",
                    Tags = ["dictumst", "aliquam", "augue quam", "sollicitudin rutrum"],
                    Fields = [
                        new FieldActiveCampaignApiV3BulkImportApi { Id = 1, Value = "foo" },
                        new FieldActiveCampaignApiV3BulkImportApi { Id = 2, Value = "||foo||bar||baz||" },
                    ],
                    Subscribe = [new Subscribe { Listid = "1" }, new Subscribe { Listid = "2" }],
                    Unsubscribe = [new Unsubscribe { Listid = "3" }],
                },
            ],
            Callback = new Callback
            {
                Url = "www.your_web_server.com",
                RequestType = "POST",
                DetailedResults = "true",
                Params = [new ParamModel { Key = "", Value = "" }],
                Headers = [new Header { Key = "", Value = "" }],
            },
        },
    });
    // TODO: Handle 'response' of type ImportBulkImportResponse
}
catch (ApiException<BulkImportContactsError> ex)
{
    if (ex.Error.TryGetImportBulkImportResponseBulkImportContacts(out var error))
    {
        // TODO: Handle 'error' of type ImportBulkImportResponseBulkImportContacts
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BulkImportContactsRequest](src/Activecampaign/Requests/BulkImport/BulkImportContactsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ImportBulkImportResponse](src/Activecampaign/Models/ImportBulkImportResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[BulkImportContactsError](src/Activecampaign/Errors/BulkImportContactsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ImportInfoResponse&gt; BulkImportStatusInfo(BulkImportStatusInfoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BulkImport.BulkImportStatusInfo(new BulkImportStatusInfoRequest());
    // TODO: Handle 'response' of type ImportInfoResponse
}
catch (ApiException<BulkImportStatusInfoError> ex)
{
    if (ex.Error.TryGetImportInfo400ErrorBulkImportStatusInfo(out var error))
    {
        // TODO: Handle 'error' of type ImportInfo400ErrorBulkImportStatusInfo
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BulkImportStatusInfoRequest](src/Activecampaign/Requests/BulkImport/BulkImportStatusInfoRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ImportInfoResponse](src/Activecampaign/Models/ImportInfoResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[BulkImportStatusInfoError](src/Activecampaign/Errors/BulkImportStatusInfoError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; BulkImportStatusList(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BulkImport.BulkImportStatusList();
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CrmReporting

> Source: [CrmReporting](src/Activecampaign/Api/CrmReporting.cs)

<details>
<summary><code>Task&lt;PipelinesListResponse&gt; GetCrmReportingListPipelines(GetCrmReportingListPipelinesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CrmReporting.GetCrmReportingListPipelines(new GetCrmReportingListPipelinesRequest
    {
        StartDate = DateTimeOffset.Parse("2026-03-01T00:00:00Z"),
        EndDate = DateTimeOffset.Parse("2026-03-31T00:00:00Z"),
        Timezone = "America/New_York",
    });
    // TODO: Handle 'response' of type PipelinesListResponse
}
catch (ApiException<GetCrmReportingListPipelinesError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCrmReportingListPipelinesRequest](src/Activecampaign/Requests/CrmReporting/GetCrmReportingListPipelinesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PipelinesListResponse](src/Activecampaign/Models/PipelinesListResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetCrmReportingListPipelinesError](src/Activecampaign/Errors/GetCrmReportingListPipelinesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PipelinesSummaryResponse&gt; GetCrmReportingPipelinesSummary(GetCrmReportingPipelinesSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CrmReporting.GetCrmReportingPipelinesSummary(new GetCrmReportingPipelinesSummaryRequest
    {
        StartDate = DateTimeOffset.Parse("2026-03-01T00:00:00Z"),
        EndDate = DateTimeOffset.Parse("2026-03-31T00:00:00Z"),
        Timezone = "America/New_York",
    });
    // TODO: Handle 'response' of type PipelinesSummaryResponse
}
catch (ApiException<GetCrmReportingPipelinesSummaryError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCrmReportingPipelinesSummaryRequest](src/Activecampaign/Requests/CrmReporting/GetCrmReportingPipelinesSummaryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PipelinesSummaryResponse](src/Activecampaign/Models/PipelinesSummaryResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetCrmReportingPipelinesSummaryError](src/Activecampaign/Errors/GetCrmReportingPipelinesSummaryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CrmSync

> Source: [CrmSync](src/Activecampaign/Api/CrmSync.cs)

<details>
<summary><code>Task&lt;PipelineSyncConfigResponse&gt; GetCrmSyncGetPipelineSyncConfig(GetCrmSyncGetPipelineSyncConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CrmSync.GetCrmSyncGetPipelineSyncConfig(new GetCrmSyncGetPipelineSyncConfigRequest
    {
        PipelineId = 1,
    });
    // TODO: Handle 'response' of type PipelineSyncConfigResponse
}
catch (ApiException<GetCrmSyncGetPipelineSyncConfigError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCrmSyncGetPipelineSyncConfigRequest](src/Activecampaign/Requests/CrmSync/GetCrmSyncGetPipelineSyncConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PipelineSyncConfigResponse](src/Activecampaign/Models/PipelineSyncConfigResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetCrmSyncGetPipelineSyncConfigError](src/Activecampaign/Errors/GetCrmSyncGetPipelineSyncConfigError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PipelineListResponse&gt; GetCrmSyncListPipelines(GetCrmSyncListPipelinesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CrmSync.GetCrmSyncListPipelines(new GetCrmSyncListPipelinesRequest());
    // TODO: Handle 'response' of type PipelineListResponse
}
catch (ApiException<GetCrmSyncListPipelinesError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCrmSyncListPipelinesRequest](src/Activecampaign/Requests/CrmSync/GetCrmSyncListPipelinesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PipelineListResponse](src/Activecampaign/Models/PipelineListResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetCrmSyncListPipelinesError](src/Activecampaign/Errors/GetCrmSyncListPipelinesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutCrmSyncPutPipelineSyncConfig(PutCrmSyncPutPipelineSyncConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CrmSync.PutCrmSyncPutPipelineSyncConfig(new PutCrmSyncPutPipelineSyncConfigRequest
    {
        PipelineId = 1,
        Body = new UpsertPipelineSyncRequest { SyncEnabled = true },
    });
}
catch (ApiException<PutCrmSyncPutPipelineSyncConfigError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutCrmSyncPutPipelineSyncConfigRequest](src/Activecampaign/Requests/CrmSync/PutCrmSyncPutPipelineSyncConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[PutCrmSyncPutPipelineSyncConfigError](src/Activecampaign/Errors/PutCrmSyncPutPipelineSyncConfigError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CrmSyncSettings

> Source: [CrmSyncSettings](src/Activecampaign/Api/CrmSyncSettings.cs)

<details>
<summary><code>Task&lt;SettingsResponse&gt; GetCrmSyncSettingsGet(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CrmSyncSettings.GetCrmSyncSettingsGet();
    // TODO: Handle 'response' of type SettingsResponse
}
catch (ApiException<GetCrmSyncSettingsGetError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SettingsResponse](src/Activecampaign/Models/SettingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetCrmSyncSettingsGetError](src/Activecampaign/Errors/GetCrmSyncSettingsGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SettingsResponse&gt; PutCrmSyncSettingsUpdate(PutCrmSyncSettingsUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CrmSyncSettings.PutCrmSyncSettingsUpdate(new PutCrmSyncSettingsUpdateRequest
    {
        Body = new UpdateSettingsRequest { SyncEvery = SyncEvery.Never },
    });
    // TODO: Handle 'response' of type SettingsResponse
}
catch (ApiException<PutCrmSyncSettingsUpdateError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutCrmSyncSettingsUpdateRequest](src/Activecampaign/Requests/CrmSyncSettings/PutCrmSyncSettingsUpdateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SettingsResponse](src/Activecampaign/Models/SettingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[PutCrmSyncSettingsUpdateError](src/Activecampaign/Errors/PutCrmSyncSettingsUpdateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Calendars

> Source: [Calendars](src/Activecampaign/Api/Calendars.cs)

<details>
<summary><code>Task&lt;CalendarsResponse&gt; CreateACalendarFeed(CreateACalendarFeedRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Calendars.CreateACalendarFeed(new CreateACalendarFeedRequest());
    // TODO: Handle 'response' of type CalendarsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateACalendarFeedRequest](src/Activecampaign/Requests/Calendars/CreateACalendarFeedRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CalendarsResponse](src/Activecampaign/Models/CalendarsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CalendarsResponseListAllCalendarFeeds&gt; ListAllCalendarFeeds(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Calendars.ListAllCalendarFeeds();
    // TODO: Handle 'response' of type CalendarsResponseListAllCalendarFeeds
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CalendarsResponseListAllCalendarFeeds](src/Activecampaign/Models/CalendarsResponseListAllCalendarFeeds.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CalendarsResponseListAllCalendarFeeds1&gt; ListAllCalendarFeeds1(ListAllCalendarFeeds1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Calendars.ListAllCalendarFeeds1(new ListAllCalendarFeeds1Request { Id = 1 });
    // TODO: Handle 'response' of type CalendarsResponseListAllCalendarFeeds1
}
catch (ApiException<ListAllCalendarFeeds1Error> ex)
{
    if (ex.Error.TryGetCalendars404ErrorListAllCalendarFeeds1(out var error))
    {
        // TODO: Handle 'error' of type Calendars404ErrorListAllCalendarFeeds1
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAllCalendarFeeds1Request](src/Activecampaign/Requests/Calendars/ListAllCalendarFeeds1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CalendarsResponseListAllCalendarFeeds1](src/Activecampaign/Models/CalendarsResponseListAllCalendarFeeds1.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[ListAllCalendarFeeds1Error](src/Activecampaign/Errors/ListAllCalendarFeeds1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; RemoveACalendarFeed(RemoveACalendarFeedRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Calendars.RemoveACalendarFeed(new RemoveACalendarFeedRequest { Id = 1 });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveACalendarFeedRequest](src/Activecampaign/Requests/Calendars/RemoveACalendarFeedRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CalendarsResponse&gt; UpdateACalendarFeed(UpdateACalendarFeedRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Calendars.UpdateACalendarFeed(new UpdateACalendarFeedRequest { Id = 1 });
    // TODO: Handle 'response' of type CalendarsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateACalendarFeedRequest](src/Activecampaign/Requests/Calendars/UpdateACalendarFeedRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CalendarsResponse](src/Activecampaign/Models/CalendarsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Campaigns

> Source: [Campaigns](src/Activecampaign/Api/Campaigns.cs)

<details>
<summary><code>Task&lt;CampaignResponse&gt; CreateCampaign(CreateCampaignRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Campaigns.CreateCampaign(new CreateCampaignRequest
    {
        Body = new CampaignRequest { Name = "Campaign Name", Type = "single", CanSplitContent = false },
    });
    // TODO: Handle 'response' of type CampaignResponse
}
catch (ApiException<CreateCampaignError> ex)
{
    if (ex.Error.TryGetCampaign400ErrorCreateCampaign(out var error))
    {
        // TODO: Handle 'error' of type Campaign400ErrorCreateCampaign
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCampaignRequest](src/Activecampaign/Requests/Campaigns/CreateCampaignRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CampaignResponse](src/Activecampaign/Models/CampaignResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateCampaignError](src/Activecampaign/Errors/CreateCampaignError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CampaignsCopyResponse&gt; DuplicateCampaign(DuplicateCampaignRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Campaigns.DuplicateCampaign(new DuplicateCampaignRequest { Id = 1 });
    // TODO: Handle 'response' of type CampaignsCopyResponse
}
catch (ApiException<DuplicateCampaignError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DuplicateCampaignRequest](src/Activecampaign/Requests/Campaigns/DuplicateCampaignRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CampaignsCopyResponse](src/Activecampaign/Models/CampaignsCopyResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DuplicateCampaignError](src/Activecampaign/Errors/DuplicateCampaignError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task EditCampaign(EditCampaignRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Campaigns.EditCampaign(new EditCampaignRequest { Id = 1 });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EditCampaignRequest](src/Activecampaign/Requests/Campaigns/EditCampaignRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CampaignsResponse&gt; ListAllCampaigns(ListAllCampaignsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Campaigns.ListAllCampaigns(new ListAllCampaignsRequest());
    // TODO: Handle 'response' of type CampaignsResponse
}
catch (ApiException<ListAllCampaignsError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAllCampaignsRequest](src/Activecampaign/Requests/Campaigns/ListAllCampaignsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CampaignsResponse](src/Activecampaign/Models/CampaignsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[ListAllCampaignsError](src/Activecampaign/Errors/ListAllCampaignsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CampaignsResponseRetrieveACampaign&gt; RetrieveACampaign(RetrieveACampaignRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Campaigns.RetrieveACampaign(new RetrieveACampaignRequest { Id = 1 });
    // TODO: Handle 'response' of type CampaignsResponseRetrieveACampaign
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveACampaignRequest](src/Activecampaign/Requests/Campaigns/RetrieveACampaignRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CampaignsResponseRetrieveACampaign](src/Activecampaign/Models/CampaignsResponseRetrieveACampaign.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CampaignsLinksResponse&gt; RetrieveLinksAssociatedCampaign(RetrieveLinksAssociatedCampaignRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Campaigns.RetrieveLinksAssociatedCampaign(new RetrieveLinksAssociatedCampaignRequest
    {
        Id = 1,
    });
    // TODO: Handle 'response' of type CampaignsLinksResponse
}
catch (ApiException<RetrieveLinksAssociatedCampaignError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveLinksAssociatedCampaignRequest](src/Activecampaign/Requests/Campaigns/RetrieveLinksAssociatedCampaignRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CampaignsLinksResponse](src/Activecampaign/Models/CampaignsLinksResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveLinksAssociatedCampaignError](src/Activecampaign/Errors/RetrieveLinksAssociatedCampaignError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ChildAccountSnapshots

> Source: [ChildAccountSnapshots](src/Activecampaign/Api/ChildAccountSnapshots.cs)

<details>
<summary><code>Task DeleteChildAccountSnapshotsDeleteSnapshot(DeleteChildAccountSnapshotsDeleteSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ChildAccountSnapshots.DeleteChildAccountSnapshotsDeleteSnapshot(
        new DeleteChildAccountSnapshotsDeleteSnapshotRequest { SnapshotId = "some example string" });
}
catch (ApiException<DeleteChildAccountSnapshotsDeleteSnapshotError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteChildAccountSnapshotsDeleteSnapshotRequest](src/Activecampaign/Requests/ChildAccountSnapshots/DeleteChildAccountSnapshotsDeleteSnapshotRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteChildAccountSnapshotsDeleteSnapshotError](src/Activecampaign/Errors/DeleteChildAccountSnapshotsDeleteSnapshotError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AccountCloningStatusListResponse&gt; GetChildAccountSnapshotsGetList(GetChildAccountSnapshotsGetListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ChildAccountSnapshots.GetChildAccountSnapshotsGetList(
        new GetChildAccountSnapshotsGetListRequest { Status = "in_progress,success" });
    // TODO: Handle 'response' of type AccountCloningStatusListResponse
}
catch (ApiException<GetChildAccountSnapshotsGetListError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetChildAccountSnapshotsGetListRequest](src/Activecampaign/Requests/ChildAccountSnapshots/GetChildAccountSnapshotsGetListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccountCloningStatusListResponse](src/Activecampaign/Models/AccountCloningStatusListResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetChildAccountSnapshotsGetListError](src/Activecampaign/Errors/GetChildAccountSnapshotsGetListError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Am2GetSnapshotsResponse&gt; GetChildAccountSnapshotsListSnapshotByReseller(GetChildAccountSnapshotsListSnapshotByResellerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ChildAccountSnapshots.GetChildAccountSnapshotsListSnapshotByReseller(
        new GetChildAccountSnapshotsListSnapshotByResellerRequest());
    // TODO: Handle 'response' of type Am2GetSnapshotsResponse
}
catch (ApiException<GetChildAccountSnapshotsListSnapshotByResellerError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetChildAccountSnapshotsListSnapshotByResellerRequest](src/Activecampaign/Requests/ChildAccountSnapshots/GetChildAccountSnapshotsListSnapshotByResellerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Am2GetSnapshotsResponse](src/Activecampaign/Models/Am2GetSnapshotsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetChildAccountSnapshotsListSnapshotByResellerError](src/Activecampaign/Errors/GetChildAccountSnapshotsListSnapshotByResellerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PostChildAccountSnapshotsCreateSnapshot(PostChildAccountSnapshotsCreateSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ChildAccountSnapshots.PostChildAccountSnapshotsCreateSnapshot(
        new PostChildAccountSnapshotsCreateSnapshotRequest
        {
            Body = new Am2CreateSnapshotRequest { AccountId = 1, Name = "some example string" },
        });
}
catch (ApiException<PostChildAccountSnapshotsCreateSnapshotError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostChildAccountSnapshotsCreateSnapshotRequest](src/Activecampaign/Requests/ChildAccountSnapshots/PostChildAccountSnapshotsCreateSnapshotRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[PostChildAccountSnapshotsCreateSnapshotError](src/Activecampaign/Errors/PostChildAccountSnapshotsCreateSnapshotError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ChildAccounts

> Source: [ChildAccounts](src/Activecampaign/Api/ChildAccounts.cs)

<details>
<summary><code>Task&lt;ListAccountForSnapshotResponse&gt; GetChildAccountsGetForSnapshots(GetChildAccountsGetForSnapshotsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ChildAccounts.GetChildAccountsGetForSnapshots(
        new GetChildAccountsGetForSnapshotsRequest());
    // TODO: Handle 'response' of type ListAccountForSnapshotResponse
}
catch (ApiException<GetChildAccountsGetForSnapshotsError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetChildAccountsGetForSnapshotsRequest](src/Activecampaign/Requests/ChildAccounts/GetChildAccountsGetForSnapshotsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAccountForSnapshotResponse](src/Activecampaign/Models/ListAccountForSnapshotResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetChildAccountsGetForSnapshotsError](src/Activecampaign/Errors/GetChildAccountsGetForSnapshotsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ChildAccountListResponse&gt; GetChildAccountsGetList(GetChildAccountsGetListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ChildAccounts.GetChildAccountsGetList(new GetChildAccountsGetListRequest());
    // TODO: Handle 'response' of type ChildAccountListResponse
}
catch (ApiException<GetChildAccountsGetListError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetChildAccountsGetListRequest](src/Activecampaign/Requests/ChildAccounts/GetChildAccountsGetListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ChildAccountListResponse](src/Activecampaign/Models/ChildAccountListResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetChildAccountsGetListError](src/Activecampaign/Errors/GetChildAccountsGetListError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PostChildAccountsCreate(PostChildAccountsCreateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

For getting list of products use documentation here: https://www.activecampaign.com/partner/api/v2/example.php?call=/api/v1/products.
More detailed instructions can be found in Step 1 of this document: https://www.activecampaign.com/partner/api/v2/account_add_flow.php

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ChildAccounts.PostChildAccountsCreate(new PostChildAccountsCreateRequest
    {
        Body = new CreateAccountRequest
        {
            AccountName = "some example string",
            Name = "some example string",
            Email = "user@example.com",
            Notification = "some example string",
            BillingInterval = 1,
            Products = [
                new ChildAccountsProduct
                {
                    Code = "some example string",
                    Tier = "some example string",
                    Entitlements = entitlements,
                },
            ],
            Country = "US",
        },
    });
}
catch (ApiException<PostChildAccountsCreateError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostChildAccountsCreateRequest](src/Activecampaign/Requests/ChildAccounts/PostChildAccountsCreateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[PostChildAccountsCreateError](src/Activecampaign/Errors/PostChildAccountsCreateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Contacts

> Source: [Contacts](src/Activecampaign/Api/Contacts.cs)

<details>
<summary><code>Task&lt;ContactsResponse&gt; CreateANewContact(CreateANewContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.CreateANewContact(new CreateANewContactRequest
    {
        Body = new ContactsRequest
        {
            Contact = new ContactActiveCampaignApiV3ContactsApi
            {
                Email = "johndoe@example.com",
                FirstName = "John",
                LastName = "Doe",
                Phone = "7223224241",
                FieldValues = [],
            },
        },
    });
    // TODO: Handle 'response' of type ContactsResponse
}
catch (ApiException<CreateANewContactError> ex)
{
    if (ex.Error.TryGetContacts404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Contacts404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateANewContactRequest](src/Activecampaign/Requests/Contacts/CreateANewContactRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactsResponse](src/Activecampaign/Models/ContactsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateANewContactError](src/Activecampaign/Errors/CreateANewContactError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactDealsResponse&gt; CreateASecondaryContact(CreateASecondaryContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new secondary contact for a deal

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.CreateASecondaryContact(new CreateASecondaryContactRequest
    {
        Body = new ContactDealsRequest
        {
            ContactDeal = new ContactDealContactDealsRequest { Deal = "2", Contact = "1" },
        },
    });
    // TODO: Handle 'response' of type ContactDealsResponse
}
catch (ApiException<CreateASecondaryContactError> ex)
{
    if (ex.Error.TryGetContactDeals422ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ContactDeals422ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateASecondaryContactRequest](src/Activecampaign/Requests/Contacts/CreateASecondaryContactRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactDealsResponse](src/Activecampaign/Models/ContactDealsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateASecondaryContactError](src/Activecampaign/Errors/CreateASecondaryContactError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactTagsResponse&gt; CreateContactTag(CreateContactTagRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a contact tag object

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.CreateContactTag(new CreateContactTagRequest
    {
        Body = new ContactTagsRequest { ContactTag = new ContactTag { Contact = 1, Tag = 20 } },
    });
    // TODO: Handle 'response' of type ContactTagsResponse
}
catch (ApiException<CreateContactTagError> ex)
{
    if (ex.Error.TryGetContactTags404ErrorCreateContactTag(out var error))
    {
        // TODO: Handle 'error' of type ContactTags404ErrorCreateContactTag
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateContactTagRequest](src/Activecampaign/Requests/Contacts/CreateContactTagRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactTagsResponse](src/Activecampaign/Models/ContactTagsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateContactTagError](src/Activecampaign/Errors/CreateContactTagError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactAutomationsResponse&gt; CreateNewContactautomation(CreateNewContactautomationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.CreateNewContactautomation(new CreateNewContactautomationRequest
    {
        Body = new ContactAutomationsRequest
        {
            ContactAutomation = new ContactAutomationContactAutomationsRequest { Contact = 117, Automation = 42 },
        },
    });
    // TODO: Handle 'response' of type ContactAutomationsResponse
}
catch (ApiException<CreateNewContactautomationError> ex)
{
    if (ex.Error.TryGetContactAutomations403ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ContactAutomations403ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateNewContactautomationRequest](src/Activecampaign/Requests/Contacts/CreateNewContactautomationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactAutomationsResponse](src/Activecampaign/Models/ContactAutomationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateNewContactautomationError](src/Activecampaign/Errors/CreateNewContactautomationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAContactautomation(DeleteAContactautomationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.DeleteAContactautomation(new DeleteAContactautomationRequest { Id = 1 });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAContactautomationError> ex)
{
    if (ex.Error.TryGetContactAutomations403ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ContactAutomations403ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAContactautomationRequest](src/Activecampaign/Requests/Contacts/DeleteAContactautomationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteAContactautomationError](src/Activecampaign/Errors/DeleteAContactautomationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteASecondaryContact(DeleteASecondaryContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an existing secondary contact

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.DeleteASecondaryContact(new DeleteASecondaryContactRequest { Id = 1 });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteASecondaryContactError> ex)
{
    if (ex.Error.TryGetContactDeals404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ContactDeals404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteASecondaryContactRequest](src/Activecampaign/Requests/Contacts/DeleteASecondaryContactRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteASecondaryContactError](src/Activecampaign/Errors/DeleteASecondaryContactError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteContact(DeleteContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an existing contact

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.DeleteContact(new DeleteContactRequest { Id = 1 });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteContactError> ex)
{
    if (ex.Error.TryGetContacts404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Contacts404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteContactRequest](src/Activecampaign/Requests/Contacts/DeleteContactRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteContactError](src/Activecampaign/Errors/DeleteContactError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactsResponseGetContact&gt; GetContact(GetContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve an existing contact

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.GetContact(new GetContactRequest { Id = 1 });
    // TODO: Handle 'response' of type ContactsResponseGetContact
}
catch (ApiException<GetContactError> ex)
{
    if (ex.Error.TryGetContacts404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Contacts404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetContactRequest](src/Activecampaign/Requests/Contacts/GetContactRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactsResponseGetContact](src/Activecampaign/Models/ContactsResponseGetContact.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetContactError](src/Activecampaign/Errors/GetContactError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactsTrackingLogsResponseGetContactsTrackingLogsevents&gt; GetContactsTrackingLogsevents(GetContactsTrackingLogseventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a log of events for a Contact

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.GetContactsTrackingLogsevents(new GetContactsTrackingLogseventsRequest
    {
        ContactId = "some example string",
    });
    // TODO: Handle 'response' of type ContactsTrackingLogsResponseGetContactsTrackingLogsevents
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetContactsTrackingLogseventsRequest](src/Activecampaign/Requests/Contacts/GetContactsTrackingLogseventsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactsTrackingLogsResponseGetContactsTrackingLogsevents](src/Activecampaign/Models/ContactsTrackingLogsResponseGetContactsTrackingLogsevents.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactAutomationsResponseListAllContactAutomations&gt; ListAllContactAutomations(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ListAllContactAutomations();
    // TODO: Handle 'response' of type ContactAutomationsResponseListAllContactAutomations
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactAutomationsResponseListAllContactAutomations](src/Activecampaign/Models/ContactAutomationsResponseListAllContactAutomations.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactsContactAutomationsResponse&gt; ListAllContactautomationsForContact(ListAllContactautomationsForContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ListAllContactautomationsForContact(
        new ListAllContactautomationsForContactRequest { Id = 1 });
    // TODO: Handle 'response' of type ContactsContactAutomationsResponse
}
catch (ApiException<ListAllContactautomationsForContactError> ex)
{
    if (ex.Error.TryGetContactsContactAutomations404ErrorListAllContactautomationsForContact(out var error))
    {
        // TODO: Handle 'error' of type ContactsContactAutomations404ErrorListAllContactautomationsForContact
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAllContactautomationsForContactRequest](src/Activecampaign/Requests/Contacts/ListAllContactautomationsForContactRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactsContactAutomationsResponse](src/Activecampaign/Models/ContactsContactAutomationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[ListAllContactautomationsForContactError](src/Activecampaign/Errors/ListAllContactautomationsForContactError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactsResponseListAllContactsOneOf&gt; ListAllContacts(ListAllContactsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Use this API endpoint to list all contacts, search contacts, or filter contacts by many criteria. For example, search for specific contacts by email, list, account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ListAllContacts(new ListAllContactsRequest());
    // TODO: Handle 'response' of type ContactsResponseListAllContactsOneOf
}
catch (ApiException<ListAllContactsError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAllContactsRequest](src/Activecampaign/Requests/Contacts/ListAllContactsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactsResponseListAllContactsOneOf](src/Activecampaign/Models/AnyOf/ContactsResponseListAllContactsOneOf.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[ListAllContactsError](src/Activecampaign/Errors/ListAllContactsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactDealsResponseListAllSecondaryContacts&gt; ListAllSecondaryContacts(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve all secondary contacts

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ListAllSecondaryContacts();
    // TODO: Handle 'response' of type ContactDealsResponseListAllSecondaryContacts
}
catch (ApiException<ListAllSecondaryContactsError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactDealsResponseListAllSecondaryContacts](src/Activecampaign/Models/ContactDealsResponseListAllSecondaryContacts.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[ListAllSecondaryContactsError](src/Activecampaign/Errors/ListAllSecondaryContactsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; RemoveAContactsTag(RemoveAContactsTagRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a contact tag object

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.RemoveAContactsTag(new RemoveAContactsTagRequest { Id = 1 });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RemoveAContactsTagError> ex)
{
    if (ex.Error.TryGetContactTags404ErrorRemoveAContactsTagModel(out var error))
    {
        // TODO: Handle 'error' of type ContactTags404ErrorRemoveAContactsTagModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveAContactsTagRequest](src/Activecampaign/Requests/Contacts/RemoveAContactsTagRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RemoveAContactsTagError](src/Activecampaign/Errors/RemoveAContactsTagError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactAutomationsResponseRetrieveAContactautomation&gt; RetrieveAContactautomation(RetrieveAContactautomationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.RetrieveAContactautomation(new RetrieveAContactautomationRequest { Id = 1 });
    // TODO: Handle 'response' of type ContactAutomationsResponseRetrieveAContactautomation
}
catch (ApiException<RetrieveAContactautomationError> ex)
{
    if (ex.Error.TryGetContactAutomations404ErrorRetrieveAContactautomation(out var error))
    {
        // TODO: Handle 'error' of type ContactAutomations404ErrorRetrieveAContactautomation
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveAContactautomationRequest](src/Activecampaign/Requests/Contacts/RetrieveAContactautomationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactAutomationsResponseRetrieveAContactautomation](src/Activecampaign/Models/ContactAutomationsResponseRetrieveAContactautomation.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveAContactautomationError](src/Activecampaign/Errors/RetrieveAContactautomationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactsScoreValuesResponse&gt; RetrieveAContactsScoreValue(RetrieveAContactsScoreValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.RetrieveAContactsScoreValue(new RetrieveAContactsScoreValueRequest { Id = 1 });
    // TODO: Handle 'response' of type ContactsScoreValuesResponse
}
catch (ApiException<RetrieveAContactsScoreValueError> ex)
{
    if (ex.Error.TryGetContactsScoreValues404ErrorRetrieveAContactsScoreValue(out var error))
    {
        // TODO: Handle 'error' of type ContactsScoreValues404ErrorRetrieveAContactsScoreValue
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveAContactsScoreValueRequest](src/Activecampaign/Requests/Contacts/RetrieveAContactsScoreValueRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactsScoreValuesResponse](src/Activecampaign/Models/ContactsScoreValuesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveAContactsScoreValueError](src/Activecampaign/Errors/RetrieveAContactsScoreValueError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactDealsResponseRetrieveASecondaryContact&gt; RetrieveASecondaryContact(RetrieveASecondaryContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve an existing secondary contact

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.RetrieveASecondaryContact(new RetrieveASecondaryContactRequest { Id = 1 });
    // TODO: Handle 'response' of type ContactDealsResponseRetrieveASecondaryContact
}
catch (ApiException<RetrieveASecondaryContactError> ex)
{
    if (ex.Error.TryGetContactDeals404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ContactDeals404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveASecondaryContactRequest](src/Activecampaign/Requests/Contacts/RetrieveASecondaryContactRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactDealsResponseRetrieveASecondaryContact](src/Activecampaign/Models/ContactDealsResponseRetrieveASecondaryContact.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveASecondaryContactError](src/Activecampaign/Errors/RetrieveASecondaryContactError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactsAccountContactsResponse&gt; RetrieveContactAccountContacts(RetrieveContactAccountContactsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.RetrieveContactAccountContacts(new RetrieveContactAccountContactsRequest
    {
        Id = 1,
    });
    // TODO: Handle 'response' of type ContactsAccountContactsResponse
}
catch (ApiException<RetrieveContactAccountContactsError> ex)
{
    if (ex.Error.TryGetContactsAccountContacts404ErrorRetrieveContactAccountContacts(out var error))
    {
        // TODO: Handle 'error' of type ContactsAccountContacts404ErrorRetrieveContactAccountContacts
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveContactAccountContactsRequest](src/Activecampaign/Requests/Contacts/RetrieveContactAccountContactsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactsAccountContactsResponse](src/Activecampaign/Models/ContactsAccountContactsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveContactAccountContactsError](src/Activecampaign/Errors/RetrieveContactAccountContactsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactsAutomationEntryCountsResponse&gt; RetrieveContactAutomationEntryCounts(RetrieveContactAutomationEntryCountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.RetrieveContactAutomationEntryCounts(
        new RetrieveContactAutomationEntryCountsRequest { Id = 1 });
    // TODO: Handle 'response' of type ContactsAutomationEntryCountsResponse
}
catch (ApiException<RetrieveContactAutomationEntryCountsError> ex)
{
    if (ex.Error.TryGetContactsAutomationEntryCounts404ErrorRetrieveContactAutomationEntryCounts(out var error))
    {
        // TODO: Handle 'error' of type ContactsAutomationEntryCounts404ErrorRetrieveContactAutomationEntryCounts
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveContactAutomationEntryCountsRequest](src/Activecampaign/Requests/Contacts/RetrieveContactAutomationEntryCountsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactsAutomationEntryCountsResponse](src/Activecampaign/Models/ContactsAutomationEntryCountsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveContactAutomationEntryCountsError](src/Activecampaign/Errors/RetrieveContactAutomationEntryCountsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactsBounceLogsResponse&gt; RetrieveContactBounceLogs(RetrieveContactBounceLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.RetrieveContactBounceLogs(new RetrieveContactBounceLogsRequest { Id = 1 });
    // TODO: Handle 'response' of type ContactsBounceLogsResponse
}
catch (ApiException<RetrieveContactBounceLogsError> ex)
{
    if (ex.Error.TryGetContactsBounceLogs404ErrorRetrieveContactBounceLogs(out var error))
    {
        // TODO: Handle 'error' of type ContactsBounceLogs404ErrorRetrieveContactBounceLogs
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveContactBounceLogsRequest](src/Activecampaign/Requests/Contacts/RetrieveContactBounceLogsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactsBounceLogsResponse](src/Activecampaign/Models/ContactsBounceLogsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveContactBounceLogsError](src/Activecampaign/Errors/RetrieveContactBounceLogsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactsContactDataResponse&gt; RetrieveContactData(RetrieveContactDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.RetrieveContactData(new RetrieveContactDataRequest { Id = 1 });
    // TODO: Handle 'response' of type ContactsContactDataResponse
}
catch (ApiException<RetrieveContactDataError> ex)
{
    if (ex.Error.TryGetContactsContactData404ErrorRetrieveContactData(out var error))
    {
        // TODO: Handle 'error' of type ContactsContactData404ErrorRetrieveContactData
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveContactDataRequest](src/Activecampaign/Requests/Contacts/RetrieveContactDataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactsContactDataResponse](src/Activecampaign/Models/ContactsContactDataResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveContactDataError](src/Activecampaign/Errors/RetrieveContactDataError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactsDealsResponse&gt; RetrieveContactDeals(RetrieveContactDealsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.RetrieveContactDeals(new RetrieveContactDealsRequest { Id = 1 });
    // TODO: Handle 'response' of type ContactsDealsResponse
}
catch (ApiException<RetrieveContactDealsError> ex)
{
    if (ex.Error.TryGetContactsDeals404ErrorRetrieveContactDeals(out var error))
    {
        // TODO: Handle 'error' of type ContactsDeals404ErrorRetrieveContactDeals
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveContactDealsRequest](src/Activecampaign/Requests/Contacts/RetrieveContactDealsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactsDealsResponse](src/Activecampaign/Models/ContactsDealsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveContactDealsError](src/Activecampaign/Errors/RetrieveContactDealsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactsContactDealsResponse&gt; RetrieveContactDealsList(RetrieveContactDealsListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.RetrieveContactDealsList(new RetrieveContactDealsListRequest { Id = 1 });
    // TODO: Handle 'response' of type ContactsContactDealsResponse
}
catch (ApiException<RetrieveContactDealsListError> ex)
{
    if (ex.Error.TryGetContactsContactDeals404ErrorRetrieveContactDealsList(out var error))
    {
        // TODO: Handle 'error' of type ContactsContactDeals404ErrorRetrieveContactDealsList
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveContactDealsListRequest](src/Activecampaign/Requests/Contacts/RetrieveContactDealsListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactsContactDealsResponse](src/Activecampaign/Models/ContactsContactDealsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveContactDealsListError](src/Activecampaign/Errors/RetrieveContactDealsListError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactsFieldValuesResponse&gt; RetrieveContactFieldValues(RetrieveContactFieldValuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.RetrieveContactFieldValues(new RetrieveContactFieldValuesRequest { Id = 1 });
    // TODO: Handle 'response' of type ContactsFieldValuesResponse
}
catch (ApiException<RetrieveContactFieldValuesError> ex)
{
    if (ex.Error.TryGetContactsFieldValues404ErrorRetrieveContactFieldValues(out var error))
    {
        // TODO: Handle 'error' of type ContactsFieldValues404ErrorRetrieveContactFieldValues
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveContactFieldValuesRequest](src/Activecampaign/Requests/Contacts/RetrieveContactFieldValuesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactsFieldValuesResponse](src/Activecampaign/Models/ContactsFieldValuesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveContactFieldValuesError](src/Activecampaign/Errors/RetrieveContactFieldValuesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactsGeoIpsResponse&gt; RetrieveContactGeoIps(RetrieveContactGeoIpsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.RetrieveContactGeoIps(new RetrieveContactGeoIpsRequest { Id = 1 });
    // TODO: Handle 'response' of type ContactsGeoIpsResponse
}
catch (ApiException<RetrieveContactGeoIpsError> ex)
{
    if (ex.Error.TryGetContactsGeoIps404ErrorRetrieveContactGeoIps(out var error))
    {
        // TODO: Handle 'error' of type ContactsGeoIps404ErrorRetrieveContactGeoIps
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveContactGeoIpsRequest](src/Activecampaign/Requests/Contacts/RetrieveContactGeoIpsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactsGeoIpsResponse](src/Activecampaign/Models/ContactsGeoIpsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveContactGeoIpsError](src/Activecampaign/Errors/RetrieveContactGeoIpsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactsContactGoalsResponse&gt; RetrieveContactGoals(RetrieveContactGoalsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.RetrieveContactGoals(new RetrieveContactGoalsRequest { Id = 1 });
    // TODO: Handle 'response' of type ContactsContactGoalsResponse
}
catch (ApiException<RetrieveContactGoalsError> ex)
{
    if (ex.Error.TryGetContactsContactGoals404ErrorRetrieveContactGoals(out var error))
    {
        // TODO: Handle 'error' of type ContactsContactGoals404ErrorRetrieveContactGoals
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveContactGoalsRequest](src/Activecampaign/Requests/Contacts/RetrieveContactGoalsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactsContactGoalsResponse](src/Activecampaign/Models/ContactsContactGoalsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveContactGoalsError](src/Activecampaign/Errors/RetrieveContactGoalsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactsContactListsResponse&gt; RetrieveContactListMemberships(RetrieveContactListMembershipsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.RetrieveContactListMemberships(new RetrieveContactListMembershipsRequest
    {
        Id = 1,
    });
    // TODO: Handle 'response' of type ContactsContactListsResponse
}
catch (ApiException<RetrieveContactListMembershipsError> ex)
{
    if (ex.Error.TryGetContactsContactLists404ErrorRetrieveContactListMemberships(out var error))
    {
        // TODO: Handle 'error' of type ContactsContactLists404ErrorRetrieveContactListMemberships
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveContactListMembershipsRequest](src/Activecampaign/Requests/Contacts/RetrieveContactListMembershipsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactsContactListsResponse](src/Activecampaign/Models/ContactsContactListsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveContactListMembershipsError](src/Activecampaign/Errors/RetrieveContactListMembershipsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactsContactLogsResponse&gt; RetrieveContactLogs(RetrieveContactLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.RetrieveContactLogs(new RetrieveContactLogsRequest { Id = 1 });
    // TODO: Handle 'response' of type ContactsContactLogsResponse
}
catch (ApiException<RetrieveContactLogsError> ex)
{
    if (ex.Error.TryGetContactsContactLogs404ErrorRetrieveContactLogs(out var error))
    {
        // TODO: Handle 'error' of type ContactsContactLogs404ErrorRetrieveContactLogs
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveContactLogsRequest](src/Activecampaign/Requests/Contacts/RetrieveContactLogsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactsContactLogsResponse](src/Activecampaign/Models/ContactsContactLogsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveContactLogsError](src/Activecampaign/Errors/RetrieveContactLogsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactsNotesResponse&gt; RetrieveContactNotes(RetrieveContactNotesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.RetrieveContactNotes(new RetrieveContactNotesRequest { Id = 1 });
    // TODO: Handle 'response' of type ContactsNotesResponse
}
catch (ApiException<RetrieveContactNotesError> ex)
{
    if (ex.Error.TryGetContactsNotes404ErrorRetrieveContactNotes(out var error))
    {
        // TODO: Handle 'error' of type ContactsNotes404ErrorRetrieveContactNotes
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveContactNotesRequest](src/Activecampaign/Requests/Contacts/RetrieveContactNotesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactsNotesResponse](src/Activecampaign/Models/ContactsNotesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveContactNotesError](src/Activecampaign/Errors/RetrieveContactNotesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactsOrganizationResponse&gt; RetrieveContactOrganization(RetrieveContactOrganizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.RetrieveContactOrganization(new RetrieveContactOrganizationRequest { Id = 1 });
    // TODO: Handle 'response' of type ContactsOrganizationResponse
}
catch (ApiException<RetrieveContactOrganizationError> ex)
{
    if (ex.Error.TryGetContactsOrganization404ErrorRetrieveContactOrganization(out var error))
    {
        // TODO: Handle 'error' of type ContactsOrganization404ErrorRetrieveContactOrganization
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveContactOrganizationRequest](src/Activecampaign/Requests/Contacts/RetrieveContactOrganizationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactsOrganizationResponse](src/Activecampaign/Models/ContactsOrganizationResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveContactOrganizationError](src/Activecampaign/Errors/RetrieveContactOrganizationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactsPlusAppendResponse&gt; RetrieveContactPlusAppend(RetrieveContactPlusAppendRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.RetrieveContactPlusAppend(new RetrieveContactPlusAppendRequest { Id = 1 });
    // TODO: Handle 'response' of type ContactsPlusAppendResponse
}
catch (ApiException<RetrieveContactPlusAppendError> ex)
{
    if (ex.Error.TryGetContactsPlusAppend404ErrorRetrieveContactPlusAppend(out var error))
    {
        // TODO: Handle 'error' of type ContactsPlusAppend404ErrorRetrieveContactPlusAppend
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveContactPlusAppendRequest](src/Activecampaign/Requests/Contacts/RetrieveContactPlusAppendRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactsPlusAppendResponse](src/Activecampaign/Models/ContactsPlusAppendResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveContactPlusAppendError](src/Activecampaign/Errors/RetrieveContactPlusAppendError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactsTrackingLogsResponse&gt; RetrieveContactTrackingLogs(RetrieveContactTrackingLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.RetrieveContactTrackingLogs(new RetrieveContactTrackingLogsRequest { Id = 1 });
    // TODO: Handle 'response' of type ContactsTrackingLogsResponse
}
catch (ApiException<RetrieveContactTrackingLogsError> ex)
{
    if (ex.Error.TryGetContactsTrackingLogs404ErrorRetrieveContactTrackingLogs(out var error))
    {
        // TODO: Handle 'error' of type ContactsTrackingLogs404ErrorRetrieveContactTrackingLogs
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveContactTrackingLogsRequest](src/Activecampaign/Requests/Contacts/RetrieveContactTrackingLogsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactsTrackingLogsResponse](src/Activecampaign/Models/ContactsTrackingLogsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveContactTrackingLogsError](src/Activecampaign/Errors/RetrieveContactTrackingLogsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactSyncResponse&gt; SyncAContactsData(SyncAContactsDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.SyncAContactsData(new SyncAContactsDataRequest
    {
        Body = new ContactSyncRequest
        {
            Contact = new ContactContactSyncRequest
            {
                Email = "jondoe@example.com",
                FirstName = "John",
                LastName = "Doe",
                Phone = "7223224241",
                FieldValues = [],
            },
        },
    });
    // TODO: Handle 'response' of type ContactSyncResponse
}
catch (ApiException<SyncAContactsDataError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SyncAContactsDataRequest](src/Activecampaign/Requests/Contacts/SyncAContactsDataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactSyncResponse](src/Activecampaign/Models/ContactSyncResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[SyncAContactsDataError](src/Activecampaign/Errors/SyncAContactsDataError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactsResponseUpdateAContactNew&gt; UpdateAContactNew(UpdateAContactNewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.UpdateAContactNew(new UpdateAContactNewRequest
    {
        Id = 1,
        Body = new ContactsRequestUpdateAContactNew
        {
            Contact = new ContactContactsRequest
            {
                Email = "johndoe@example.com",
                FirstName = "John",
                LastName = "Doe",
                FieldValues = [],
            },
        },
    });
    // TODO: Handle 'response' of type ContactsResponseUpdateAContactNew
}
catch (ApiException<UpdateAContactNewError> ex)
{
    if (ex.Error.TryGetContacts404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Contacts404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAContactNewRequest](src/Activecampaign/Requests/Contacts/UpdateAContactNewRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactsResponseUpdateAContactNew](src/Activecampaign/Models/ContactsResponseUpdateAContactNew.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[UpdateAContactNewError](src/Activecampaign/Errors/UpdateAContactNewError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactDealsResponseUpdateASecondaryContactWithDeals&gt; UpdateASecondaryContact(UpdateASecondaryContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an existing secondary contact

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.UpdateASecondaryContact(new UpdateASecondaryContactRequest
    {
        Id = 1,
        Body = new ContactDealsRequestUpdateASecondaryContact
        {
            ContactDeal = new ContactDealContactDealsRequestUpdateASecondaryContact
            {
                Deal = "1",
                Contact = "4",
                Role = 1,
            },
        },
    });
    // TODO: Handle 'response' of type ContactDealsResponseUpdateASecondaryContactWithDeals
}
catch (ApiException<UpdateASecondaryContactError> ex)
{
    if (ex.Error.TryGetContactDeals404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ContactDeals404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateASecondaryContactRequest](src/Activecampaign/Requests/Contacts/UpdateASecondaryContactRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactDealsResponseUpdateASecondaryContactWithDeals](src/Activecampaign/Models/ContactDealsResponseUpdateASecondaryContactWithDeals.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[UpdateASecondaryContactError](src/Activecampaign/Errors/UpdateASecondaryContactError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactListsResponse&gt; UpdateListStatusForContact(UpdateListStatusForContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Subscribe a contact to a list or unsubscribe a contact from a list.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.UpdateListStatusForContact(new UpdateListStatusForContactRequest
    {
        Body = new ContactListsRequest
        {
            ContactList = new ContactListContactListsRequest { List = "2", Contact = "1", Status = "1" },
        },
    });
    // TODO: Handle 'response' of type ContactListsResponse
}
catch (ApiException<UpdateListStatusForContactError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateListStatusForContactRequest](src/Activecampaign/Requests/Contacts/UpdateListStatusForContactRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactListsResponse](src/Activecampaign/Models/ContactListsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[UpdateListStatusForContactError](src/Activecampaign/Errors/UpdateListStatusForContactError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Conversations

> Source: [Conversations](src/Activecampaign/Api/Conversations.cs)

<details>
<summary><code>Task&lt;PaginatedConversationReadSimpleList&gt; ListConversations(ListConversationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists Conversations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Conversations.ListConversations(new ListConversationsRequest
    {
        Contact = Guid.Parse("a3ff7ee5-0c11-49e2-a0d6-7e316626f7b1"),
    });
    // TODO: Handle 'response' of type PaginatedConversationReadSimpleList
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListConversationsRequest](src/Activecampaign/Requests/Conversations/ListConversationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedConversationReadSimpleList](src/Activecampaign/Models/PaginatedConversationReadSimpleList.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ConversationEdit&gt; PartiallyUpdateAConversation(PartiallyUpdateAConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Partially update a Conversation

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Conversations.PartiallyUpdateAConversation(new PartiallyUpdateAConversationRequest
    {
        IdTemplate = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type ConversationEdit
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PartiallyUpdateAConversationRequest](src/Activecampaign/Requests/Conversations/PartiallyUpdateAConversationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ConversationEdit](src/Activecampaign/Models/ConversationEdit.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ConversationEdit&gt; UpdateAConversation(UpdateAConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update a Conversation

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Conversations.UpdateAConversation(new UpdateAConversationRequest
    {
        IdTemplate = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Id = "some example string",
        Contact = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Assigned = [new UserBasicEdit { Id = 1 }],
        CreatedOn = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
        Source = ConversationSourceEnum.Inbox,
    });
    // TODO: Handle 'response' of type ConversationEdit
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAConversationRequest](src/Activecampaign/Requests/Conversations/UpdateAConversationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ConversationEdit](src/Activecampaign/Models/ConversationEdit.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CountHistory

> Source: [CountHistory](src/Activecampaign/Api/CountHistory.cs)

<details>
<summary><code>Task&lt;SegmentCountHistoryResponseRootDo&gt; GetCountHistoryBySegmentId(GetCountHistoryBySegmentIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Up to 50 results will be returned at once. To get the next page, request again with the last result's timestamp formatted as an EPOCH seconds value

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CountHistory.GetCountHistoryBySegmentId(new GetCountHistoryBySegmentIdRequest
    {
        SegmentId = "some example string",
    });
    // TODO: Handle 'response' of type SegmentCountHistoryResponseRootDo
}
catch (ApiException<GetCountHistoryBySegmentIdError> ex)
{
    if (ex.Error.TryGetErrorResponseRootDo(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseRootDo
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCountHistoryBySegmentIdRequest](src/Activecampaign/Requests/CountHistory/GetCountHistoryBySegmentIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SegmentCountHistoryResponseRootDo](src/Activecampaign/Models/SegmentCountHistoryResponseRootDo.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetCountHistoryBySegmentIdError](src/Activecampaign/Errors/GetCountHistoryBySegmentIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SegmentCountHistoryResponseRootDo&gt; GetCountHistoryWithTimestamp(GetCountHistoryWithTimestampRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Up to 50 results will be returned at once. To get the next page, request again with the last result's timestamp formatted as an EPOCH seconds value

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CountHistory.GetCountHistoryWithTimestamp(new GetCountHistoryWithTimestampRequest
    {
        SegmentId = "some example string",
        Timestamp = 1.5d,
    });
    // TODO: Handle 'response' of type SegmentCountHistoryResponseRootDo
}
catch (ApiException<GetCountHistoryWithTimestampError> ex)
{
    if (ex.Error.TryGetErrorResponseRootDo(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseRootDo
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCountHistoryWithTimestampRequest](src/Activecampaign/Requests/CountHistory/GetCountHistoryWithTimestampRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SegmentCountHistoryResponseRootDo](src/Activecampaign/Models/SegmentCountHistoryResponseRootDo.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetCountHistoryWithTimestampError](src/Activecampaign/Errors/GetCountHistoryWithTimestampError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Credits

> Source: [Credits](src/Activecampaign/Api/Credits.cs)

<details>
<summary><code>Task&lt;CreditsResponse&gt; GetSmsCreditData(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve the current period's sms credit usage and remaining balance

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Credits.GetSmsCreditData();
    // TODO: Handle 'response' of type CreditsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreditsResponse](src/Activecampaign/Models/CreditsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CustomObjects

> Source: [CustomObjects](src/Activecampaign/Api/CustomObjects.cs)

<details>
<summary><code>Task&lt;CustomObjectsSchemasChildResponse&gt; CreateAChildSchema(CreateAChildSchemaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomObjects.CreateAChildSchema(new CreateAChildSchemaRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type CustomObjectsSchemasChildResponse
}
catch (ApiException<CreateAChildSchemaError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAChildSchemaRequest](src/Activecampaign/Requests/CustomObjects/CreateAChildSchemaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CustomObjectsSchemasChildResponse](src/Activecampaign/Models/CustomObjectsSchemasChildResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateAChildSchemaError](src/Activecampaign/Errors/CreateAChildSchemaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CustomObjectsSchemasPublicResponse&gt; CreateAPublicSchema(CreateAPublicSchemaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomObjects.CreateAPublicSchema(new CreateAPublicSchemaRequest
    {
        Body = new CustomObjectsSchemasPublicRequest
        {
            Schema = new SchemaCustomObjectsSchemasPublicRequest
            {
                Slug = "event-tickets",
                AppId = "cxapp-studio-app-id",
                Labels = new LabelsVariantJltayb { Singular = "Event Ticket", Plural = "Event Tickets" },
                Description = "Event Tickets",
                Fields = [
                    new FieldWithSlug
                    {
                        Id = "name",
                        Labels = new LabelsVariantJltayb { Singular = "Name", Plural = "Names" },
                        Type = "textarea",
                    },
                ],
                Relationships = [
                    new Relationships
                    {
                        Id = "primary-contact",
                        Labels = new LabelsVariantJltayb { Singular = "Primary Contact", Plural = "Primary Contacts" },
                        Description = "Primary contact that owns a ticket",
                        Namespace = "contacts",
                    },
                ],
            },
        },
    });
    // TODO: Handle 'response' of type CustomObjectsSchemasPublicResponse
}
catch (ApiException<CreateAPublicSchemaError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAPublicSchemaRequest](src/Activecampaign/Requests/CustomObjects/CreateAPublicSchemaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CustomObjectsSchemasPublicResponse](src/Activecampaign/Models/CustomObjectsSchemasPublicResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateAPublicSchemaError](src/Activecampaign/Errors/CreateAPublicSchemaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CustomObjectsSchemasResponseWithSchema&gt; CreateASchema(CreateASchemaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomObjects.CreateASchema(new CreateASchemaRequest
    {
        Body = new CustomObjectsSchemasRequest
        {
            Schema = new SchemaCustomObjectsSchemasRequest
            {
                Slug = "my-object",
                Labels = new LabelsSchema { Singular = "My Object", Plural = "My Objects" },
                Description = "Sample Schema",
                Fields = [
                    new FieldWithSlug
                    {
                        Id = "my-number-field",
                        Labels = new LabelsVariantJltayb { Singular = "Number", Plural = "Numbers" },
                        Type = "number",
                        Scale = 0,
                    },
                ],
                Relationships = [
                    new RelationshipSchema
                    {
                        Id = "primary-contact",
                        Labels = new LabelsVariantJltayb { Singular = "Primary Contact", Plural = "Primary Contacts" },
                        Description = "Primary contact to this object",
                        Namespace = "contacts",
                        HasMany = false,
                    },
                ],
            },
        },
    });
    // TODO: Handle 'response' of type CustomObjectsSchemasResponseWithSchema
}
catch (ApiException<CreateASchemaError> ex)
{
    if (ex.Error.TryGetCustomObjectsSchemasResponseCreateASchema(out var error))
    {
        // TODO: Handle 'error' of type CustomObjectsSchemasResponseCreateASchema
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateASchemaRequest](src/Activecampaign/Requests/CustomObjects/CreateASchemaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CustomObjectsSchemasResponseWithSchema](src/Activecampaign/Models/CustomObjectsSchemasResponseWithSchema.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateASchemaError](src/Activecampaign/Errors/CreateASchemaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CustomObjectsRecordsResponseCreateOrUpdateRecord&gt; CreateOrUpdateRecord(CreateOrUpdateRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomObjects.CreateOrUpdateRecord(new CreateOrUpdateRecordRequest
    {
        SchemaId = "some example string",
    });
    // TODO: Handle 'response' of type CustomObjectsRecordsResponseCreateOrUpdateRecord
}
catch (ApiException<CreateOrUpdateRecordError> ex)
{
    if (ex.Error.TryGetCustomObjectsRecords400ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type CustomObjectsRecords400ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateOrUpdateRecordRequest](src/Activecampaign/Requests/CustomObjects/CreateOrUpdateRecordRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CustomObjectsRecordsResponseCreateOrUpdateRecord](src/Activecampaign/Models/CustomObjectsRecordsResponseCreateOrUpdateRecord.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateOrUpdateRecordError](src/Activecampaign/Errors/CreateOrUpdateRecordError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CustomObjectsSchemasFieldsResponseDeleteAField1&gt; DeleteAField1(DeleteAField1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deleting a schema field is an irreversible process.

Assuming a valid `202 Accepted` response is received, any associated field data on associated records will immediately be unavailable to the user. There may be a small delay if record requests are in the midst of processing when the field delete request is issued.

The deleted field id will *not* be immediately recycled for reuse. Users are encouraged to leverage the `?showFields=all` query parameter when programmatically creating new schema fields, to ensure field id uniqueness. Fields that have been deleted will contain a `status: marked_for_deletion` attribute.

The field delete operation is only permitted for admin users.
Field deletion is not permitted on public or child schemas (private schemas only).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomObjects.DeleteAField1(new DeleteAField1Request
    {
        SchemaId = "some example string",
        FieldId = "some example string",
    });
    // TODO: Handle 'response' of type CustomObjectsSchemasFieldsResponseDeleteAField1
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAField1Request](src/Activecampaign/Requests/CustomObjects/DeleteAField1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CustomObjectsSchemasFieldsResponseDeleteAField1](src/Activecampaign/Models/AnyOf/CustomObjectsSchemasFieldsResponseDeleteAField1.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; DeleteARecord(DeleteARecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomObjects.DeleteARecord(new DeleteARecordRequest
    {
        SchemaId = "some example string",
        RecordId = "some example string",
    });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<DeleteARecordError> ex)
{
    if (ex.Error.TryGetCustomObjectsRecords400ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type CustomObjectsRecords400ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteARecordRequest](src/Activecampaign/Requests/CustomObjects/DeleteARecordRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteARecordError](src/Activecampaign/Errors/DeleteARecordError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; DeleteARecordByExternalId(DeleteARecordByExternalIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomObjects.DeleteARecordByExternalId(new DeleteARecordByExternalIdRequest
    {
        SchemaId = "some example string",
        ExternalId = "some example string",
    });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<DeleteARecordByExternalIdError> ex)
{
    if (ex.Error.TryGetCustomObjectsRecordsExternal400ErrorDeleteARecordByExternalId(out var error))
    {
        // TODO: Handle 'error' of type CustomObjectsRecordsExternal400ErrorDeleteARecordByExternalId
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteARecordByExternalIdRequest](src/Activecampaign/Requests/CustomObjects/DeleteARecordByExternalIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteARecordByExternalIdError](src/Activecampaign/Errors/DeleteARecordByExternalIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; DeleteASchema(DeleteASchemaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomObjects.DeleteASchema(new DeleteASchemaRequest { Id = "some example string" });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<DeleteASchemaError> ex)
{
    if (ex.Error.TryGetCustomObjectsSchemas404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type CustomObjectsSchemas404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteASchemaRequest](src/Activecampaign/Requests/CustomObjects/DeleteASchemaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteASchemaError](src/Activecampaign/Errors/DeleteASchemaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CustomObjectsRecordsResponseGetASingleRecord&gt; GetASingleRecord(GetASingleRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomObjects.GetASingleRecord(new GetASingleRecordRequest
    {
        SchemaId = "some example string",
        RecordId = "some example string",
    });
    // TODO: Handle 'response' of type CustomObjectsRecordsResponseGetASingleRecord
}
catch (ApiException<GetASingleRecordError> ex)
{
    if (ex.Error.TryGetCustomObjectsRecords400ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type CustomObjectsRecords400ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetASingleRecordRequest](src/Activecampaign/Requests/CustomObjects/GetASingleRecordRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CustomObjectsRecordsResponseGetASingleRecord](src/Activecampaign/Models/CustomObjectsRecordsResponseGetASingleRecord.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetASingleRecordError](src/Activecampaign/Errors/GetASingleRecordError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CustomObjectsSchemasResponse&gt; ListAllSchemas(ListAllSchemasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve all schemas available within an account.

Users are encouraged to leverage the `?showFields=all` query parameter when programmatically creating new schema fields, to ensure field id uniqueness. Fields that have been deleted will contain a `status: marked_for_deletion` attribute.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomObjects.ListAllSchemas(new ListAllSchemasRequest());
    // TODO: Handle 'response' of type CustomObjectsSchemasResponse
}
catch (ApiException<ListAllSchemasError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAllSchemasRequest](src/Activecampaign/Requests/CustomObjects/ListAllSchemasRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CustomObjectsSchemasResponse](src/Activecampaign/Models/CustomObjectsSchemasResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[ListAllSchemasError](src/Activecampaign/Errors/ListAllSchemasError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CustomObjectsRecordsResponse&gt; ListRecordsCreatedFromASchema(ListRecordsCreatedFromASchemaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomObjects.ListRecordsCreatedFromASchema(new ListRecordsCreatedFromASchemaRequest
    {
        SchemaId = "some example string",
    });
    // TODO: Handle 'response' of type CustomObjectsRecordsResponse
}
catch (ApiException<ListRecordsCreatedFromASchemaError> ex)
{
    if (ex.Error.TryGetCustomObjectsRecords400ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type CustomObjectsRecords400ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRecordsCreatedFromASchemaRequest](src/Activecampaign/Requests/CustomObjects/ListRecordsCreatedFromASchemaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CustomObjectsRecordsResponse](src/Activecampaign/Models/CustomObjectsRecordsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[ListRecordsCreatedFromASchemaError](src/Activecampaign/Errors/ListRecordsCreatedFromASchemaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CustomObjectsSchemasResponseWithSchema&gt; RetrieveASchema(RetrieveASchemaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a specific schema by id.

Users are encouraged to leverage the `?showFields=all` query parameter when programmatically creating new schema fields, to ensure field id uniqueness. Fields that have been deleted will contain a `status: marked_for_deletion` attribute.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomObjects.RetrieveASchema(new RetrieveASchemaRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type CustomObjectsSchemasResponseWithSchema
}
catch (ApiException<RetrieveASchemaError> ex)
{
    if (ex.Error.TryGetCustomObjectsSchemas404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type CustomObjectsSchemas404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveASchemaRequest](src/Activecampaign/Requests/CustomObjects/RetrieveASchemaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CustomObjectsSchemasResponseWithSchema](src/Activecampaign/Models/CustomObjectsSchemasResponseWithSchema.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveASchemaError](src/Activecampaign/Errors/RetrieveASchemaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CustomObjectsSchemasResponseUpdateASchema&gt; UpdateASchema(UpdateASchemaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Make an update to a given schema.

To delete a schema field, reference the field delete endpoint: https://developers.activecampaign.com/reference/delete-a-field-1

Users are encouraged to leverage the `?showFields=all` query parameter when programmatically creating new schema fields, to ensure field id uniqueness. Fields that have been deleted will contain a `status: marked_for_deletion` attribute.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomObjects.UpdateASchema(new UpdateASchemaRequest
    {
        SchemaId = "some example string",
    });
    // TODO: Handle 'response' of type CustomObjectsSchemasResponseUpdateASchema
}
catch (ApiException<UpdateASchemaError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateASchemaRequest](src/Activecampaign/Requests/CustomObjects/UpdateASchemaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CustomObjectsSchemasResponseUpdateASchema](src/Activecampaign/Models/CustomObjectsSchemasResponseUpdateASchema.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[UpdateASchemaError](src/Activecampaign/Errors/UpdateASchemaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Deals

> Source: [Deals](src/Activecampaign/Api/Deals.cs)

<details>
<summary><code>Task&lt;DealCustomFieldDataBulkCreateResponse&gt; BulkCreateACustomDealFieldValue(BulkCreateACustomDealFieldValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.BulkCreateACustomDealFieldValue(new BulkCreateACustomDealFieldValueRequest());
    // TODO: Handle 'response' of type DealCustomFieldDataBulkCreateResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BulkCreateACustomDealFieldValueRequest](src/Activecampaign/Requests/Deals/BulkCreateACustomDealFieldValueRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealCustomFieldDataBulkCreateResponse](src/Activecampaign/Models/DealCustomFieldDataBulkCreateResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealCustomFieldDataBulkUpdateResponse&gt; BulkUpdateACustomFieldValue(BulkUpdateACustomFieldValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.BulkUpdateACustomFieldValue(new BulkUpdateACustomFieldValueRequest());
    // TODO: Handle 'response' of type DealCustomFieldDataBulkUpdateResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BulkUpdateACustomFieldValueRequest](src/Activecampaign/Requests/Deals/BulkUpdateACustomFieldValueRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealCustomFieldDataBulkUpdateResponse](src/Activecampaign/Models/DealCustomFieldDataBulkUpdateResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealsBulkUpdateResponse&gt; BulkUpdateDealOwners(BulkUpdateDealOwnersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an existing deal

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.BulkUpdateDealOwners(new BulkUpdateDealOwnersRequest
    {
        Body = new DealsBulkUpdateRequest
        {
            Deals = [
                new DealDealsBulkUpdateRequest { Id = "1", OwnerId = "1" },
                new DealDealsBulkUpdateRequest { Id = "2", OwnerId = "1" },
                new DealDealsBulkUpdateRequest { Id = "3", OwnerId = "1" },
            ],
        },
    });
    // TODO: Handle 'response' of type DealsBulkUpdateResponse
}
catch (ApiException<BulkUpdateDealOwnersError> ex)
{
    if (ex.Error.TryGetDealsBulkUpdate422ErrorBulkUpdateDealOwners(out var error))
    {
        // TODO: Handle 'error' of type DealsBulkUpdate422ErrorBulkUpdateDealOwners
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BulkUpdateDealOwnersRequest](src/Activecampaign/Requests/Deals/BulkUpdateDealOwnersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealsBulkUpdateResponse](src/Activecampaign/Models/DealsBulkUpdateResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[BulkUpdateDealOwnersError](src/Activecampaign/Errors/BulkUpdateDealOwnersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; CreateADealNew(CreateADealNewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new deal

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.CreateADealNew(new CreateADealNewRequest());
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<CreateADealNewError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateADealNewRequest](src/Activecampaign/Requests/Deals/CreateADealNewRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateADealNewError](src/Activecampaign/Errors/CreateADealNewError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealsNotesResponse&gt; CreateADealNote(CreateADealNoteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new note for a deal

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.CreateADealNote(new CreateADealNoteRequest
    {
        Id = "some example string",
        Body = new DealsNotesRequest { Note = new NoteActiveCampaignApiV3DealsApi { Note = "Note for the deal" } },
    });
    // TODO: Handle 'response' of type DealsNotesResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateADealNoteRequest](src/Activecampaign/Requests/Deals/CreateADealNoteRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealsNotesResponse](src/Activecampaign/Models/DealsNotesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealRolesResponseCreateADealRole&gt; CreateADealRole(CreateADealRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.CreateADealRole(new CreateADealRoleRequest());
    // TODO: Handle 'response' of type DealRolesResponseCreateADealRole
}
catch (ApiException<CreateADealRoleError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateADealRoleRequest](src/Activecampaign/Requests/Deals/CreateADealRoleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealRolesResponseCreateADealRole](src/Activecampaign/Models/DealRolesResponseCreateADealRole.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateADealRoleError](src/Activecampaign/Errors/CreateADealRoleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealStagesResponse&gt; CreateADealStage(CreateADealStageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new stage for a pipeline

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.CreateADealStage(new CreateADealStageRequest
    {
        Body = new DealStagesRequest
        {
            DealStage = new DealStageDealStagesRequest
            {
                Title = "Initial Contact",
                Group = "4",
                Order = 1,
                DealOrder = "next-action DESC",
                CardRegion1 = "title",
                CardRegion2 = "next-action",
                CardRegion3 = "show-avatar",
                CardRegion4 = "contact-fullname-orgname",
                CardRegion5 = "value",
                Color = "32B0FC",
                Width = 360,
            },
        },
    });
    // TODO: Handle 'response' of type DealStagesResponse
}
catch (ApiException<CreateADealStageError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateADealStageRequest](src/Activecampaign/Requests/Deals/CreateADealStageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealStagesResponse](src/Activecampaign/Models/DealStagesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateADealStageError](src/Activecampaign/Errors/CreateADealStageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealTasktypesResponse&gt; CreateADealTaskType(CreateADealTaskTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new task type

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.CreateADealTaskType(new CreateADealTaskTypeRequest());
    // TODO: Handle 'response' of type DealTasktypesResponse
}
catch (ApiException<CreateADealTaskTypeError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateADealTaskTypeRequest](src/Activecampaign/Requests/Deals/CreateADealTaskTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealTasktypesResponse](src/Activecampaign/Models/DealTasktypesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateADealTaskTypeError](src/Activecampaign/Errors/CreateADealTaskTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealGroupsResponse&gt; CreateAPipeline(CreateAPipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new pipeline

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.CreateAPipeline(new CreateAPipelineRequest
    {
        Body = new DealGroupsRequest
        {
            DealGroup = new DealGroup
            {
                Title = "Qualifications",
                Currency = "eur",
                Allgroups = 1,
                Allusers = 0,
                Autoassign = 1,
                Users = ["3", "4"],
            },
        },
    });
    // TODO: Handle 'response' of type DealGroupsResponse
}
catch (ApiException<CreateAPipelineError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAPipelineRequest](src/Activecampaign/Requests/Deals/CreateAPipelineRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealGroupsResponse](src/Activecampaign/Models/DealGroupsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateAPipelineError](src/Activecampaign/Errors/CreateAPipelineError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealCustomFieldMetaResponse&gt; CreateCustomDealFieldMeta(CreateCustomDealFieldMetaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.CreateCustomDealFieldMeta(new CreateCustomDealFieldMetaRequest());
    // TODO: Handle 'response' of type DealCustomFieldMetaResponse
}
catch (ApiException<CreateCustomDealFieldMetaError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCustomDealFieldMetaRequest](src/Activecampaign/Requests/Deals/CreateCustomDealFieldMetaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealCustomFieldMetaResponse](src/Activecampaign/Models/DealCustomFieldMetaResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateCustomDealFieldMetaError](src/Activecampaign/Errors/CreateCustomDealFieldMetaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealCustomFieldDataResponse&gt; CreateCustomDealFieldValue(CreateCustomDealFieldValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.CreateCustomDealFieldValue(new CreateCustomDealFieldValueRequest
    {
        Body = new DealCustomFieldDataRequest
        {
            DealCustomFieldDatum = new DealCustomFieldDatum
            {
                DealId = 2,
                CustomFieldId = 1,
                FieldValue = "test title",
            },
        },
    });
    // TODO: Handle 'response' of type DealCustomFieldDataResponse
}
catch (ApiException<CreateCustomDealFieldValueError> ex)
{
    if (ex.Error.TryGetDealCustomFieldDataResponseCreateCustomDealFieldValueOneOf(out var error))
    {
        // TODO: Handle 'error' of type DealCustomFieldDataResponseCreateCustomDealFieldValueOneOf
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCustomDealFieldValueRequest](src/Activecampaign/Requests/Deals/CreateCustomDealFieldValueRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealCustomFieldDataResponse](src/Activecampaign/Models/DealCustomFieldDataResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateCustomDealFieldValueError](src/Activecampaign/Errors/CreateCustomDealFieldValueError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; CreateTask(CreateTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new task

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.CreateTask(new CreateTaskRequest());
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<CreateTaskError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateTaskRequest](src/Activecampaign/Requests/Deals/CreateTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateTaskError](src/Activecampaign/Errors/CreateTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealCustomFieldDataResponseDeleteACustomDealFieldData&gt; DeleteACustomDealFieldData(DeleteACustomDealFieldDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.DeleteACustomDealFieldData(new DeleteACustomDealFieldDataRequest { Id = 1 });
    // TODO: Handle 'response' of type DealCustomFieldDataResponseDeleteACustomDealFieldData
}
catch (ApiException<DeleteACustomDealFieldDataError> ex)
{
    if (ex.Error.TryGetDealCustomFieldData404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type DealCustomFieldData404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteACustomDealFieldDataRequest](src/Activecampaign/Requests/Deals/DeleteACustomDealFieldDataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealCustomFieldDataResponseDeleteACustomDealFieldData](src/Activecampaign/Models/DealCustomFieldDataResponseDeleteACustomDealFieldData.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteACustomDealFieldDataError](src/Activecampaign/Errors/DeleteACustomDealFieldDataError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealCustomFieldMetaResponseDeleteACustomDealFieldMeta&gt; DeleteACustomDealFieldMeta(DeleteACustomDealFieldMetaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.DeleteACustomDealFieldMeta(new DeleteACustomDealFieldMetaRequest { Id = 1 });
    // TODO: Handle 'response' of type DealCustomFieldMetaResponseDeleteACustomDealFieldMeta
}
catch (ApiException<DeleteACustomDealFieldMetaError> ex)
{
    if (ex.Error.TryGetDealCustomFieldMeta404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type DealCustomFieldMeta404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteACustomDealFieldMetaRequest](src/Activecampaign/Requests/Deals/DeleteACustomDealFieldMetaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealCustomFieldMetaResponseDeleteACustomDealFieldMeta](src/Activecampaign/Models/DealCustomFieldMetaResponseDeleteACustomDealFieldMeta.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteACustomDealFieldMetaError](src/Activecampaign/Errors/DeleteACustomDealFieldMetaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; DeleteADeal(DeleteADealRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an existing deal

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.DeleteADeal(new DeleteADealRequest { Id = 1 });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<DeleteADealError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteADealRequest](src/Activecampaign/Requests/Deals/DeleteADealRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteADealError](src/Activecampaign/Errors/DeleteADealError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteADealRole(DeleteADealRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.DeleteADealRole(new DeleteADealRoleRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteADealRoleError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteADealRoleRequest](src/Activecampaign/Requests/Deals/DeleteADealRoleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteADealRoleError](src/Activecampaign/Errors/DeleteADealRoleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteADealStage(DeleteADealStageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an existing stage

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.DeleteADealStage(new DeleteADealStageRequest { Id = 1 });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteADealStageRequest](src/Activecampaign/Requests/Deals/DeleteADealStageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteADealTaskType(DeleteADealTaskTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an existing task type

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Deals.DeleteADealTaskType(new DeleteADealTaskTypeRequest { Id = 1 });
}
catch (ApiException<DeleteADealTaskTypeError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteADealTaskTypeRequest](src/Activecampaign/Requests/Deals/DeleteADealTaskTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteADealTaskTypeError](src/Activecampaign/Errors/DeleteADealTaskTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; DeleteAPipeline(DeleteAPipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an existing pipeline

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.DeleteAPipeline(new DeleteAPipelineRequest { Id = 1 });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAPipelineRequest](src/Activecampaign/Requests/Deals/DeleteAPipelineRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteTask(DeleteTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an existing task

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.DeleteTask(new DeleteTaskRequest { Id = 1 });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteTaskError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteTaskRequest](src/Activecampaign/Requests/Deals/DeleteTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteTaskError](src/Activecampaign/Errors/DeleteTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealTasksResponseGetTask&gt; GetTask(GetTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve an existing task

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.GetTask(new GetTaskRequest { Id = 1 });
    // TODO: Handle 'response' of type DealTasksResponseGetTask
}
catch (ApiException<GetTaskError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTaskRequest](src/Activecampaign/Requests/Deals/GetTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealTasksResponseGetTask](src/Activecampaign/Models/DealTasksResponseGetTask.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetTaskError](src/Activecampaign/Errors/GetTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealCustomFieldDataResponseListAllCustomFielddataFieldValues&gt; ListAllCustomFielddataFieldValues(ListAllCustomFielddataFieldValuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.ListAllCustomFielddataFieldValues(new ListAllCustomFielddataFieldValuesRequest());
    // TODO: Handle 'response' of type DealCustomFieldDataResponseListAllCustomFielddataFieldValues
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAllCustomFielddataFieldValuesRequest](src/Activecampaign/Requests/Deals/ListAllCustomFielddataFieldValuesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealCustomFieldDataResponseListAllCustomFielddataFieldValues](src/Activecampaign/Models/DealCustomFieldDataResponseListAllCustomFielddataFieldValues.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; ListAllDealActivities(ListAllDealActivitiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

View a recent activity for Deals. A specific deal's activity can also be viewed using /api/3/deals/[dealID]/dealActivities.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.ListAllDealActivities(new ListAllDealActivitiesRequest());
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<ListAllDealActivitiesError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAllDealActivitiesRequest](src/Activecampaign/Requests/Deals/ListAllDealActivitiesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[ListAllDealActivitiesError](src/Activecampaign/Errors/ListAllDealActivitiesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealRolesResponse&gt; ListAllDealRoles(ListAllDealRolesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.ListAllDealRoles(new ListAllDealRolesRequest());
    // TODO: Handle 'response' of type DealRolesResponse
}
catch (ApiException<ListAllDealRolesError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAllDealRolesRequest](src/Activecampaign/Requests/Deals/ListAllDealRolesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealRolesResponse](src/Activecampaign/Models/DealRolesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[ListAllDealRolesError](src/Activecampaign/Errors/ListAllDealRolesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealStagesResponseListAllDealStages&gt; ListAllDealStages(ListAllDealStagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve all existing stages

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.ListAllDealStages(new ListAllDealStagesRequest());
    // TODO: Handle 'response' of type DealStagesResponseListAllDealStages
}
catch (ApiException<ListAllDealStagesError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAllDealStagesRequest](src/Activecampaign/Requests/Deals/ListAllDealStagesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealStagesResponseListAllDealStages](src/Activecampaign/Models/DealStagesResponseListAllDealStages.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[ListAllDealStagesError](src/Activecampaign/Errors/ListAllDealStagesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealTasktypesResponseListAllDealTaskTypes&gt; ListAllDealTaskTypes(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve all existing task types

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.ListAllDealTaskTypes();
    // TODO: Handle 'response' of type DealTasktypesResponseListAllDealTaskTypes
}
catch (ApiException<ListAllDealTaskTypesError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealTasktypesResponseListAllDealTaskTypes](src/Activecampaign/Models/DealTasktypesResponseListAllDealTaskTypes.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[ListAllDealTaskTypesError](src/Activecampaign/Errors/ListAllDealTaskTypesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealsResponse&gt; ListAllDeals(ListAllDealsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve all existing deals

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.ListAllDeals(new ListAllDealsRequest());
    // TODO: Handle 'response' of type DealsResponse
}
catch (ApiException<ListAllDealsError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAllDealsRequest](src/Activecampaign/Requests/Deals/ListAllDealsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealsResponse](src/Activecampaign/Models/DealsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[ListAllDealsError](src/Activecampaign/Errors/ListAllDealsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealGroupsResponseListAllPipelines&gt; ListAllPipelines(ListAllPipelinesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve all existing pipelines

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.ListAllPipelines(new ListAllPipelinesRequest());
    // TODO: Handle 'response' of type DealGroupsResponseListAllPipelines
}
catch (ApiException<ListAllPipelinesError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAllPipelinesRequest](src/Activecampaign/Requests/Deals/ListAllPipelinesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealGroupsResponseListAllPipelines](src/Activecampaign/Models/DealGroupsResponseListAllPipelines.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[ListAllPipelinesError](src/Activecampaign/Errors/ListAllPipelinesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealTasksResponse&gt; ListAllTasks(ListAllTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a list of existing tasks

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.ListAllTasks(new ListAllTasksRequest());
    // TODO: Handle 'response' of type DealTasksResponse
}
catch (ApiException<ListAllTasksError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAllTasksRequest](src/Activecampaign/Requests/Deals/ListAllTasksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealTasksResponse](src/Activecampaign/Models/DealTasksResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[ListAllTasksError](src/Activecampaign/Errors/ListAllTasksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealTasktypesDealTasksResponse&gt; MoveDealTasksToAnotherDealTaskType(MoveDealTasksToAnotherDealTaskTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Move tasks to a different task type

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.MoveDealTasksToAnotherDealTaskType(new MoveDealTasksToAnotherDealTaskTypeRequest
    {
        Id = 1,
        Body = new DealTasktypesDealTasksRequest
        {
            DealTask = new DealTaskDealTasktypesDealTasksRequest { DealTasktype = "2" },
        },
    });
    // TODO: Handle 'response' of type DealTasktypesDealTasksResponse
}
catch (ApiException<MoveDealTasksToAnotherDealTaskTypeError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MoveDealTasksToAnotherDealTaskTypeRequest](src/Activecampaign/Requests/Deals/MoveDealTasksToAnotherDealTaskTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealTasktypesDealTasksResponse](src/Activecampaign/Models/DealTasktypesDealTasksResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[MoveDealTasksToAnotherDealTaskTypeError](src/Activecampaign/Errors/MoveDealTasksToAnotherDealTaskTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealStagesDealsResponse&gt; MoveDealsToAnotherDealStage(MoveDealsToAnotherDealStageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Move all deals in one stage to another stage

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.MoveDealsToAnotherDealStage(new MoveDealsToAnotherDealStageRequest
    {
        Id = 1,
        Body = new DealStagesDealsRequest { Deal = new DealDealStagesDealsRequest { Stage = "3" } },
    });
    // TODO: Handle 'response' of type DealStagesDealsResponse
}
catch (ApiException<MoveDealsToAnotherDealStageError> ex)
{
    if (ex.Error.TryGetDealStagesDeals422ErrorMoveDealsToAnotherDealStage(out var error))
    {
        // TODO: Handle 'error' of type DealStagesDeals422ErrorMoveDealsToAnotherDealStage
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MoveDealsToAnotherDealStageRequest](src/Activecampaign/Requests/Deals/MoveDealsToAnotherDealStageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealStagesDealsResponse](src/Activecampaign/Models/DealStagesDealsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[MoveDealsToAnotherDealStageError](src/Activecampaign/Errors/MoveDealsToAnotherDealStageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealCustomFieldMetaResponse&gt; RetrieveACustomDealFieldMeta(RetrieveACustomDealFieldMetaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.RetrieveACustomDealFieldMeta(new RetrieveACustomDealFieldMetaRequest { Id = 1 });
    // TODO: Handle 'response' of type DealCustomFieldMetaResponse
}
catch (ApiException<RetrieveACustomDealFieldMetaError> ex)
{
    if (ex.Error.TryGetDealCustomFieldMeta404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type DealCustomFieldMeta404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveACustomDealFieldMetaRequest](src/Activecampaign/Requests/Deals/RetrieveACustomDealFieldMetaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealCustomFieldMetaResponse](src/Activecampaign/Models/DealCustomFieldMetaResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveACustomDealFieldMetaError](src/Activecampaign/Errors/RetrieveACustomDealFieldMetaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealCustomFieldDataResponse&gt; RetrieveACustomDealFieldValue(RetrieveACustomDealFieldValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.RetrieveACustomDealFieldValue(new RetrieveACustomDealFieldValueRequest
    {
        Id = 1,
    });
    // TODO: Handle 'response' of type DealCustomFieldDataResponse
}
catch (ApiException<RetrieveACustomDealFieldValueError> ex)
{
    if (ex.Error.TryGetDealCustomFieldData404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type DealCustomFieldData404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveACustomDealFieldValueRequest](src/Activecampaign/Requests/Deals/RetrieveACustomDealFieldValueRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealCustomFieldDataResponse](src/Activecampaign/Models/DealCustomFieldDataResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveACustomDealFieldValueError](src/Activecampaign/Errors/RetrieveACustomDealFieldValueError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealsResponseRetrieveADeal&gt; RetrieveADeal(RetrieveADealRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve an existing deal

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.RetrieveADeal(new RetrieveADealRequest { Id = 1 });
    // TODO: Handle 'response' of type DealsResponseRetrieveADeal
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveADealRequest](src/Activecampaign/Requests/Deals/RetrieveADealRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealsResponseRetrieveADeal](src/Activecampaign/Models/DealsResponseRetrieveADeal.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealStagesResponseRetrieveADealStage&gt; RetrieveADealStage(RetrieveADealStageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve an existing stage

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.RetrieveADealStage(new RetrieveADealStageRequest { Id = 1 });
    // TODO: Handle 'response' of type DealStagesResponseRetrieveADealStage
}
catch (ApiException<RetrieveADealStageError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveADealStageRequest](src/Activecampaign/Requests/Deals/RetrieveADealStageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealStagesResponseRetrieveADealStage](src/Activecampaign/Models/DealStagesResponseRetrieveADealStage.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveADealStageError](src/Activecampaign/Errors/RetrieveADealStageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealTasktypesResponse&gt; RetrieveADealTaskType(RetrieveADealTaskTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve an existing task type

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.RetrieveADealTaskType(new RetrieveADealTaskTypeRequest { Id = 1 });
    // TODO: Handle 'response' of type DealTasktypesResponse
}
catch (ApiException<RetrieveADealTaskTypeError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveADealTaskTypeRequest](src/Activecampaign/Requests/Deals/RetrieveADealTaskTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealTasktypesResponse](src/Activecampaign/Models/DealTasktypesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveADealTaskTypeError](src/Activecampaign/Errors/RetrieveADealTaskTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealGroupsResponseRetrieveAPipeline&gt; RetrieveAPipeline(RetrieveAPipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve an existing pipeline

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.RetrieveAPipeline(new RetrieveAPipelineRequest { Id = "some example string" });
    // TODO: Handle 'response' of type DealGroupsResponseRetrieveAPipeline
}
catch (ApiException<RetrieveAPipelineError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveAPipelineRequest](src/Activecampaign/Requests/Deals/RetrieveAPipelineRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealGroupsResponseRetrieveAPipeline](src/Activecampaign/Models/DealGroupsResponseRetrieveAPipeline.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveAPipelineError](src/Activecampaign/Errors/RetrieveAPipelineError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealCustomFieldMetaResponseRetrieveAllCustomDealFieldMeta&gt; RetrieveAllCustomDealFieldMeta(RetrieveAllCustomDealFieldMetaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.RetrieveAllCustomDealFieldMeta(new RetrieveAllCustomDealFieldMetaRequest());
    // TODO: Handle 'response' of type DealCustomFieldMetaResponseRetrieveAllCustomDealFieldMeta
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveAllCustomDealFieldMetaRequest](src/Activecampaign/Requests/Deals/RetrieveAllCustomDealFieldMetaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealCustomFieldMetaResponseRetrieveAllCustomDealFieldMeta](src/Activecampaign/Models/DealCustomFieldMetaResponseRetrieveAllCustomDealFieldMeta.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealGroupGetInaccessibleDealGroupsResponse&gt; RetrieveInaccessiblePipelinesByUser(RetrieveInaccessiblePipelinesByUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve pipelines that given user doesn't have access to

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.RetrieveInaccessiblePipelinesByUser(new RetrieveInaccessiblePipelinesByUserRequest
    {
        DealIds = [1],
        UserId = 1,
    });
    // TODO: Handle 'response' of type DealGroupGetInaccessibleDealGroupsResponse
}
catch (ApiException<RetrieveInaccessiblePipelinesByUserError> ex)
{
    if (ex.Error.TryGetDealGroupGetInaccessibleDealGroups422ErrorRetrieveInaccessiblePipelinesByUser(out var error))
    {
        // TODO: Handle 'error' of type DealGroupGetInaccessibleDealGroups422ErrorRetrieveInaccessiblePipelinesByUser
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveInaccessiblePipelinesByUserRequest](src/Activecampaign/Requests/Deals/RetrieveInaccessiblePipelinesByUserRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealGroupGetInaccessibleDealGroupsResponse](src/Activecampaign/Models/DealGroupGetInaccessibleDealGroupsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveInaccessiblePipelinesByUserError](src/Activecampaign/Errors/RetrieveInaccessiblePipelinesByUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealCustomFieldMetaResponse&gt; UpdateACustomDealFieldMeta(UpdateACustomDealFieldMetaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.UpdateACustomDealFieldMeta(new UpdateACustomDealFieldMetaRequest { Id = 1 });
    // TODO: Handle 'response' of type DealCustomFieldMetaResponse
}
catch (ApiException<UpdateACustomDealFieldMetaError> ex)
{
    if (ex.Error.TryGetDealCustomFieldMeta404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type DealCustomFieldMeta404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateACustomDealFieldMetaRequest](src/Activecampaign/Requests/Deals/UpdateACustomDealFieldMetaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealCustomFieldMetaResponse](src/Activecampaign/Models/DealCustomFieldMetaResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[UpdateACustomDealFieldMetaError](src/Activecampaign/Errors/UpdateACustomDealFieldMetaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealCustomFieldDataResponse&gt; UpdateACustomDealFieldValue(UpdateACustomDealFieldValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.UpdateACustomDealFieldValue(new UpdateACustomDealFieldValueRequest
    {
        Id = 1,
        Body = new DealCustomFieldDataRequestUpdateACustomDealFieldValue
        {
            DealCustomFieldDatum = new DealCustomFieldDatumDealCustomFieldDataRequest { FieldValue = "New title" },
        },
    });
    // TODO: Handle 'response' of type DealCustomFieldDataResponse
}
catch (ApiException<UpdateACustomDealFieldValueError> ex)
{
    if (ex.Error.TryGetDealCustomFieldData404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type DealCustomFieldData404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateACustomDealFieldValueRequest](src/Activecampaign/Requests/Deals/UpdateACustomDealFieldValueRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealCustomFieldDataResponse](src/Activecampaign/Models/DealCustomFieldDataResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[UpdateACustomDealFieldValueError](src/Activecampaign/Errors/UpdateACustomDealFieldValueError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; UpdateADealNew(UpdateADealNewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an existing deal

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.UpdateADealNew(new UpdateADealNewRequest { Id = 1 });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<UpdateADealNewError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateADealNewRequest](src/Activecampaign/Requests/Deals/UpdateADealNewRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[UpdateADealNewError](src/Activecampaign/Errors/UpdateADealNewError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealsNotesResponseUpdateADealNote&gt; UpdateADealNote(UpdateADealNoteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an existing note for a deal

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.UpdateADealNote(new UpdateADealNoteRequest
    {
        Id = "some example string",
        NoteId = "some example string",
        Body = new DealsNotesRequestUpdateADealNote
        {
            Note = new NoteDealsNotesRequest { Note = "Update with more info" },
        },
    });
    // TODO: Handle 'response' of type DealsNotesResponseUpdateADealNote
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateADealNoteRequest](src/Activecampaign/Requests/Deals/UpdateADealNoteRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealsNotesResponseUpdateADealNote](src/Activecampaign/Models/DealsNotesResponseUpdateADealNote.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealStagesResponse&gt; UpdateADealStage(UpdateADealStageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an existing stage

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.UpdateADealStage(new UpdateADealStageRequest
    {
        Id = 1,
        Body = new DealStagesRequestUpdateADealStage
        {
            DealStage = new DealStageDealStagesRequestUpdateADealStage
            {
                Title = "Qualifications - Low",
                Group = "4",
                Order = 1,
                DealOrder = "title ASC",
                CardRegion1 = "contact-orgname",
                CardRegion2 = "next-action",
                CardRegion3 = "hide-avatar",
                CardRegion4 = "contact-fullname-orgname",
                CardRegion5 = "value",
                Color = "696969",
                Width = 270,
            },
        },
    });
    // TODO: Handle 'response' of type DealStagesResponse
}
catch (ApiException<UpdateADealStageError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateADealStageRequest](src/Activecampaign/Requests/Deals/UpdateADealStageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealStagesResponse](src/Activecampaign/Models/DealStagesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[UpdateADealStageError](src/Activecampaign/Errors/UpdateADealStageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealTasktypesResponse&gt; UpdateADealTaskType(UpdateADealTaskTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an existing task type

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.UpdateADealTaskType(new UpdateADealTaskTypeRequest { Id = 1 });
    // TODO: Handle 'response' of type DealTasktypesResponse
}
catch (ApiException<UpdateADealTaskTypeError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateADealTaskTypeRequest](src/Activecampaign/Requests/Deals/UpdateADealTaskTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealTasktypesResponse](src/Activecampaign/Models/DealTasktypesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[UpdateADealTaskTypeError](src/Activecampaign/Errors/UpdateADealTaskTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DealGroupsResponseUpdateAPipeline&gt; UpdateAPipeline(UpdateAPipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an existing pipeline

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.UpdateAPipeline(new UpdateAPipelineRequest
    {
        Id = 1,
        Body = new DealGroupsRequestUpdateAPipeline
        {
            DealGroup = new DealGroupDealGroupsRequest
            {
                Title = "Qualifications",
                Currency = "eur",
                Allgroups = 1,
                Allusers = 0,
                Autoassign = 1,
                Users = ["3"],
                Groups = [],
            },
        },
    });
    // TODO: Handle 'response' of type DealGroupsResponseUpdateAPipeline
}
catch (ApiException<UpdateAPipelineError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAPipelineRequest](src/Activecampaign/Requests/Deals/UpdateAPipelineRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DealGroupsResponseUpdateAPipeline](src/Activecampaign/Models/DealGroupsResponseUpdateAPipeline.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[UpdateAPipelineError](src/Activecampaign/Errors/UpdateAPipelineError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; UpdateTask(UpdateTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an existing task

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Deals.UpdateTask(new UpdateTaskRequest { Id = 1 });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<UpdateTaskError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateTaskRequest](src/Activecampaign/Requests/Deals/UpdateTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[UpdateTaskError](src/Activecampaign/Errors/UpdateTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Ecommerce

> Source: [Ecommerce](src/Activecampaign/Api/Ecommerce.cs)

<details>
<summary><code>Task&lt;EcomCustomersResponse&gt; CreateCustomer(CreateCustomerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new e-commerce customer resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ecommerce.CreateCustomer(new CreateCustomerRequest
    {
        Body = new EcomCustomersRequest
        {
            EcomCustomer = new EcomCustomer
            {
                Connectionid = "1",
                Externalid = "56789",
                Email = "alice@example.com",
                AcceptsMarketing = "1",
            },
        },
    });
    // TODO: Handle 'response' of type EcomCustomersResponse
}
catch (ApiException<CreateCustomerError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCustomerRequest](src/Activecampaign/Requests/Ecommerce/CreateCustomerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EcomCustomersResponse](src/Activecampaign/Models/EcomCustomersResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateCustomerError](src/Activecampaign/Errors/CreateCustomerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EcomOrdersResponse&gt; CreateOrder(CreateOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new e-commerce order resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ecommerce.CreateOrder(new CreateOrderRequest());
    // TODO: Handle 'response' of type EcomOrdersResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateOrderRequest](src/Activecampaign/Requests/Ecommerce/CreateOrderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EcomOrdersResponse](src/Activecampaign/Models/EcomOrdersResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteCustomer(DeleteCustomerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an existing e-commerce customer resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ecommerce.DeleteCustomer(new DeleteCustomerRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteCustomerError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCustomerRequest](src/Activecampaign/Requests/Ecommerce/DeleteCustomerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteCustomerError](src/Activecampaign/Errors/DeleteCustomerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteOrder(DeleteOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an existing e-commerce order resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ecommerce.DeleteOrder(new DeleteOrderRequest { EcomOrderId = 1 });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteOrderRequest](src/Activecampaign/Requests/Ecommerce/DeleteOrderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EcomCustomersResponseGetCustomer&gt; GetCustomer(GetCustomerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve an existing e-commerce customer resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ecommerce.GetCustomer(new GetCustomerRequest { Id = "some example string" });
    // TODO: Handle 'response' of type EcomCustomersResponseGetCustomer
}
catch (ApiException<GetCustomerError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCustomerRequest](src/Activecampaign/Requests/Ecommerce/GetCustomerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EcomCustomersResponseGetCustomer](src/Activecampaign/Models/EcomCustomersResponseGetCustomer.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetCustomerError](src/Activecampaign/Errors/GetCustomerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EcomOrdersResponseGetOrder&gt; GetOrder(GetOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve an existing e-commerce order resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ecommerce.GetOrder(new GetOrderRequest { EcomOrderId = 1 });
    // TODO: Handle 'response' of type EcomOrdersResponseGetOrder
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetOrderRequest](src/Activecampaign/Requests/Ecommerce/GetOrderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EcomOrdersResponseGetOrder](src/Activecampaign/Models/EcomOrdersResponseGetOrder.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EcomCustomersResponseListAllCustomers&gt; ListAllCustomers(ListAllCustomersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all e-commerce customer resources.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ecommerce.ListAllCustomers(new ListAllCustomersRequest());
    // TODO: Handle 'response' of type EcomCustomersResponseListAllCustomers
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAllCustomersRequest](src/Activecampaign/Requests/Ecommerce/ListAllCustomersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EcomCustomersResponseListAllCustomers](src/Activecampaign/Models/EcomCustomersResponseListAllCustomers.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; ListAllOrders(ListAllOrdersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all existing e-commerce order resources.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ecommerce.ListAllOrders(new ListAllOrdersRequest());
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<ListAllOrdersError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAllOrdersRequest](src/Activecampaign/Requests/Ecommerce/ListAllOrdersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[ListAllOrdersError](src/Activecampaign/Errors/ListAllOrdersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EcomOrderProductsResponse&gt; ListEcomorderproducts(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ecommerce.ListEcomorderproducts();
    // TODO: Handle 'response' of type EcomOrderProductsResponse
}
catch (ApiException<ListEcomorderproductsError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EcomOrderProductsResponse](src/Activecampaign/Models/EcomOrderProductsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[ListEcomorderproductsError](src/Activecampaign/Errors/ListEcomorderproductsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EcomOrdersOrderProductsResponse&gt; ListProductsForOrder(ListProductsForOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ecommerce.ListProductsForOrder(new ListProductsForOrderRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type EcomOrdersOrderProductsResponse
}
catch (ApiException<ListProductsForOrderError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListProductsForOrderRequest](src/Activecampaign/Requests/Ecommerce/ListProductsForOrderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EcomOrdersOrderProductsResponse](src/Activecampaign/Models/EcomOrdersOrderProductsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[ListProductsForOrderError](src/Activecampaign/Errors/ListProductsForOrderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EcomOrderProductsResponseRetrieveAnEcomorderproduct&gt; RetrieveAnEcomorderproduct(RetrieveAnEcomorderproductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ecommerce.RetrieveAnEcomorderproduct(new RetrieveAnEcomorderproductRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type EcomOrderProductsResponseRetrieveAnEcomorderproduct
}
catch (ApiException<RetrieveAnEcomorderproductError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveAnEcomorderproductRequest](src/Activecampaign/Requests/Ecommerce/RetrieveAnEcomorderproductRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EcomOrderProductsResponseRetrieveAnEcomorderproduct](src/Activecampaign/Models/EcomOrderProductsResponseRetrieveAnEcomorderproduct.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveAnEcomorderproductError](src/Activecampaign/Errors/RetrieveAnEcomorderproductError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EcomCustomersResponseUpdateCustomer&gt; UpdateCustomer(UpdateCustomerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an existing e-commerce customer resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ecommerce.UpdateCustomer(new UpdateCustomerRequest
    {
        Id = "some example string",
        Body = new EcomCustomersRequestUpdateCustomer
        {
            EcomCustomer = new EcomCustomerEcomCustomersRequest { Externalid = "98765" },
        },
    });
    // TODO: Handle 'response' of type EcomCustomersResponseUpdateCustomer
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCustomerRequest](src/Activecampaign/Requests/Ecommerce/UpdateCustomerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EcomCustomersResponseUpdateCustomer](src/Activecampaign/Models/EcomCustomersResponseUpdateCustomer.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EcomOrdersResponseUpdateOrder&gt; UpdateOrder(UpdateOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an existing ecommerce order/cart resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ecommerce.UpdateOrder(new UpdateOrderRequest { Id = "some example string" });
    // TODO: Handle 'response' of type EcomOrdersResponseUpdateOrder
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateOrderRequest](src/Activecampaign/Requests/Ecommerce/UpdateOrderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EcomOrdersResponseUpdateOrder](src/Activecampaign/Models/EcomOrdersResponseUpdateOrder.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Event

> Source: [Event](src/Activecampaign/Api/Event.cs)

<details>
<summary><code>Task&lt;EventResponse&gt; TrackEvent(TrackEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Track an event using event tracking. Event Tracking must be toggled on in your ActiveCampaign account on "Website" -> "Site Tracking" (scroll down to Event tracking) in order for this call to work.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Event.TrackEvent(new TrackEventRequest());
    // TODO: Handle 'response' of type EventResponse
}
catch (ApiException<TrackEventError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TrackEventRequest](src/Activecampaign/Requests/Event/TrackEventRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EventResponse](src/Activecampaign/Models/EventResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[TrackEventError](src/Activecampaign/Errors/TrackEventError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## EventTrackingApi

> Source: [EventTrackingApi](src/Activecampaign/Api/EventTrackingApi.cs)

<details>
<summary><code>Task&lt;EventTrackingEventsResponse&gt; CreateANewEventNameOnly(CreateANewEventNameOnlyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new event tracking event (name only)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EventTrackingApi.CreateANewEventNameOnly(new CreateANewEventNameOnlyRequest
    {
        Body = new EventTrackingEventsRequest
        {
            EventTrackingEvent = new EventTrackingEvent { Name = "my new fab event" },
        },
    });
    // TODO: Handle 'response' of type EventTrackingEventsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateANewEventNameOnlyRequest](src/Activecampaign/Requests/EventTrackingApi/CreateANewEventNameOnlyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EventTrackingEventsResponse](src/Activecampaign/Models/EventTrackingEventsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; EnableDisableEventTracking(EnableDisableEventTrackingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enable or disable event tracking

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EventTrackingApi.EnableDisableEventTracking(new EnableDisableEventTrackingRequest
    {
        Body = new EventTrackingRequest { EventTracking = new EventTracking { Enabled = true } },
    });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<EnableDisableEventTrackingError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EnableDisableEventTrackingRequest](src/Activecampaign/Requests/EventTrackingApi/EnableDisableEventTrackingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[EnableDisableEventTrackingError](src/Activecampaign/Errors/EnableDisableEventTrackingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; ListAllEventTypes(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the names of tracked events

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EventTrackingApi.ListAllEventTypes();
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<ListAllEventTypesError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[ListAllEventTypesError](src/Activecampaign/Errors/ListAllEventTypesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; RemoveEventNameOnly(RemoveEventNameOnlyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove an existing event tracking event (name only)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EventTrackingApi.RemoveEventNameOnly(new RemoveEventNameOnlyRequest
    {
        EventName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RemoveEventNameOnlyError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveEventNameOnlyRequest](src/Activecampaign/Requests/EventTrackingApi/RemoveEventNameOnlyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RemoveEventNameOnlyError](src/Activecampaign/Errors/RemoveEventNameOnlyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; RetrieveEventTrackingStatus(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get event tracking status (enabled or disabled)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EventTrackingApi.RetrieveEventTrackingStatus();
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Failures

> Source: [Failures](src/Activecampaign/Api/Failures.cs)

<details>
<summary><code>Task&lt;FailureDetailsResponse&gt; GetBroadcastFailures(GetBroadcastFailuresRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns grouping and counts of failures for the broadcast

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Failures.GetBroadcastFailures(new GetBroadcastFailuresRequest { BroadcastId = 1 });
    // TODO: Handle 'response' of type FailureDetailsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBroadcastFailuresRequest](src/Activecampaign/Requests/Failures/GetBroadcastFailuresRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FailureDetailsResponse](src/Activecampaign/Models/FailureDetailsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Fields

> Source: [Fields](src/Activecampaign/Api/Fields.cs)

<details>
<summary><code>Task&lt;FieldsResponse&gt; CreateAContactCustomField(CreateAContactCustomFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Fields.CreateAContactCustomField(new CreateAContactCustomFieldRequest());
    // TODO: Handle 'response' of type FieldsResponse
}
catch (ApiException<CreateAContactCustomFieldError> ex)
{
    if (ex.Error.TryGetFields403ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Fields403ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAContactCustomFieldRequest](src/Activecampaign/Requests/Fields/CreateAContactCustomFieldRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FieldsResponse](src/Activecampaign/Models/FieldsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateAContactCustomFieldError](src/Activecampaign/Errors/CreateAContactCustomFieldError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FieldRelsResponse&gt; CreateACustomFieldRelationshipToLists(CreateACustomFieldRelationshipToListsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Fields.CreateACustomFieldRelationshipToLists(
        new CreateACustomFieldRelationshipToListsRequest
        {
            Body = new FieldRelsRequest { FieldRel = new FieldRelFieldRelsRequest { Field = 8, Relid = 2 } },
        });
    // TODO: Handle 'response' of type FieldRelsResponse
}
catch (ApiException<CreateACustomFieldRelationshipToListsError> ex)
{
    if (ex.Error.TryGetFieldRels403ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type FieldRels403ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateACustomFieldRelationshipToListsRequest](src/Activecampaign/Requests/Fields/CreateACustomFieldRelationshipToListsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FieldRelsResponse](src/Activecampaign/Models/FieldRelsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateACustomFieldRelationshipToListsError](src/Activecampaign/Errors/CreateACustomFieldRelationshipToListsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FieldOptionBulkResponse&gt; CreateCustomFieldOptions(CreateCustomFieldOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Fields.CreateCustomFieldOptions(new CreateCustomFieldOptionsRequest());
    // TODO: Handle 'response' of type FieldOptionBulkResponse
}
catch (ApiException<CreateCustomFieldOptionsError> ex)
{
    if (ex.Error.TryGetFieldOptionBulk422ErrorCreateCustomFieldOptions(out var error))
    {
        // TODO: Handle 'error' of type FieldOptionBulk422ErrorCreateCustomFieldOptions
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCustomFieldOptionsRequest](src/Activecampaign/Requests/Fields/CreateCustomFieldOptionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FieldOptionBulkResponse](src/Activecampaign/Models/FieldOptionBulkResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateCustomFieldOptionsError](src/Activecampaign/Errors/CreateCustomFieldOptionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FieldValuesResponse&gt; CreateFieldvalue(CreateFieldvalueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Fields.CreateFieldvalue(new CreateFieldvalueRequest
    {
        Body = new FieldValuesRequest
        {
            FieldValue = new FieldValueActiveCampaignApiV3FieldsApi { Contact = "2", Field = "3", Value = "Blue" },
            UseDefaults = true,
        },
    });
    // TODO: Handle 'response' of type FieldValuesResponse
}
catch (ApiException<CreateFieldvalueError> ex)
{
    if (ex.Error.TryGetFieldValues403ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type FieldValues403ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateFieldvalueRequest](src/Activecampaign/Requests/Fields/CreateFieldvalueRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FieldValuesResponse](src/Activecampaign/Models/FieldValuesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateFieldvalueError](src/Activecampaign/Errors/CreateFieldvalueError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteACustomFieldRelationshipToLists(DeleteACustomFieldRelationshipToListsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Fields.DeleteACustomFieldRelationshipToLists(
        new DeleteACustomFieldRelationshipToListsRequest { FieldRelId = 1 });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteACustomFieldRelationshipToListsError> ex)
{
    if (ex.Error.TryGetFieldRels403ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type FieldRels403ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteACustomFieldRelationshipToListsRequest](src/Activecampaign/Requests/Fields/DeleteACustomFieldRelationshipToListsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteACustomFieldRelationshipToListsError](src/Activecampaign/Errors/DeleteACustomFieldRelationshipToListsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAField(DeleteAFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Fields.DeleteAField(new DeleteAFieldRequest { Id = 1 });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAFieldError> ex)
{
    if (ex.Error.TryGetFields404ErrorDeleteAField(out var error))
    {
        // TODO: Handle 'error' of type Fields404ErrorDeleteAField
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAFieldRequest](src/Activecampaign/Requests/Fields/DeleteAFieldRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteAFieldError](src/Activecampaign/Errors/DeleteAFieldError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAFieldvalue1(DeleteAFieldvalue1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Fields.DeleteAFieldvalue1(new DeleteAFieldvalue1Request { Id = 1 });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAFieldvalue1Error> ex)
{
    if (ex.Error.TryGetFieldValues403ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type FieldValues403ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAFieldvalue1Request](src/Activecampaign/Requests/Fields/DeleteAFieldvalue1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteAFieldvalue1Error](src/Activecampaign/Errors/DeleteAFieldvalue1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FieldValuesResponseListAllCustomFieldValues&gt; ListAllCustomFieldValues(ListAllCustomFieldValuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Fields.ListAllCustomFieldValues(new ListAllCustomFieldValuesRequest());
    // TODO: Handle 'response' of type FieldValuesResponseListAllCustomFieldValues
}
catch (ApiException<ListAllCustomFieldValuesError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAllCustomFieldValuesRequest](src/Activecampaign/Requests/Fields/ListAllCustomFieldValuesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FieldValuesResponseListAllCustomFieldValues](src/Activecampaign/Models/FieldValuesResponseListAllCustomFieldValues.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[ListAllCustomFieldValuesError](src/Activecampaign/Errors/ListAllCustomFieldValuesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FieldsResponseRetrieveACustomFieldContact&gt; RetrieveACustomFieldContact(RetrieveACustomFieldContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Fields.RetrieveACustomFieldContact(new RetrieveACustomFieldContactRequest { Id = 1 });
    // TODO: Handle 'response' of type FieldsResponseRetrieveACustomFieldContact
}
catch (ApiException<RetrieveACustomFieldContactError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveACustomFieldContactRequest](src/Activecampaign/Requests/Fields/RetrieveACustomFieldContactRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FieldsResponseRetrieveACustomFieldContact](src/Activecampaign/Models/FieldsResponseRetrieveACustomFieldContact.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveACustomFieldContactError](src/Activecampaign/Errors/RetrieveACustomFieldContactError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FieldValuesResponseRetrieveAFieldvalues&gt; RetrieveAFieldvalues(RetrieveAFieldvaluesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Fields.RetrieveAFieldvalues(new RetrieveAFieldvaluesRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type FieldValuesResponseRetrieveAFieldvalues
}
catch (ApiException<RetrieveAFieldvaluesError> ex)
{
    if (ex.Error.TryGetFieldValues403ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type FieldValues403ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveAFieldvaluesRequest](src/Activecampaign/Requests/Fields/RetrieveAFieldvaluesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FieldValuesResponseRetrieveAFieldvalues](src/Activecampaign/Models/FieldValuesResponseRetrieveAFieldvalues.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveAFieldvaluesError](src/Activecampaign/Errors/RetrieveAFieldvaluesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FieldsResponse&gt; RetrieveFields(RetrieveFieldsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Fields.RetrieveFields(new RetrieveFieldsRequest());
    // TODO: Handle 'response' of type FieldsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveFieldsRequest](src/Activecampaign/Requests/Fields/RetrieveFieldsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FieldsResponse](src/Activecampaign/Models/FieldsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FieldValuesResponseUpdateACustomFieldValueForContact&gt; UpdateACustomFieldValueForContact(UpdateACustomFieldValueForContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Fields.UpdateACustomFieldValueForContact(new UpdateACustomFieldValueForContactRequest
    {
        Id = "some example string",
        Body = new FieldValuesRequestUpdateACustomFieldValueForContact
        {
            FieldValue = new FieldValueFieldValuesRequest { Contact = "4", Field = "24", Value = "Blue" },
            UseDefaults = true,
        },
    });
    // TODO: Handle 'response' of type FieldValuesResponseUpdateACustomFieldValueForContact
}
catch (ApiException<UpdateACustomFieldValueForContactError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateACustomFieldValueForContactRequest](src/Activecampaign/Requests/Fields/UpdateACustomFieldValueForContactRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FieldValuesResponseUpdateACustomFieldValueForContact](src/Activecampaign/Models/FieldValuesResponseUpdateACustomFieldValueForContact.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[UpdateACustomFieldValueForContactError](src/Activecampaign/Errors/UpdateACustomFieldValueForContactError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FieldsResponseUpdateAField&gt; UpdateAField(UpdateAFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Fields.UpdateAField(new UpdateAFieldRequest { Id = 1 });
    // TODO: Handle 'response' of type FieldsResponseUpdateAField
}
catch (ApiException<UpdateAFieldError> ex)
{
    if (ex.Error.TryGetFields403ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Fields403ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAFieldRequest](src/Activecampaign/Requests/Fields/UpdateAFieldRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FieldsResponseUpdateAField](src/Activecampaign/Models/FieldsResponseUpdateAField.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[UpdateAFieldError](src/Activecampaign/Errors/UpdateAFieldError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Files

> Source: [Files](src/Activecampaign/Api/Files.cs)

<details>
<summary><code>Task&lt;QuotaStatusResponse&gt; GetFilesQuotaStatus(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Files.GetFilesQuotaStatus();
    // TODO: Handle 'response' of type QuotaStatusResponse
}
catch (ApiException<GetFilesQuotaStatusError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[QuotaStatusResponse](src/Activecampaign/Models/QuotaStatusResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetFilesQuotaStatusError](src/Activecampaign/Errors/GetFilesQuotaStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Flows

> Source: [Flows](src/Activecampaign/Api/Flows.cs)

<details>
<summary><code>Task&lt;FlowExecutionEdit&gt; CreateAFlowExecution(CreateAFlowExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a Flow Execution of a Flow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.CreateAFlowExecution(new CreateAFlowExecutionRequest
    {
        Id = Guid.Parse("a3ff7ee5-0c11-49e2-a0d6-7e316626f7b1"),
        ExecuteFor = FlowExecutionCreateRequestExecuteForEnum.List,
        ContactList = [new PatchedContactEdit()],
    });
    // TODO: Handle 'response' of type FlowExecutionEdit
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAFlowExecutionRequest](src/Activecampaign/Requests/Flows/CreateAFlowExecutionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FlowExecutionEdit](src/Activecampaign/Models/FlowExecutionEdit.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FlowExecutionReadDetail&gt; GetFlowExecution(GetFlowExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Flow Execution by Id.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.GetFlowExecution(new GetFlowExecutionRequest
    {
        Id = Guid.Parse("a3ff7ee5-0c11-49e2-a0d6-7e316626f7b1"),
    });
    // TODO: Handle 'response' of type FlowExecutionReadDetail
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFlowExecutionRequest](src/Activecampaign/Requests/Flows/GetFlowExecutionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FlowExecutionReadDetail](src/Activecampaign/Models/FlowExecutionReadDetail.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FlowExecutionContactReadDetail&gt; GetFlowExecutionContact(GetFlowExecutionContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Flow Execution Contact by Id.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.GetFlowExecutionContact(new GetFlowExecutionContactRequest
    {
        Id = Guid.Parse("a3ff7ee5-0c11-49e2-a0d6-7e316626f7b1"),
    });
    // TODO: Handle 'response' of type FlowExecutionContactReadDetail
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFlowExecutionContactRequest](src/Activecampaign/Requests/Flows/GetFlowExecutionContactRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FlowExecutionContactReadDetail](src/Activecampaign/Models/FlowExecutionContactReadDetail.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PaginatedFlowExecutionListList&gt; ListFlowExecution(ListFlowExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists Flow Executions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.ListFlowExecution(new ListFlowExecutionRequest
    {
        Flow = Guid.Parse("a3ff7ee5-0c11-49e2-a0d6-7e316626f7b1"),
        Search = "erik@hilos.io",
    });
    // TODO: Handle 'response' of type PaginatedFlowExecutionListList
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFlowExecutionRequest](src/Activecampaign/Requests/Flows/ListFlowExecutionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedFlowExecutionListList](src/Activecampaign/Models/PaginatedFlowExecutionListList.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PaginatedFlowExecutionContactListSimpleList&gt; ListFlowExecutionContact(ListFlowExecutionContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists Flow Execution Contacts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.ListFlowExecutionContact(new ListFlowExecutionContactRequest
    {
        Contact = Guid.Parse("a3ff7ee5-0c11-49e2-a0d6-7e316626f7b1"),
        Flow = Guid.Parse("a3ff7ee5-0c11-49e2-a0d6-7e316626f7b1"),
        FlowExecution = Guid.Parse("a3ff7ee5-0c11-49e2-a0d6-7e316626f7b1"),
        Search = "erik@hilos.io",
    });
    // TODO: Handle 'response' of type PaginatedFlowExecutionContactListSimpleList
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFlowExecutionContactRequest](src/Activecampaign/Requests/Flows/ListFlowExecutionContactRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedFlowExecutionContactListSimpleList](src/Activecampaign/Models/PaginatedFlowExecutionContactListSimpleList.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Forms

> Source: [Forms](src/Activecampaign/Api/Forms.cs)

<details>
<summary><code>Task&lt;JsonElement&gt; DeleteFormsId(DeleteFormsIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Forms.DeleteFormsId(new DeleteFormsIdRequest { Id = 1 });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteFormsIdRequest](src/Activecampaign/Requests/Forms/DeleteFormsIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FormsResponseForms1&gt; Forms1(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Forms.Forms1();
    // TODO: Handle 'response' of type FormsResponseForms1
}
catch (ApiException<Forms1Error> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FormsResponseForms1](src/Activecampaign/Models/FormsResponseForms1.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[Forms1Error](src/Activecampaign/Errors/Forms1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PostFormoptin(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Forms.PostFormoptin();
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PostForms(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Forms.PostForms();
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutFormsId(PutFormsIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Forms.PutFormsId(new PutFormsIdRequest { Id = 1 });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutFormsIdRequest](src/Activecampaign/Requests/Forms/PutFormsIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FormsResponse&gt; RetrieveForms(RetrieveFormsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Forms.RetrieveForms(new RetrieveFormsRequest { Id = "some example string" });
    // TODO: Handle 'response' of type FormsResponse
}
catch (ApiException<RetrieveFormsError> ex)
{
    if (ex.Error.TryGetForms403ErrorRetrieveForms(out var error))
    {
        // TODO: Handle 'error' of type Forms403ErrorRetrieveForms
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveFormsRequest](src/Activecampaign/Requests/Forms/RetrieveFormsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FormsResponse](src/Activecampaign/Models/FormsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveFormsError](src/Activecampaign/Errors/RetrieveFormsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Groups

> Source: [Groups](src/Activecampaign/Api/Groups.cs)

<details>
<summary><code>Task&lt;GroupMembersResponse&gt; AddCustomFieldToFieldGroup(AddCustomFieldToFieldGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.AddCustomFieldToFieldGroup(new AddCustomFieldToFieldGroupRequest());
    // TODO: Handle 'response' of type GroupMembersResponse
}
catch (ApiException<AddCustomFieldToFieldGroupError> ex)
{
    if (ex.Error.TryGetGroupMembers403ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type GroupMembers403ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddCustomFieldToFieldGroupRequest](src/Activecampaign/Requests/Groups/AddCustomFieldToFieldGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GroupMembersResponse](src/Activecampaign/Models/GroupMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[AddCustomFieldToFieldGroupError](src/Activecampaign/Errors/AddCustomFieldToFieldGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GroupDefinitionsResponse&gt; CreateACustomFieldGroup(CreateACustomFieldGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a Custom Field Group

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.CreateACustomFieldGroup(new CreateACustomFieldGroupRequest());
    // TODO: Handle 'response' of type GroupDefinitionsResponse
}
catch (ApiException<CreateACustomFieldGroupError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateACustomFieldGroupRequest](src/Activecampaign/Requests/Groups/CreateACustomFieldGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GroupDefinitionsResponse](src/Activecampaign/Models/GroupDefinitionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateACustomFieldGroupError](src/Activecampaign/Errors/CreateACustomFieldGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GroupsResponse&gt; CreateANewGroup(CreateANewGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.CreateANewGroup(new CreateANewGroupRequest());
    // TODO: Handle 'response' of type GroupsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateANewGroupRequest](src/Activecampaign/Requests/Groups/CreateANewGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GroupsResponse](src/Activecampaign/Models/GroupsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAGroup1(DeleteAGroup1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.DeleteAGroup1(new DeleteAGroup1Request { Id = 1 });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAGroup1Error> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAGroup1Request](src/Activecampaign/Requests/Groups/DeleteAGroup1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteAGroup1Error](src/Activecampaign/Errors/DeleteAGroup1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteCustomFieldFieldGroup(DeleteCustomFieldFieldGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.DeleteCustomFieldFieldGroup(new DeleteCustomFieldFieldGroupRequest
    {
        GroupId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteCustomFieldFieldGroupError> ex)
{
    if (ex.Error.TryGetGroupMembers404ErrorWithErrorsModel(out var error))
    {
        // TODO: Handle 'error' of type GroupMembers404ErrorWithErrorsModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCustomFieldFieldGroupRequest](src/Activecampaign/Requests/Groups/DeleteCustomFieldFieldGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteCustomFieldFieldGroupError](src/Activecampaign/Errors/DeleteCustomFieldFieldGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GroupMembersResponseGetAllCustomFieldGroups&gt; GetAllCustomFieldGroups(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.GetAllCustomFieldGroups();
    // TODO: Handle 'response' of type GroupMembersResponseGetAllCustomFieldGroups
}
catch (ApiException<GetAllCustomFieldGroupsError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GroupMembersResponseGetAllCustomFieldGroups](src/Activecampaign/Models/GroupMembersResponseGetAllCustomFieldGroups.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetAllCustomFieldGroupsError](src/Activecampaign/Errors/GetAllCustomFieldGroupsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GroupMembersResponseGetCustomFieldToFieldGroup&gt; GetCustomFieldToFieldGroup(GetCustomFieldToFieldGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.GetCustomFieldToFieldGroup(new GetCustomFieldToFieldGroupRequest
    {
        GroupId = "some example string",
    });
    // TODO: Handle 'response' of type GroupMembersResponseGetCustomFieldToFieldGroup
}
catch (ApiException<GetCustomFieldToFieldGroupError> ex)
{
    if (ex.Error.TryGetGroupMembers404ErrorWithErrorsModel(out var error))
    {
        // TODO: Handle 'error' of type GroupMembers404ErrorWithErrorsModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCustomFieldToFieldGroupRequest](src/Activecampaign/Requests/Groups/GetCustomFieldToFieldGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GroupMembersResponseGetCustomFieldToFieldGroup](src/Activecampaign/Models/GroupMembersResponseGetCustomFieldToFieldGroup.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetCustomFieldToFieldGroupError](src/Activecampaign/Errors/GetCustomFieldToFieldGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GroupLimitsResponse&gt; ListAllGroupLimits(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.ListAllGroupLimits();
    // TODO: Handle 'response' of type GroupLimitsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GroupLimitsResponse](src/Activecampaign/Models/GroupLimitsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GroupsResponseListAllGroups&gt; ListAllGroups(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.ListAllGroups();
    // TODO: Handle 'response' of type GroupsResponseListAllGroups
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GroupsResponseListAllGroups](src/Activecampaign/Models/GroupsResponseListAllGroups.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GroupsResponseRetrieveAGroup&gt; RetrieveAGroup(RetrieveAGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.RetrieveAGroup(new RetrieveAGroupRequest { Id = "some example string" });
    // TODO: Handle 'response' of type GroupsResponseRetrieveAGroup
}
catch (ApiException<RetrieveAGroupError> ex)
{
    if (ex.Error.TryGetGroups403ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Groups403ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveAGroupRequest](src/Activecampaign/Requests/Groups/RetrieveAGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GroupsResponseRetrieveAGroup](src/Activecampaign/Models/GroupsResponseRetrieveAGroup.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveAGroupError](src/Activecampaign/Errors/RetrieveAGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GroupsResponse&gt; UpdateAGroup(UpdateAGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.UpdateAGroup(new UpdateAGroupRequest { Id = 1 });
    // TODO: Handle 'response' of type GroupsResponse
}
catch (ApiException<UpdateAGroupError> ex)
{
    if (ex.Error.TryGetGroups403ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Groups403ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAGroupRequest](src/Activecampaign/Requests/Groups/UpdateAGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GroupsResponse](src/Activecampaign/Models/GroupsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[UpdateAGroupError](src/Activecampaign/Errors/UpdateAGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GroupMembersResponse&gt; UpdateCustomFieldFieldGroup(UpdateCustomFieldFieldGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.UpdateCustomFieldFieldGroup(new UpdateCustomFieldFieldGroupRequest
    {
        GroupId = "some example string",
        Body = new GroupMembersRequestUpdateCustomFieldFieldGroup(),
    });
    // TODO: Handle 'response' of type GroupMembersResponse
}
catch (ApiException<UpdateCustomFieldFieldGroupError> ex)
{
    if (ex.Error.TryGetGroupMembers403ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type GroupMembers403ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCustomFieldFieldGroupRequest](src/Activecampaign/Requests/Groups/UpdateCustomFieldFieldGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GroupMembersResponse](src/Activecampaign/Models/GroupMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[UpdateCustomFieldFieldGroupError](src/Activecampaign/Errors/UpdateCustomFieldFieldGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## InsightCards

> Source: [InsightCards](src/Activecampaign/Api/InsightCards.cs)

<details>
<summary><code>Task&lt;IReadOnlyList&lt;InsightCardResponse&gt;&gt; GetInsightCardsGetListLatest(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.InsightCards.GetInsightCardsGetListLatest();
    // TODO: Handle 'response' of type IReadOnlyList<InsightCardResponse>
}
catch (ApiException<GetInsightCardsGetListLatestError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[InsightCardResponse](src/Activecampaign/Models/InsightCardResponse.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetInsightCardsGetListLatestError](src/Activecampaign/Errors/GetInsightCardsGetListLatestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;InsightCardResponse&gt; PatchInsightCardsUpdateState(PatchInsightCardsUpdateStateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.InsightCards.PatchInsightCardsUpdateState(new PatchInsightCardsUpdateStateRequest
    {
        Id = "some example string",
        Body = new UpdateStateInsightCardRequest
        {
            Insight = "some example string",
            Metadata = new UpdateStateMetadataInsightCardRequest
            {
                ConversationId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
            },
        },
    });
    // TODO: Handle 'response' of type InsightCardResponse
}
catch (ApiException<PatchInsightCardsUpdateStateError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchInsightCardsUpdateStateRequest](src/Activecampaign/Requests/InsightCards/PatchInsightCardsUpdateStateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[InsightCardResponse](src/Activecampaign/Models/InsightCardResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[PatchInsightCardsUpdateStateError](src/Activecampaign/Errors/PatchInsightCardsUpdateStateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Lists

> Source: [Lists](src/Activecampaign/Api/Lists.cs)

<details>
<summary><code>Task&lt;ListGroupsResponse&gt; CreateAListGroupPermission(CreateAListGroupPermissionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Lists.CreateAListGroupPermission(new CreateAListGroupPermissionRequest
    {
        Body = new ListGroupsRequest { ListGroup = new ListGroup { Listid = 19, Groupid = 1 } },
    });
    // TODO: Handle 'response' of type ListGroupsResponse
}
catch (ApiException<CreateAListGroupPermissionError> ex)
{
    if (ex.Error.TryGetListGroups403ErrorCreateAListGroupPermission(out var error))
    {
        // TODO: Handle 'error' of type ListGroups403ErrorCreateAListGroupPermission
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAListGroupPermissionRequest](src/Activecampaign/Requests/Lists/CreateAListGroupPermissionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListGroupsResponse](src/Activecampaign/Models/ListGroupsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateAListGroupPermissionError](src/Activecampaign/Errors/CreateAListGroupPermissionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListsResponse&gt; CreateNewList(CreateNewListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Lists.CreateNewList(new CreateNewListRequest());
    // TODO: Handle 'response' of type ListsResponse
}
catch (ApiException<CreateNewListError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateNewListRequest](src/Activecampaign/Requests/Lists/CreateNewListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListsResponse](src/Activecampaign/Models/ListsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateNewListError](src/Activecampaign/Errors/CreateNewListError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAList(DeleteAListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Lists.DeleteAList(new DeleteAListRequest { Id = 1 });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAListError> ex)
{
    if (ex.Error.TryGetLists403ErrorDeleteAListModel(out var error))
    {
        // TODO: Handle 'error' of type Lists403ErrorDeleteAListModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAListRequest](src/Activecampaign/Requests/Lists/DeleteAListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteAListError](src/Activecampaign/Errors/DeleteAListError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListsExclusionsResponseExclusionsRetrieveAList&gt; ExclusionsRetrieveAList(ExclusionsRetrieveAListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Lists.ExclusionsRetrieveAList(new ExclusionsRetrieveAListRequest());
    // TODO: Handle 'response' of type ListsExclusionsResponseExclusionsRetrieveAList
}
catch (ApiException<ExclusionsRetrieveAListError> ex)
{
    if (ex.Error.TryGetListsExclusions422ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ListsExclusions422ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExclusionsRetrieveAListRequest](src/Activecampaign/Requests/Lists/ExclusionsRetrieveAListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListsExclusionsResponseExclusionsRetrieveAList](src/Activecampaign/Models/ListsExclusionsResponseExclusionsRetrieveAList.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[ExclusionsRetrieveAListError](src/Activecampaign/Errors/ExclusionsRetrieveAListError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListsExclusionsResponse&gt; ExclusionsRetrieveAnExclusion(ExclusionsRetrieveAnExclusionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Lists.ExclusionsRetrieveAnExclusion(new ExclusionsRetrieveAnExclusionRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type ListsExclusionsResponse
}
catch (ApiException<ExclusionsRetrieveAnExclusionError> ex)
{
    if (ex.Error.TryGetListsExclusions404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ListsExclusions404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExclusionsRetrieveAnExclusionRequest](src/Activecampaign/Requests/Lists/ExclusionsRetrieveAnExclusionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListsExclusionsResponse](src/Activecampaign/Models/ListsExclusionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[ExclusionsRetrieveAnExclusionError](src/Activecampaign/Errors/ExclusionsRetrieveAnExclusionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListsResponseRetrieveAList&gt; RetrieveAList(RetrieveAListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Lists.RetrieveAList(new RetrieveAListRequest { Id = "some example string" });
    // TODO: Handle 'response' of type ListsResponseRetrieveAList
}
catch (ApiException<RetrieveAListError> ex)
{
    if (ex.Error.TryGetLists403ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Lists403ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveAListRequest](src/Activecampaign/Requests/Lists/RetrieveAListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListsResponseRetrieveAList](src/Activecampaign/Models/ListsResponseRetrieveAList.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveAListError](src/Activecampaign/Errors/RetrieveAListError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListsResponseRetrieveAllLists&gt; RetrieveAllLists(RetrieveAllListsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Lists.RetrieveAllLists(new RetrieveAllListsRequest());
    // TODO: Handle 'response' of type ListsResponseRetrieveAllLists
}
catch (ApiException<RetrieveAllListsError> ex)
{
    if (ex.Error.TryGetLists403ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Lists403ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveAllListsRequest](src/Activecampaign/Requests/Lists/RetrieveAllListsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListsResponseRetrieveAllLists](src/Activecampaign/Models/ListsResponseRetrieveAllLists.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveAllListsError](src/Activecampaign/Errors/RetrieveAllListsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListsExclusionsResponse&gt; UpdateAnExclusion(UpdateAnExclusionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Lists.UpdateAnExclusion(new UpdateAnExclusionRequest { Id = 1 });
    // TODO: Handle 'response' of type ListsExclusionsResponse
}
catch (ApiException<UpdateAnExclusionError> ex)
{
    if (ex.Error.TryGetListsExclusions403ErrorUpdateAnExclusion(out var error))
    {
        // TODO: Handle 'error' of type ListsExclusions403ErrorUpdateAnExclusion
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAnExclusionRequest](src/Activecampaign/Requests/Lists/UpdateAnExclusionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListsExclusionsResponse](src/Activecampaign/Models/ListsExclusionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[UpdateAnExclusionError](src/Activecampaign/Errors/UpdateAnExclusionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Locales

> Source: [Locales](src/Activecampaign/Api/Locales.cs)

<details>
<summary><code>Task&lt;LocaleCatalogsResponse&gt; GetLocalesGetCatalogs(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the same catalogs ARC uses to validate the language and timezone fields on the child-account PUT endpoint, so dropdowns and write-side validation stay in sync.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Locales.GetLocalesGetCatalogs();
    // TODO: Handle 'response' of type LocaleCatalogsResponse
}
catch (ApiException<GetLocalesGetCatalogsError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[LocaleCatalogsResponse](src/Activecampaign/Models/LocaleCatalogsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetLocalesGetCatalogsError](src/Activecampaign/Errors/GetLocalesGetCatalogsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## MatchAll

> Source: [MatchAll](src/Activecampaign/Api/MatchAll.cs)

<details>
<summary><code>Task&lt;MatchAllResponseRootDo&gt; CreateMatchAllRequest(CreateMatchAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Find all Contact Id's that match the given Segment. The provided segment will be saved with a 24 hour TTL. A new match-all request will be initiated. If results are not ready within 4 seconds, a response that lacks a result-set will be returned. Use the returned segmentId and runId to poll and check back later to see if the result-set is ready.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MatchAll.CreateMatchAllRequest(new CreateMatchAllRequest { Body = new RootDo() });
    // TODO: Handle 'response' of type MatchAllResponseRootDo
}
catch (ApiException<CreateMatchAllRequestError> ex)
{
    if (ex.Error.TryGetErrorResponseRootDo(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseRootDo
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateMatchAllRequest](src/Activecampaign/Requests/MatchAll/CreateMatchAllRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MatchAllResponseRootDo](src/Activecampaign/Models/MatchAllResponseRootDo.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateMatchAllRequestError](src/Activecampaign/Errors/CreateMatchAllRequestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;MatchAllResponseRootDo&gt; CreateMatchAllRequestWithSegmentId(CreateMatchAllRequestWithSegmentIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A new match-all request will be initiated. If results are not ready within 4 seconds, a response that lacks a result-set will be returned and the response's `is_ready` attribute will be equal to `false`. Use the returned segmentId and runId to poll and check back later to see if the result-set is ready

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MatchAll.CreateMatchAllRequestWithSegmentId(
        new CreateMatchAllRequestWithSegmentIdRequest { SegmentId = "some example string" });
    // TODO: Handle 'response' of type MatchAllResponseRootDo
}
catch (ApiException<CreateMatchAllRequestWithSegmentIdError> ex)
{
    if (ex.Error.TryGetErrorResponseRootDo(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseRootDo
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateMatchAllRequestWithSegmentIdRequest](src/Activecampaign/Requests/MatchAll/CreateMatchAllRequestWithSegmentIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MatchAllResponseRootDo](src/Activecampaign/Models/MatchAllResponseRootDo.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateMatchAllRequestWithSegmentIdError](src/Activecampaign/Errors/CreateMatchAllRequestWithSegmentIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;MatchAllResponseRootDo&gt; FindContactIdByAcPlayload(FindContactIdByAcPlayloadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MatchAll.FindContactIdByAcPlayload(new FindContactIdByAcPlayloadRequest
    {
        SegmentId = "some example string",
        Body = new AdditionalCriteriaRootDo(),
    });
    // TODO: Handle 'response' of type MatchAllResponseRootDo
}
catch (ApiException<FindContactIdByAcPlayloadError> ex)
{
    if (ex.Error.TryGetErrorResponseRootDo(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseRootDo
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[FindContactIdByAcPlayloadRequest](src/Activecampaign/Requests/MatchAll/FindContactIdByAcPlayloadRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MatchAllResponseRootDo](src/Activecampaign/Models/MatchAllResponseRootDo.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[FindContactIdByAcPlayloadError](src/Activecampaign/Errors/FindContactIdByAcPlayloadError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;MatchAllResponseRootDo&gt; GetResultSetById(GetResultSetByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

If the result-set is not ready yet, the response's `is_ready` attribute will be equal to `false`. The match-all request has errored out if the `is_ready` attribute is false and the `run_id_end` attribute contains a valid timestamp`; when this occurs please try your request again or alert the support team. If either the RunId or the SegmentId have expired or otherwise do not exist, a 404 with error details will be returned.

result-sets are cached and returned in the same `sort` order that's requested. If the `sort` param is not provided it defaults to `id`. You can specify a different `sort` order than the original request, however this will break the result's cache for this `runId` and re-kick-off a new search for results using the same `runId`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MatchAll.GetResultSetById(new GetResultSetByIdRequest
    {
        SegmentId = "some example string",
        RunId = "some example string",
    });
    // TODO: Handle 'response' of type MatchAllResponseRootDo
}
catch (ApiException<GetResultSetByIdError> ex)
{
    if (ex.Error.TryGetErrorResponseRootDo(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseRootDo
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetResultSetByIdRequest](src/Activecampaign/Requests/MatchAll/GetResultSetByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MatchAllResponseRootDo](src/Activecampaign/Models/MatchAllResponseRootDo.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetResultSetByIdError](src/Activecampaign/Errors/GetResultSetByIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;MatchAllResponseRootDo&gt; GetResultSetByRunId(GetResultSetByRunIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

If the result-set is not ready yet, the response's `is_ready` attribute will be equal to `false`. The match-all request has errored out if the `is_ready` attribute is false and the `run_id_end` attribute contains a valid timestamp`; when this occurs please try your request again or alert the support team. If either the RunId or the SegmentId have expired or otherwise do not exist, a 404 with error details will be returned.

Sorting is not supported for this endpoint. This endpoint can be used to pull results from a Match All or a Match Some request. The original sort value will be preserved and there is no risk kicking off a new request

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MatchAll.GetResultSetByRunId(new GetResultSetByRunIdRequest
    {
        SegmentId = "some example string",
        RunId = "some example string",
    });
    // TODO: Handle 'response' of type MatchAllResponseRootDo
}
catch (ApiException<GetResultSetByRunIdError> ex)
{
    if (ex.Error.TryGetErrorResponseRootDo(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseRootDo
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetResultSetByRunIdRequest](src/Activecampaign/Requests/MatchAll/GetResultSetByRunIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MatchAllResponseRootDo](src/Activecampaign/Models/MatchAllResponseRootDo.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetResultSetByRunIdError](src/Activecampaign/Errors/GetResultSetByRunIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## MatchOne

> Source: [MatchOne](src/Activecampaign/Api/MatchOne.cs)

<details>
<summary><code>Task&lt;MatchResponseRootDo&gt; CreateMatchOneRequest(CreateMatchOneRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MatchOne.CreateMatchOneRequest(new CreateMatchOneRequest
    {
        SegmentId = "1ab85f0e-3b5c-4a35-bc07-242c68a7d195",
        ContactId = "1524",
    });
    // TODO: Handle 'response' of type MatchResponseRootDo
}
catch (ApiException<CreateMatchOneRequestError> ex)
{
    if (ex.Error.TryGetErrorResponse400RootDo(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponse400RootDo
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateMatchOneRequest](src/Activecampaign/Requests/MatchOne/CreateMatchOneRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MatchResponseRootDo](src/Activecampaign/Models/MatchResponseRootDo.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateMatchOneRequestError](src/Activecampaign/Errors/CreateMatchOneRequestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;MatchResponseRootDo&gt; SegmentMatchCheckByExternalId(SegmentMatchCheckByExternalIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MatchOne.SegmentMatchCheckByExternalId(new SegmentMatchCheckByExternalIdRequest
    {
        SegmentId = "some example string",
        ContactId = 1.5d,
        ExternalId = "some example string",
    });
    // TODO: Handle 'response' of type MatchResponseRootDo
}
catch (ApiException<SegmentMatchCheckByExternalIdError> ex)
{
    if (ex.Error.TryGetErrorResponseRootDoSegmentsMatchOneApi(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseRootDoSegmentsMatchOneApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SegmentMatchCheckByExternalIdRequest](src/Activecampaign/Requests/MatchOne/SegmentMatchCheckByExternalIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MatchResponseRootDo](src/Activecampaign/Models/MatchResponseRootDo.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[SegmentMatchCheckByExternalIdError](src/Activecampaign/Errors/SegmentMatchCheckByExternalIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Messages

> Source: [Messages](src/Activecampaign/Api/Messages.cs)

<details>
<summary><code>Task&lt;MessagesResponse&gt; CreateANewMessage(CreateANewMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Messages.CreateANewMessage(new CreateANewMessageRequest());
    // TODO: Handle 'response' of type MessagesResponse
}
catch (ApiException<CreateANewMessageError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateANewMessageRequest](src/Activecampaign/Requests/Messages/CreateANewMessageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MessagesResponse](src/Activecampaign/Models/MessagesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateANewMessageError](src/Activecampaign/Errors/CreateANewMessageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAMessage(DeleteAMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Messages.DeleteAMessage(new DeleteAMessageRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAMessageError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAMessageRequest](src/Activecampaign/Requests/Messages/DeleteAMessageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteAMessageError](src/Activecampaign/Errors/DeleteAMessageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;MessagesResponseListAllMessages&gt; ListAllMessages(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Messages.ListAllMessages();
    // TODO: Handle 'response' of type MessagesResponseListAllMessages
}
catch (ApiException<ListAllMessagesError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MessagesResponseListAllMessages](src/Activecampaign/Models/MessagesResponseListAllMessages.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[ListAllMessagesError](src/Activecampaign/Errors/ListAllMessagesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;MessagesResponseRetrieveAMessage&gt; RetrieveAMessage(RetrieveAMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Messages.RetrieveAMessage(new RetrieveAMessageRequest { Id = "some example string" });
    // TODO: Handle 'response' of type MessagesResponseRetrieveAMessage
}
catch (ApiException<RetrieveAMessageError> ex)
{
    if (ex.Error.TryGetMessages404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Messages404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveAMessageRequest](src/Activecampaign/Requests/Messages/RetrieveAMessageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MessagesResponseRetrieveAMessage](src/Activecampaign/Models/MessagesResponseRetrieveAMessage.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveAMessageError](src/Activecampaign/Errors/RetrieveAMessageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;MessagesResponseUpdateAMessage&gt; UpdateAMessage(UpdateAMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Messages.UpdateAMessage(new UpdateAMessageRequest
    {
        Id = "some example string",
        Body = new MessagesRequestUpdateAMessage
        {
            Message = new MessageMessagesRequest
            {
                Fromname = "John Doe",
                Fromemail = "noreply@example.com",
                Reply2 = "hello@example.com",
                Subject = "You are subscribing to %LISTNAME%",
                PreheaderText = "Pre-header Text",
            },
        },
    });
    // TODO: Handle 'response' of type MessagesResponseUpdateAMessage
}
catch (ApiException<UpdateAMessageError> ex)
{
    if (ex.Error.TryGetMessages404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Messages404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAMessageRequest](src/Activecampaign/Requests/Messages/UpdateAMessageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MessagesResponseUpdateAMessage](src/Activecampaign/Models/MessagesResponseUpdateAMessage.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[UpdateAMessageError](src/Activecampaign/Errors/UpdateAMessageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Metrics

> Source: [Metrics](src/Activecampaign/Api/Metrics.cs)

<details>
<summary><code>Task&lt;string&gt; ExportBroadcastMetrics(ExportBroadcastMetricsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Export broadcast performance metrics as CSV

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Metrics.ExportBroadcastMetrics(new ExportBroadcastMetricsRequest
    {
        Body = new SmsBroadcastsExportRequest(),
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExportBroadcastMetricsRequest](src/Activecampaign/Requests/Metrics/ExportBroadcastMetricsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BroadcastMetricsResponse&gt; GetBroadcastMetrics(GetBroadcastMetricsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns metrics for specified broadcast IDs

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Metrics.GetBroadcastMetrics(new GetBroadcastMetricsRequest
    {
        Body = new SmsBroadcastsMetricsRequest(),
    });
    // TODO: Handle 'response' of type BroadcastMetricsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBroadcastMetricsRequest](src/Activecampaign/Requests/Metrics/GetBroadcastMetricsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BroadcastMetricsResponse](src/Activecampaign/Models/BroadcastMetricsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SnapshotResponse&gt; GetBroadcastSnapshot(GetBroadcastSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns snapshot data for all broadcasts

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Metrics.GetBroadcastSnapshot(new GetBroadcastSnapshotRequest());
    // TODO: Handle 'response' of type SnapshotResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBroadcastSnapshotRequest](src/Activecampaign/Requests/Metrics/GetBroadcastSnapshotRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SnapshotResponse](src/Activecampaign/Models/SnapshotResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SnapshotResponse&gt; GetBroadcastSnapshotByIds(GetBroadcastSnapshotByIdsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns snapshot for specified broadcast IDs

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Metrics.GetBroadcastSnapshotByIds(new GetBroadcastSnapshotByIdsRequest
    {
        Body = new SmsBroadcastsMetricsSnapshotRequest(),
    });
    // TODO: Handle 'response' of type SnapshotResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBroadcastSnapshotByIdsRequest](src/Activecampaign/Requests/Metrics/GetBroadcastSnapshotByIdsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SnapshotResponse](src/Activecampaign/Models/SnapshotResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## MostRecentCountHistory

> Source: [MostRecentCountHistory](src/Activecampaign/Api/MostRecentCountHistory.cs)

<details>
<summary><code>Task&lt;SegmentCountHistoryResponseRootDo&gt; GetRecentCountHistory(GetRecentCountHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

One result per segment will be returned. Pagination not supported. Maximum 100 segmentIds per request. SegmentIds in the request that doesn't exist, will simply be ignored

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MostRecentCountHistory.GetRecentCountHistory(new GetRecentCountHistoryRequest
    {
        SegmentIds = "some example string",
    });
    // TODO: Handle 'response' of type SegmentCountHistoryResponseRootDo
}
catch (ApiException<GetRecentCountHistoryError> ex)
{
    if (ex.Error.TryGetErrorResponseRootDo(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseRootDo
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRecentCountHistoryRequest](src/Activecampaign/Requests/MostRecentCountHistory/GetRecentCountHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SegmentCountHistoryResponseRootDo](src/Activecampaign/Models/SegmentCountHistoryResponseRootDo.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetRecentCountHistoryError](src/Activecampaign/Errors/GetRecentCountHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Notes

> Source: [Notes](src/Activecampaign/Api/Notes.cs)

<details>
<summary><code>Task&lt;NotesResponseCreateANote&gt; CreateANote(CreateANoteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Notes.CreateANote(new CreateANoteRequest
    {
        Body = new NotesRequest
        {
            Note = new NoteNotesRequest { Note = "This is the text of the note", Reltype = "Subscriber", Relid = 2 },
        },
    });
    // TODO: Handle 'response' of type NotesResponseCreateANote
}
catch (ApiException<CreateANoteError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateANoteRequest](src/Activecampaign/Requests/Notes/CreateANoteRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[NotesResponseCreateANote](src/Activecampaign/Models/NotesResponseCreateANote.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateANoteError](src/Activecampaign/Errors/CreateANoteError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteNote(DeleteNoteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Notes.DeleteNote(new DeleteNoteRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteNoteError> ex)
{
    if (ex.Error.TryGetNotes403ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Notes403ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteNoteRequest](src/Activecampaign/Requests/Notes/DeleteNoteRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteNoteError](src/Activecampaign/Errors/DeleteNoteError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;NotesResponseRetrieveANote&gt; RetrieveANote(RetrieveANoteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Notes.RetrieveANote(new RetrieveANoteRequest { Id = "some example string" });
    // TODO: Handle 'response' of type NotesResponseRetrieveANote
}
catch (ApiException<RetrieveANoteError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveANoteRequest](src/Activecampaign/Requests/Notes/RetrieveANoteRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[NotesResponseRetrieveANote](src/Activecampaign/Models/NotesResponseRetrieveANote.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveANoteError](src/Activecampaign/Errors/RetrieveANoteError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;NotesResponse&gt; RetrieveListOfAllNotes(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Notes.RetrieveListOfAllNotes();
    // TODO: Handle 'response' of type NotesResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[NotesResponse](src/Activecampaign/Models/NotesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;NotesResponseUpdateANote&gt; UpdateANote(UpdateANoteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Notes.UpdateANote(new UpdateANoteRequest
    {
        Id = "some example string",
        Body = new NotesRequestUpdateANote
        {
            Note = new NoteNotesRequestUpdateANote
            {
                Note = "This is the text of the note",
                Reltype = "Subscriber",
                Relid = "2",
            },
        },
    });
    // TODO: Handle 'response' of type NotesResponseUpdateANote
}
catch (ApiException<UpdateANoteError> ex)
{
    if (ex.Error.TryGetNotes403ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Notes403ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateANoteRequest](src/Activecampaign/Requests/Notes/UpdateANoteRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[NotesResponseUpdateANote](src/Activecampaign/Models/NotesResponseUpdateANote.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[UpdateANoteError](src/Activecampaign/Errors/UpdateANoteError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Other

> Source: [Other](src/Activecampaign/Api/Other.cs)

<details>
<summary><code>Task&lt;JsonElement&gt; AddDomainToWhitelist(AddDomainToWhitelistRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add a domain to the site tracking whitelist

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Other.AddDomainToWhitelist(new AddDomainToWhitelistRequest());
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<AddDomainToWhitelistError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddDomainToWhitelistRequest](src/Activecampaign/Requests/Other/AddDomainToWhitelistRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[AddDomainToWhitelistError](src/Activecampaign/Errors/AddDomainToWhitelistError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ConnectionsResponse&gt; CreateConnection(CreateConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new connection resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Other.CreateConnection(new CreateConnectionRequest
    {
        Body = new ConnectionsRequest
        {
            Connection = new ConnectionActiveCampaignApiV3OtherApi
            {
                Service = "fooCommerce",
                Externalid = "toystore123",
                Name = "Toystore, Inc.",
                LogoUrl = "http://example.com/i/foo.png",
                LinkUrl = "http://example.com/foo/",
                ListId = "1",
            },
        },
    });
    // TODO: Handle 'response' of type ConnectionsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateConnectionRequest](src/Activecampaign/Requests/Other/CreateConnectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ConnectionsResponse](src/Activecampaign/Models/ConnectionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteConnection(DeleteConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an existing connection resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Other.DeleteConnection(new DeleteConnectionRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteConnectionError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteConnectionRequest](src/Activecampaign/Requests/Other/DeleteConnectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteConnectionError](src/Activecampaign/Errors/DeleteConnectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RecordsExternalResponse&gt; GetASingleRecordUsingExternalId(GetASingleRecordUsingExternalIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Other.GetASingleRecordUsingExternalId(new GetASingleRecordUsingExternalIdRequest
    {
        SchemdId = "some example string",
        ExternalId = "some example string",
    });
    // TODO: Handle 'response' of type RecordsExternalResponse
}
catch (ApiException<GetASingleRecordUsingExternalIdError> ex)
{
    if (ex.Error.TryGetRecordsExternal400ErrorGetASingleRecordUsingExternalId(out var error))
    {
        // TODO: Handle 'error' of type RecordsExternal400ErrorGetASingleRecordUsingExternalId
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetASingleRecordUsingExternalIdRequest](src/Activecampaign/Requests/Other/GetASingleRecordUsingExternalIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RecordsExternalResponse](src/Activecampaign/Models/RecordsExternalResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetASingleRecordUsingExternalIdError](src/Activecampaign/Errors/GetASingleRecordUsingExternalIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ConnectionsResponse&gt; GetConnection(GetConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve an existing connection resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Other.GetConnection(new GetConnectionRequest { Id = "some example string" });
    // TODO: Handle 'response' of type ConnectionsResponse
}
catch (ApiException<GetConnectionError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetConnectionRequest](src/Activecampaign/Requests/Other/GetConnectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ConnectionsResponse](src/Activecampaign/Models/ConnectionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetConnectionError](src/Activecampaign/Errors/GetConnectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TrackingLogsContactResponse&gt; GetContactByEventId(GetContactByEventIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the contact that was involved in an event.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Other.GetContactByEventId(new GetContactByEventIdRequest
    {
        EventId = "some example string",
    });
    // TODO: Handle 'response' of type TrackingLogsContactResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetContactByEventIdRequest](src/Activecampaign/Requests/Other/GetContactByEventIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TrackingLogsContactResponse](src/Activecampaign/Models/TrackingLogsContactResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContentEditorMarkupResponse&gt; GetEditorMarkup(GetEditorMarkupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Editor Markup

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Other.GetEditorMarkup(new GetEditorMarkupRequest { MessageId = 1 });
    // TODO: Handle 'response' of type ContentEditorMarkupResponse
}
catch (ApiException<GetEditorMarkupError> ex)
{
    if (ex.Error.TryGetContentEditorMarkup404ErrorGetEditorMarkup(out var error))
    {
        // TODO: Handle 'error' of type ContentEditorMarkup404ErrorGetEditorMarkup
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEditorMarkupRequest](src/Activecampaign/Requests/Other/GetEditorMarkupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContentEditorMarkupResponse](src/Activecampaign/Models/ContentEditorMarkupResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetEditorMarkupError](src/Activecampaign/Errors/GetEditorMarkupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ConnectionsResponseListAllConnections&gt; ListAllConnections(ListAllConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all existing connection resources.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Other.ListAllConnections(new ListAllConnectionsRequest());
    // TODO: Handle 'response' of type ConnectionsResponseListAllConnections
}
catch (ApiException<ListAllConnectionsError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAllConnectionsRequest](src/Activecampaign/Requests/Other/ListAllConnectionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ConnectionsResponseListAllConnections](src/Activecampaign/Models/ConnectionsResponseListAllConnections.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[ListAllConnectionsError](src/Activecampaign/Errors/ListAllConnectionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ListAllEmailActivities(ListAllEmailActivitiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Other.ListAllEmailActivities(new ListAllEmailActivitiesRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ListAllEmailActivitiesError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAllEmailActivitiesRequest](src/Activecampaign/Requests/Other/ListAllEmailActivitiesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[ListAllEmailActivitiesError](src/Activecampaign/Errors/ListAllEmailActivitiesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PrismUrlWhitelistingsResponse&gt; ListAllWhitelistedDomains(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List of all whitelisted site tracking domains

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Other.ListAllWhitelistedDomains();
    // TODO: Handle 'response' of type PrismUrlWhitelistingsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PrismUrlWhitelistingsResponse](src/Activecampaign/Models/PrismUrlWhitelistingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; ListContactActivities(ListContactActivitiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

View your contact's recent activity. The activity is generated when a contact is retrieved via /api/3/contacts/[contactID]. This endpoint should be used after retrieving a contact to obtain the latest data. This is useful for searching for contacts that match certain criteria - such as being part of a certain list, or having a specific custom field value.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Other.ListContactActivities(new ListContactActivitiesRequest());
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<ListContactActivitiesError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListContactActivitiesRequest](src/Activecampaign/Requests/Other/ListContactActivitiesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[ListContactActivitiesError](src/Activecampaign/Errors/ListContactActivitiesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; LocalEvents(LocalEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Published by TrackCmp. Creates an em_local_event row in production database.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Other.LocalEvents(new LocalEventsRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<LocalEventsError> ex)
{
    if (ex.Error.TryGetLocalevent403ErrorLocalEvents(out var error))
    {
        // TODO: Handle 'error' of type Localevent403ErrorLocalEvents
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[LocalEventsRequest](src/Activecampaign/Requests/Other/LocalEventsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[LocalEventsError](src/Activecampaign/Errors/LocalEventsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;StripoPersonalizationTagsResponse&gt;&gt; PersonalizationTags(PersonalizationTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Other.PersonalizationTags(new PersonalizationTagsRequest());
    // TODO: Handle 'response' of type IReadOnlyList<StripoPersonalizationTagsResponse>
}
catch (ApiException<PersonalizationTagsError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PersonalizationTagsRequest](src/Activecampaign/Requests/Other/PersonalizationTagsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[StripoPersonalizationTagsResponse](src/Activecampaign/Models/StripoPersonalizationTagsResponse.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[PersonalizationTagsError](src/Activecampaign/Errors/PersonalizationTagsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; RemoveDomainFromWhitelist(RemoveDomainFromWhitelistRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove a domain from the site tracking whitelist

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Other.RemoveDomainFromWhitelist(new RemoveDomainFromWhitelistRequest { DomainId = "" });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveDomainFromWhitelistRequest](src/Activecampaign/Requests/Other/RemoveDomainFromWhitelistRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GeoIpsGeoAddressResponse&gt; RetrieveAContactsGeoIpAddress(RetrieveAContactsGeoIpAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Other.RetrieveAContactsGeoIpAddress(new RetrieveAContactsGeoIpAddressRequest
    {
        GeoAddressId = 1,
    });
    // TODO: Handle 'response' of type GeoIpsGeoAddressResponse
}
catch (ApiException<RetrieveAContactsGeoIpAddressError> ex)
{
    if (ex.Error.TryGetGeoIpsGeoAddress404ErrorRetrieveAContactsGeoIpAddress(out var error))
    {
        // TODO: Handle 'error' of type GeoIpsGeoAddress404ErrorRetrieveAContactsGeoIpAddress
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveAContactsGeoIpAddressRequest](src/Activecampaign/Requests/Other/RetrieveAContactsGeoIpAddressRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GeoIpsGeoAddressResponse](src/Activecampaign/Models/GeoIpsGeoAddressResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveAContactsGeoIpAddressError](src/Activecampaign/Errors/RetrieveAContactsGeoIpAddressError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ConfigsResponse&gt; SetConfig(SetConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Other.SetConfig(new SetConfigRequest { Id = "some example string" });
    // TODO: Handle 'response' of type ConfigsResponse
}
catch (ApiException<SetConfigError> ex)
{
    if (ex.Error.TryGetConfigs404ErrorSetConfig(out var error))
    {
        // TODO: Handle 'error' of type Configs404ErrorSetConfig
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetConfigRequest](src/Activecampaign/Requests/Other/SetConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ConfigsResponse](src/Activecampaign/Models/ConfigsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[SetConfigError](src/Activecampaign/Errors/SetConfigError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StripoConfigResponse&gt; StripoConfig(StripoConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Other.StripoConfig(new StripoConfigRequest());
    // TODO: Handle 'response' of type StripoConfigResponse
}
catch (ApiException<StripoConfigError> ex)
{
    if (ex.Error.TryGetStripoConfig422ErrorStripoConfig(out var error))
    {
        // TODO: Handle 'error' of type StripoConfig422ErrorStripoConfig
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StripoConfigRequest](src/Activecampaign/Requests/Other/StripoConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StripoConfigResponse](src/Activecampaign/Models/StripoConfigResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[StripoConfigError](src/Activecampaign/Errors/StripoConfigError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ConnectionsResponseUpdateConnection&gt; UpdateConnection(UpdateConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an existing connection resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Other.UpdateConnection(new UpdateConnectionRequest
    {
        Id = "some example string",
        Body = new ConnectionsRequestUpdateConnection
        {
            Connection = new ConnectionConnectionsRequest { Externalid = "johndoe@example.com", Name = "Acme, Inc." },
        },
    });
    // TODO: Handle 'response' of type ConnectionsResponseUpdateConnection
}
catch (ApiException<UpdateConnectionError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateConnectionRequest](src/Activecampaign/Requests/Other/UpdateConnectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ConnectionsResponseUpdateConnection](src/Activecampaign/Models/ConnectionsResponseUpdateConnection.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[UpdateConnectionError](src/Activecampaign/Errors/UpdateConnectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Personalizations

> Source: [Personalizations](src/Activecampaign/Api/Personalizations.cs)

<details>
<summary><code>Task&lt;JsonElement&gt; BulkDeleteVariables(BulkDeleteVariablesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Bulk delete personalization variables

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Personalizations.BulkDeleteVariables(new BulkDeleteVariablesRequest());
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BulkDeleteVariablesRequest](src/Activecampaign/Requests/Personalizations/BulkDeleteVariablesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PersonalizationsResponseCreateVariable&gt; CreateVariable(CreateVariableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a personalization variable

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Personalizations.CreateVariable(new CreateVariableRequest());
    // TODO: Handle 'response' of type PersonalizationsResponseCreateVariable
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateVariableRequest](src/Activecampaign/Requests/Personalizations/CreateVariableRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PersonalizationsResponseCreateVariable](src/Activecampaign/Models/PersonalizationsResponseCreateVariable.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteVariable(DeleteVariableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a personalization variable

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Personalizations.DeleteVariable(new DeleteVariableRequest { VariableId = 1 });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteVariableError> ex)
{
    if (ex.Error.TryGetPersonalizations400ErrorDeleteVariable(out var error))
    {
        // TODO: Handle 'error' of type Personalizations400ErrorDeleteVariable
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteVariableRequest](src/Activecampaign/Requests/Personalizations/DeleteVariableRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteVariableError](src/Activecampaign/Errors/DeleteVariableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PersonalizationsResponseEditVariable&gt; EditVariable(EditVariableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Edit a personalization variable

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Personalizations.EditVariable(new EditVariableRequest { VariableId = 1 });
    // TODO: Handle 'response' of type PersonalizationsResponseEditVariable
}
catch (ApiException<EditVariableError> ex)
{
    if (ex.Error.TryGetPersonalizations404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Personalizations404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EditVariableRequest](src/Activecampaign/Requests/Personalizations/EditVariableRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PersonalizationsResponseEditVariable](src/Activecampaign/Models/PersonalizationsResponseEditVariable.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[EditVariableError](src/Activecampaign/Errors/EditVariableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PersonalizationsLockResponse&gt; GetPersonalizationIdLock(GetPersonalizationIdLockRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Personalizations.GetPersonalizationIdLock(new GetPersonalizationIdLockRequest
    {
        VariableId = "some example string",
    });
    // TODO: Handle 'response' of type PersonalizationsLockResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPersonalizationIdLockRequest](src/Activecampaign/Requests/Personalizations/GetPersonalizationIdLockRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PersonalizationsLockResponse](src/Activecampaign/Models/PersonalizationsLockResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PersonalizationsResponse&gt; ListVariables(ListVariablesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a list of personalization variables

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Personalizations.ListVariables(new ListVariablesRequest());
    // TODO: Handle 'response' of type PersonalizationsResponse
}
catch (ApiException<ListVariablesError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListVariablesRequest](src/Activecampaign/Requests/Personalizations/ListVariablesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PersonalizationsResponse](src/Activecampaign/Models/PersonalizationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[ListVariablesError](src/Activecampaign/Errors/ListVariablesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PersonalizationsUnlockResponse&gt; PatchNewEndpoint(PatchNewEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Personalizations.PatchNewEndpoint(new PatchNewEndpointRequest
    {
        VariableId = "some example string",
    });
    // TODO: Handle 'response' of type PersonalizationsUnlockResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PatchNewEndpointRequest](src/Activecampaign/Requests/Personalizations/PatchNewEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PersonalizationsUnlockResponse](src/Activecampaign/Models/PersonalizationsUnlockResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PersonalizationsResponseRetrieveVariable&gt; RetrieveVariable(RetrieveVariableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve an individual personalization variable

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Personalizations.RetrieveVariable(new RetrieveVariableRequest { VariableId = 1 });
    // TODO: Handle 'response' of type PersonalizationsResponseRetrieveVariable
}
catch (ApiException<RetrieveVariableError> ex)
{
    if (ex.Error.TryGetPersonalizations404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Personalizations404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveVariableRequest](src/Activecampaign/Requests/Personalizations/RetrieveVariableRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PersonalizationsResponseRetrieveVariable](src/Activecampaign/Models/PersonalizationsResponseRetrieveVariable.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveVariableError](src/Activecampaign/Errors/RetrieveVariableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Recipients

> Source: [Recipients](src/Activecampaign/Api/Recipients.cs)

<details>
<summary><code>Task&lt;string&gt; ExportBroadcastRecipients(ExportBroadcastRecipientsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Export recipient data as CSV including full contact records

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Recipients.ExportBroadcastRecipients(new ExportBroadcastRecipientsRequest
    {
        BroadcastId = 1,
        Body = new SmsBroadcastsRecipientsExportRequest(),
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExportBroadcastRecipientsRequest](src/Activecampaign/Requests/Recipients/ExportBroadcastRecipientsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RecipientsResponse&gt; GetBroadcastRecipients(GetBroadcastRecipientsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fetch all contacts who were sent a specific broadcast

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Recipients.GetBroadcastRecipients(new GetBroadcastRecipientsRequest
    {
        BroadcastId = 1,
    });
    // TODO: Handle 'response' of type RecipientsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBroadcastRecipientsRequest](src/Activecampaign/Requests/Recipients/GetBroadcastRecipientsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RecipientsResponse](src/Activecampaign/Models/RecipientsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SavedResponses

> Source: [SavedResponses](src/Activecampaign/Api/SavedResponses.cs)

<details>
<summary><code>Task&lt;SavedResponsesResponseGetASavedresponse&gt; GetASavedresponse(GetASavedresponseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SavedResponses.GetASavedresponse(new GetASavedresponseRequest { Id = 1 });
    // TODO: Handle 'response' of type SavedResponsesResponseGetASavedresponse
}
catch (ApiException<GetASavedresponseError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetASavedresponseRequest](src/Activecampaign/Requests/SavedResponses/GetASavedresponseRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SavedResponsesResponseGetASavedresponse](src/Activecampaign/Models/SavedResponsesResponseGetASavedresponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetASavedresponseError](src/Activecampaign/Errors/GetASavedresponseError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SavedResponsesResponseListAllSavedResponses&gt; ListAllSavedResponses(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SavedResponses.ListAllSavedResponses();
    // TODO: Handle 'response' of type SavedResponsesResponseListAllSavedResponses
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SavedResponsesResponseListAllSavedResponses](src/Activecampaign/Models/SavedResponsesResponseListAllSavedResponses.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; RetrieveASavedresponse(RetrieveASavedresponseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SavedResponses.RetrieveASavedresponse(new RetrieveASavedresponseRequest { Id = 1 });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RetrieveASavedresponseError> ex)
{
    if (ex.Error.TryGetSavedResponses404ErrorRetrieveASavedresponse(out var error))
    {
        // TODO: Handle 'error' of type SavedResponses404ErrorRetrieveASavedresponse
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveASavedresponseRequest](src/Activecampaign/Requests/SavedResponses/RetrieveASavedresponseRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveASavedresponseError](src/Activecampaign/Errors/RetrieveASavedresponseError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SavedResponsesResponse&gt; SavedResponsesInvoke(SavedResponsesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SavedResponses.SavedResponsesInvoke(new SavedResponsesOperationRequest
    {
        Body = new SavedResponsesRequest
        {
            SavedResponse = new SavedResponse
            {
                Title = "Response Title",
                Subject = "Response Subject",
                Body = "Response Body",
            },
        },
    });
    // TODO: Handle 'response' of type SavedResponsesResponse
}
catch (ApiException<SavedResponsesError> ex)
{
    if (ex.Error.TryGetSavedResponses422ErrorSavedResponses(out var error))
    {
        // TODO: Handle 'error' of type SavedResponses422ErrorSavedResponses
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SavedResponsesOperationRequest](src/Activecampaign/Requests/SavedResponses/SavedResponsesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SavedResponsesResponse](src/Activecampaign/Models/SavedResponsesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[SavedResponsesError](src/Activecampaign/Errors/SavedResponsesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SavedResponsesResponseUpdateASavedResponse&gt; UpdateASavedResponse(UpdateASavedResponseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SavedResponses.UpdateASavedResponse(new UpdateASavedResponseRequest
    {
        Id = 1,
        Body = new SavedResponsesRequestUpdateASavedResponse
        {
            SavedResponse = new SavedResponseSavedResponsesRequest
            {
                Title = "Response title",
                Subject = "Response subject",
                Body = "Response body",
            },
        },
    });
    // TODO: Handle 'response' of type SavedResponsesResponseUpdateASavedResponse
}
catch (ApiException<UpdateASavedResponseError> ex)
{
    if (ex.Error.TryGetSavedResponses422ErrorUpdateASavedResponseModel(out var error))
    {
        // TODO: Handle 'error' of type SavedResponses422ErrorUpdateASavedResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateASavedResponseRequest](src/Activecampaign/Requests/SavedResponses/UpdateASavedResponseRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SavedResponsesResponseUpdateASavedResponse](src/Activecampaign/Models/SavedResponsesResponseUpdateASavedResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[UpdateASavedResponseError](src/Activecampaign/Errors/UpdateASavedResponseError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SavedSegmentSummaries

> Source: [SavedSegmentSummaries](src/Activecampaign/Api/SavedSegmentSummaries.cs)

<details>
<summary><code>Task&lt;SegmentSummaryRootDoWithData&gt; GetSavedSegmentSummaries(GetSavedSegmentSummariesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SavedSegmentSummaries.GetSavedSegmentSummaries(new GetSavedSegmentSummariesRequest
    {
        Page = 1,
        PageSize = 10,
    });
    // TODO: Handle 'response' of type SegmentSummaryRootDoWithData
}
catch (ApiException<GetSavedSegmentSummariesError> ex)
{
    if (ex.Error.TryGetSegmentSummaryRootDo(out var error))
    {
        // TODO: Handle 'error' of type SegmentSummaryRootDo
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSavedSegmentSummariesRequest](src/Activecampaign/Requests/SavedSegmentSummaries/GetSavedSegmentSummariesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SegmentSummaryRootDoWithData](src/Activecampaign/Models/SegmentSummaryRootDoWithData.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetSavedSegmentSummariesError](src/Activecampaign/Errors/GetSavedSegmentSummariesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SegmentSummaryRootDoWithData&gt; GetSavedSegmentSummariesById(GetSavedSegmentSummariesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SavedSegmentSummaries.GetSavedSegmentSummariesById(
        new GetSavedSegmentSummariesByIdRequest { SegmentId = "1ab85f0e-3b5c-4a35-bc07-242c68a7d195132" });
    // TODO: Handle 'response' of type SegmentSummaryRootDoWithData
}
catch (ApiException<GetSavedSegmentSummariesByIdError> ex)
{
    if (ex.Error.TryGetSegmentSummaryRootDo(out var error))
    {
        // TODO: Handle 'error' of type SegmentSummaryRootDo
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSavedSegmentSummariesByIdRequest](src/Activecampaign/Requests/SavedSegmentSummaries/GetSavedSegmentSummariesByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SegmentSummaryRootDoWithData](src/Activecampaign/Models/SegmentSummaryRootDoWithData.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetSavedSegmentSummariesByIdError](src/Activecampaign/Errors/GetSavedSegmentSummariesByIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Scores

> Source: [Scores](src/Activecampaign/Api/Scores.cs)

<details>
<summary><code>Task&lt;ScoresResponseListAllScores&gt; ListAllScores(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scores.ListAllScores();
    // TODO: Handle 'response' of type ScoresResponseListAllScores
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ScoresResponseListAllScores](src/Activecampaign/Models/ScoresResponseListAllScores.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ScoresResponse&gt; RetrieveAScore(RetrieveAScoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scores.RetrieveAScore(new RetrieveAScoreRequest { Id = 1 });
    // TODO: Handle 'response' of type ScoresResponse
}
catch (ApiException<RetrieveAScoreError> ex)
{
    if (ex.Error.TryGetScores404ErrorRetrieveAScore(out var error))
    {
        // TODO: Handle 'error' of type Scores404ErrorRetrieveAScore
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveAScoreRequest](src/Activecampaign/Requests/Scores/RetrieveAScoreRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ScoresResponse](src/Activecampaign/Models/ScoresResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveAScoreError](src/Activecampaign/Errors/RetrieveAScoreError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Segments

> Source: [Segments](src/Activecampaign/Api/Segments.cs)

<details>
<summary><code>Task&lt;RootSuccessDo&gt; CreateSegment(CreateSegmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The Segment JSON structure is extremely flexible; Only segments that are supported by the segment-builder are guaranteed to work as expected. Specific Condition types only support a subset of FieldDO and AggregateDO options. Please refer to your account's /app/segments/segment-builder page to verify what Segment JSON configurations are possible.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Segments.CreateSegment(new CreateSegmentRequest { Body = new RootSuccessDo() });
    // TODO: Handle 'response' of type RootSuccessDo
}
catch (ApiException<CreateSegmentError> ex)
{
    if (ex.Error.TryGetRootErrorDo(out var error))
    {
        // TODO: Handle 'error' of type RootErrorDo
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSegmentRequest](src/Activecampaign/Requests/Segments/CreateSegmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RootSuccessDo](src/Activecampaign/Models/RootSuccessDo.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateSegmentError](src/Activecampaign/Errors/CreateSegmentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RootSuccessDo&gt; DeleteSegment(DeleteSegmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Segments.DeleteSegment(new DeleteSegmentRequest
    {
        SegmentId = "1ab85f0e-3b5c-4a35-bc07-242c68a7d195132",
    });
    // TODO: Handle 'response' of type RootSuccessDo
}
catch (ApiException<DeleteSegmentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSegmentRequest](src/Activecampaign/Requests/Segments/DeleteSegmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RootSuccessDo](src/Activecampaign/Models/RootSuccessDo.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteSegmentError](src/Activecampaign/Errors/DeleteSegmentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RootSuccessDo&gt; GetSegmentHistoric(GetSegmentHistoricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a Segment as it existed at the given point in time. Only segments with non-numeric SegmentIds are supported

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Segments.GetSegmentHistoric(new GetSegmentHistoricRequest
    {
        SegmentId = "1ab85f0e-3b5c-4a35-bc07-242c68a7d195",
        Timestamp = 1752701788081L,
    });
    // TODO: Handle 'response' of type RootSuccessDo
}
catch (ApiException<GetSegmentHistoricError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSegmentHistoricRequest](src/Activecampaign/Requests/Segments/GetSegmentHistoricRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RootSuccessDo](src/Activecampaign/Models/RootSuccessDo.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetSegmentHistoricError](src/Activecampaign/Errors/GetSegmentHistoricError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RootSuccessDo&gt; RetrieveSegment(RetrieveSegmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Segments.RetrieveSegment(new RetrieveSegmentRequest
    {
        SegmentId = "1ab85f0e-3b5c-4a35-bc07-242c68a7d195132",
    });
    // TODO: Handle 'response' of type RootSuccessDo
}
catch (ApiException<RetrieveSegmentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveSegmentRequest](src/Activecampaign/Requests/Segments/RetrieveSegmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RootSuccessDo](src/Activecampaign/Models/RootSuccessDo.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveSegmentError](src/Activecampaign/Errors/RetrieveSegmentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RootSuccessDo&gt; SegmentRevertToHistory(SegmentRevertToHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Revert a segment to how it looked at a specific point in time. Only segments with non-numeric SegmentIds are supported

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Segments.SegmentRevertToHistory(new SegmentRevertToHistoryRequest
    {
        SegmentId = "1ab85f0e-3b5c-4a35-bc07-242c68a7d195",
        Timestamp = 1752701788081L,
    });
    // TODO: Handle 'response' of type RootSuccessDo
}
catch (ApiException<SegmentRevertToHistoryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SegmentRevertToHistoryRequest](src/Activecampaign/Requests/Segments/SegmentRevertToHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RootSuccessDo](src/Activecampaign/Models/RootSuccessDo.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[SegmentRevertToHistoryError](src/Activecampaign/Errors/SegmentRevertToHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RootSuccessDo&gt; UpdateSegment(UpdateSegmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Segments.UpdateSegment(new UpdateSegmentRequest
    {
        SegmentId = "some example string",
        Body = new RootSuccessDo(),
    });
    // TODO: Handle 'response' of type RootSuccessDo
}
catch (ApiException<UpdateSegmentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSegmentRequest](src/Activecampaign/Requests/Segments/UpdateSegmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RootSuccessDo](src/Activecampaign/Models/RootSuccessDo.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[UpdateSegmentError](src/Activecampaign/Errors/UpdateSegmentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SiteTrackingApi

> Source: [SiteTrackingApi](src/Activecampaign/Api/SiteTrackingApi.cs)

<details>
<summary><code>Task&lt;SiteTrackingResponse&gt; EnableDisableSiteTracking(EnableDisableSiteTrackingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enable or disable site tracking

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SiteTrackingApi.EnableDisableSiteTracking(new EnableDisableSiteTrackingRequest
    {
        Body = new SiteTrackingRequest { SiteTracking = new SiteTrackingSiteTrackingRequest { Enabled = true } },
    });
    // TODO: Handle 'response' of type SiteTrackingResponse
}
catch (ApiException<EnableDisableSiteTrackingError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EnableDisableSiteTrackingRequest](src/Activecampaign/Requests/SiteTrackingApi/EnableDisableSiteTrackingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SiteTrackingResponse](src/Activecampaign/Models/SiteTrackingResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[EnableDisableSiteTrackingError](src/Activecampaign/Errors/EnableDisableSiteTrackingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; RetrieveSiteTrackingCode(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get site tracking code

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SiteTrackingApi.RetrieveSiteTrackingCode();
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<RetrieveSiteTrackingCodeError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveSiteTrackingCodeError](src/Activecampaign/Errors/RetrieveSiteTrackingCodeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SiteTrackingResponse&gt; RetrieveSiteTrackingStatus(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get site tracking status (enabled or disabled)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SiteTrackingApi.RetrieveSiteTrackingStatus();
    // TODO: Handle 'response' of type SiteTrackingResponse
}
catch (ApiException<RetrieveSiteTrackingStatusError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SiteTrackingResponse](src/Activecampaign/Models/SiteTrackingResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveSiteTrackingStatusError](src/Activecampaign/Errors/RetrieveSiteTrackingStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/Activecampaign/Api/Tags.cs)

<details>
<summary><code>Task&lt;TagsResponse&gt; CreateANewTag(CreateANewTagRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.CreateANewTag(new CreateANewTagRequest
    {
        Body = new TagsRequest
        {
            Tag = new TagActiveCampaignApiV3TagsApi
            {
                Tag = "My Tag",
                TagType = "contact",
                Description = "Description",
            },
        },
    });
    // TODO: Handle 'response' of type TagsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateANewTagRequest](src/Activecampaign/Requests/Tags/CreateANewTagRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TagsResponse](src/Activecampaign/Models/TagsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteATag(DeleteATagRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.DeleteATag(new DeleteATagRequest { Id = 1 });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteATagError> ex)
{
    if (ex.Error.TryGetTags404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Tags404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteATagRequest](src/Activecampaign/Requests/Tags/DeleteATagRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteATagError](src/Activecampaign/Errors/DeleteATagError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TagsResponseRetrieveATag&gt; RetrieveATag(RetrieveATagRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.RetrieveATag(new RetrieveATagRequest { Id = 1 });
    // TODO: Handle 'response' of type TagsResponseRetrieveATag
}
catch (ApiException<RetrieveATagError> ex)
{
    if (ex.Error.TryGetTags404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Tags404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveATagRequest](src/Activecampaign/Requests/Tags/RetrieveATagRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TagsResponseRetrieveATag](src/Activecampaign/Models/TagsResponseRetrieveATag.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveATagError](src/Activecampaign/Errors/RetrieveATagError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TagsResponseRetrieveAllTags&gt; RetrieveAllTags(RetrieveAllTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.RetrieveAllTags(new RetrieveAllTagsRequest());
    // TODO: Handle 'response' of type TagsResponseRetrieveAllTags
}
catch (ApiException<RetrieveAllTagsError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveAllTagsRequest](src/Activecampaign/Requests/Tags/RetrieveAllTagsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TagsResponseRetrieveAllTags](src/Activecampaign/Models/TagsResponseRetrieveAllTags.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveAllTagsError](src/Activecampaign/Errors/RetrieveAllTagsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TagsResponse&gt; UpdateATag(UpdateATagRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UpdateATag(new UpdateATagRequest
    {
        Id = 1,
        Body = new TagsRequestUpdateATag
        {
            Tag = new TagTagsRequest { Tag = "My Tag", TagType = "contact", Description = "Description" },
        },
    });
    // TODO: Handle 'response' of type TagsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateATagRequest](src/Activecampaign/Requests/Tags/UpdateATagRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TagsResponse](src/Activecampaign/Models/TagsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tasks

> Source: [Tasks](src/Activecampaign/Api/Tasks.cs)

<details>
<summary><code>Task&lt;TaskOutcomesResponse&gt; CreateATaskOutcome(CreateATaskOutcomeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new task outcome

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.CreateATaskOutcome(new CreateATaskOutcomeRequest());
    // TODO: Handle 'response' of type TaskOutcomesResponse
}
catch (ApiException<CreateATaskOutcomeError> ex)
{
    if (ex.Error.TryGetTaskOutcomes422ErrorCreateATaskOutcome(out var error))
    {
        // TODO: Handle 'error' of type TaskOutcomes422ErrorCreateATaskOutcome
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateATaskOutcomeRequest](src/Activecampaign/Requests/Tasks/CreateATaskOutcomeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TaskOutcomesResponse](src/Activecampaign/Models/TaskOutcomesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateATaskOutcomeError](src/Activecampaign/Errors/CreateATaskOutcomeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TasktypeOutcomeRelsResponse&gt; CreateATaskOutcome1(CreateATaskOutcome1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new task type

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.CreateATaskOutcome1(new CreateATaskOutcome1Request());
    // TODO: Handle 'response' of type TasktypeOutcomeRelsResponse
}
catch (ApiException<CreateATaskOutcome1Error> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateATaskOutcome1Request](src/Activecampaign/Requests/Tasks/CreateATaskOutcome1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TasktypeOutcomeRelsResponse](src/Activecampaign/Models/TasktypeOutcomeRelsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateATaskOutcome1Error](src/Activecampaign/Errors/CreateATaskOutcome1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; CreateATaskReminder(CreateATaskReminderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new task reminder

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.CreateATaskReminder(new CreateATaskReminderRequest());
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<CreateATaskReminderError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateATaskReminderRequest](src/Activecampaign/Requests/Tasks/CreateATaskReminderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateATaskReminderError](src/Activecampaign/Errors/CreateATaskReminderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteATaskOutcome(DeleteATaskOutcomeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an existing task outcome

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.DeleteATaskOutcome(new DeleteATaskOutcomeRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteATaskOutcomeError> ex)
{
    if (ex.Error.TryGetTaskOutccomes404ErrorDeleteATaskOutcome(out var error))
    {
        // TODO: Handle 'error' of type TaskOutccomes404ErrorDeleteATaskOutcome
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteATaskOutcomeRequest](src/Activecampaign/Requests/Tasks/DeleteATaskOutcomeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteATaskOutcomeError](src/Activecampaign/Errors/DeleteATaskOutcomeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteATaskTypeOutcomeRelation(DeleteATaskTypeOutcomeRelationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an existing task type - outcome relation

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.DeleteATaskTypeOutcomeRelation(new DeleteATaskTypeOutcomeRelationRequest
    {
        Id = 1,
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteATaskTypeOutcomeRelationError> ex)
{
    if (ex.Error.TryGetTasktypeOutcomeRels404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type TasktypeOutcomeRels404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteATaskTypeOutcomeRelationRequest](src/Activecampaign/Requests/Tasks/DeleteATaskTypeOutcomeRelationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteATaskTypeOutcomeRelationError](src/Activecampaign/Errors/DeleteATaskTypeOutcomeRelationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TaskOutcomesResponseListAllTaskOutcomes&gt; ListAllTaskOutcomes(ListAllTaskOutcomesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve all existing task outcomes

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.ListAllTaskOutcomes(new ListAllTaskOutcomesRequest());
    // TODO: Handle 'response' of type TaskOutcomesResponseListAllTaskOutcomes
}
catch (ApiException<ListAllTaskOutcomesError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAllTaskOutcomesRequest](src/Activecampaign/Requests/Tasks/ListAllTaskOutcomesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TaskOutcomesResponseListAllTaskOutcomes](src/Activecampaign/Models/TaskOutcomesResponseListAllTaskOutcomes.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[ListAllTaskOutcomesError](src/Activecampaign/Errors/ListAllTaskOutcomesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TasktypeOutcomeRelsResponseListAllTaskTypeOutcomeRelations&gt; ListAllTaskTypeOutcomeRelations(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve all existing task type - outcome relations

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.ListAllTaskTypeOutcomeRelations();
    // TODO: Handle 'response' of type TasktypeOutcomeRelsResponseListAllTaskTypeOutcomeRelations
}
catch (ApiException<ListAllTaskTypeOutcomeRelationsError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TasktypeOutcomeRelsResponseListAllTaskTypeOutcomeRelations](src/Activecampaign/Models/TasktypeOutcomeRelsResponseListAllTaskTypeOutcomeRelations.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[ListAllTaskTypeOutcomeRelationsError](src/Activecampaign/Errors/ListAllTaskTypeOutcomeRelationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TaskOutcomesResponseRetrieveATaskOutcome&gt; RetrieveATaskOutcome(RetrieveATaskOutcomeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve an existing task outcome

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.RetrieveATaskOutcome(new RetrieveATaskOutcomeRequest { Id = 1 });
    // TODO: Handle 'response' of type TaskOutcomesResponseRetrieveATaskOutcome
}
catch (ApiException<RetrieveATaskOutcomeError> ex)
{
    if (ex.Error.TryGetTaskOutcomes404ErrorRetrieveATaskOutcome(out var error))
    {
        // TODO: Handle 'error' of type TaskOutcomes404ErrorRetrieveATaskOutcome
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveATaskOutcomeRequest](src/Activecampaign/Requests/Tasks/RetrieveATaskOutcomeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TaskOutcomesResponseRetrieveATaskOutcome](src/Activecampaign/Models/TaskOutcomesResponseRetrieveATaskOutcome.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveATaskOutcomeError](src/Activecampaign/Errors/RetrieveATaskOutcomeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TasktypeOutcomeRelsResponseRetrieveATaskTypeOutcomeRelation&gt; RetrieveATaskTypeOutcomeRelation(RetrieveATaskTypeOutcomeRelationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve an existing task type - outcome relation

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.RetrieveATaskTypeOutcomeRelation(new RetrieveATaskTypeOutcomeRelationRequest
    {
        Id = 1,
    });
    // TODO: Handle 'response' of type TasktypeOutcomeRelsResponseRetrieveATaskTypeOutcomeRelation
}
catch (ApiException<RetrieveATaskTypeOutcomeRelationError> ex)
{
    if (ex.Error.TryGetTasktypeOutcomeRels404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type TasktypeOutcomeRels404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveATaskTypeOutcomeRelationRequest](src/Activecampaign/Requests/Tasks/RetrieveATaskTypeOutcomeRelationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TasktypeOutcomeRelsResponseRetrieveATaskTypeOutcomeRelation](src/Activecampaign/Models/TasktypeOutcomeRelsResponseRetrieveATaskTypeOutcomeRelation.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveATaskTypeOutcomeRelationError](src/Activecampaign/Errors/RetrieveATaskTypeOutcomeRelationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TaskOutccomesResponse&gt; UpdateATaskOutcome(UpdateATaskOutcomeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an existing task outcome

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.UpdateATaskOutcome(new UpdateATaskOutcomeRequest { Id = 1 });
    // TODO: Handle 'response' of type TaskOutccomesResponse
}
catch (ApiException<UpdateATaskOutcomeError> ex)
{
    if (ex.Error.TryGetTaskOutccomes422ErrorUpdateATaskOutcome(out var error))
    {
        // TODO: Handle 'error' of type TaskOutccomes422ErrorUpdateATaskOutcome
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateATaskOutcomeRequest](src/Activecampaign/Requests/Tasks/UpdateATaskOutcomeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TaskOutccomesResponse](src/Activecampaign/Models/TaskOutccomesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[UpdateATaskOutcomeError](src/Activecampaign/Errors/UpdateATaskOutcomeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TasktypeOutcomeRelsResponseUpdateATaskOutcome1&gt; UpdateATaskOutcome1(UpdateATaskOutcome1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an existing task type

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.UpdateATaskOutcome1(new UpdateATaskOutcome1Request
    {
        Id = 1,
        Body = new TasktypeOutcomeRelsRequestUpdateATaskOutcome1(),
    });
    // TODO: Handle 'response' of type TasktypeOutcomeRelsResponseUpdateATaskOutcome1
}
catch (ApiException<UpdateATaskOutcome1Error> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateATaskOutcome1Request](src/Activecampaign/Requests/Tasks/UpdateATaskOutcome1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TasktypeOutcomeRelsResponseUpdateATaskOutcome1](src/Activecampaign/Models/TasktypeOutcomeRelsResponseUpdateATaskOutcome1.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[UpdateATaskOutcome1Error](src/Activecampaign/Errors/UpdateATaskOutcome1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## TemplateApi

> Source: [TemplateApi](src/Activecampaign/Api/TemplateApi.cs)

<details>
<summary><code>Task&lt;TemplateShareResponse&gt; CreateShareableCampaignTemplateLink(CreateShareableCampaignTemplateLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a shareable link to a campaign template

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TemplateApi.CreateShareableCampaignTemplateLink(
        new CreateShareableCampaignTemplateLinkRequest());
    // TODO: Handle 'response' of type TemplateShareResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateShareableCampaignTemplateLinkRequest](src/Activecampaign/Requests/TemplateApi/CreateShareableCampaignTemplateLinkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TemplateShareResponse](src/Activecampaign/Models/AnyOf/TemplateShareResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Templates

> Source: [Templates](src/Activecampaign/Api/Templates.cs)

<details>
<summary><code>Task DeleteWhatsAppTemplate(DeleteWhatsAppTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a WhatsApp Template by Id.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Templates.DeleteWhatsAppTemplate(new DeleteWhatsAppTemplateRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteWhatsAppTemplateRequest](src/Activecampaign/Requests/Templates/DeleteWhatsAppTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;WhatsAppTemplateRead&gt; GetWhatsAppTemplate(GetWhatsAppTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a WhatsApp Template by Id.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Templates.GetWhatsAppTemplate(new GetWhatsAppTemplateRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type WhatsAppTemplateRead
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWhatsAppTemplateRequest](src/Activecampaign/Requests/Templates/GetWhatsAppTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[WhatsAppTemplateRead](src/Activecampaign/Models/WhatsAppTemplateRead.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PaginatedWhatsAppTemplateSimpleReadList&gt; ListWhatsAppTemplates(ListWhatsAppTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists WhatsApp Templates. You can search with the `name` and `status` fields using the `?seach=my-template-name` query parameter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Templates.ListWhatsAppTemplates(new ListWhatsAppTemplatesRequest());
    // TODO: Handle 'response' of type PaginatedWhatsAppTemplateSimpleReadList
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListWhatsAppTemplatesRequest](src/Activecampaign/Requests/Templates/ListWhatsAppTemplatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedWhatsAppTemplateSimpleReadList](src/Activecampaign/Models/PaginatedWhatsAppTemplateSimpleReadList.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;WhatsAppTemplateSendPublicResponse&gt; SendAWhatsAppTemplateMessage(SendAWhatsAppTemplateMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Send a single WhatsApp message: select a template to use and call our endpoint with the recipient phone number and the variables the template needs. That's it!

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Templates.SendAWhatsAppTemplateMessage(new SendAWhatsAppTemplateMessageRequest
    {
        Id = Guid.Parse("a3ff7ee5-0c11-49e2-a0d6-7e316626f7b1"),
        Phone = "some example string",
    });
    // TODO: Handle 'response' of type WhatsAppTemplateSendPublicResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SendAWhatsAppTemplateMessageRequest](src/Activecampaign/Requests/Templates/SendAWhatsAppTemplateMessageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[WhatsAppTemplateSendPublicResponse](src/Activecampaign/Models/WhatsAppTemplateSendPublicResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;WhatsAppTemplateRead&gt; ChannelsWhatsappTemplateUpdate(ChannelsWhatsappTemplateUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update a WhatsApp Template by Id.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Templates.ChannelsWhatsappTemplateUpdate(new ChannelsWhatsappTemplateUpdateRequest
    {
        IdTemplate = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Name = "some example string",
        Language = LanguageEnum.Af,
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Category = CategoryEnum.AccountUpdate,
        Channel = new SimpleChannel { Id = 1, ChannelId = "some example string" },
    });
    // TODO: Handle 'response' of type WhatsAppTemplateRead
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ChannelsWhatsappTemplateUpdateRequest](src/Activecampaign/Requests/Templates/ChannelsWhatsappTemplateUpdateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[WhatsAppTemplateRead](src/Activecampaign/Models/WhatsAppTemplateRead.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TemplatesResponse&gt; RetrieveATemplate(RetrieveATemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Templates.RetrieveATemplate(new RetrieveATemplateRequest { Id = 1 });
    // TODO: Handle 'response' of type TemplatesResponse
}
catch (ApiException<RetrieveATemplateError> ex)
{
    if (ex.Error.TryGetTemplates404ErrorRetrieveATemplate(out var error))
    {
        // TODO: Handle 'error' of type Templates404ErrorRetrieveATemplate
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveATemplateRequest](src/Activecampaign/Requests/Templates/RetrieveATemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TemplatesResponse](src/Activecampaign/Models/TemplatesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RetrieveATemplateError](src/Activecampaign/Errors/RetrieveATemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Users

> Source: [Users](src/Activecampaign/Api/Users.cs)

<details>
<summary><code>Task&lt;UsersResponse&gt; CreateUser(CreateUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new user

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.CreateUser(new CreateUserRequest
    {
        Body = new UsersRequest
        {
            User = new User
            {
                Username = "jdoe",
                Email = "johndoe@example.com",
                FirstName = "John",
                LastName = "Doe",
                Group = 4,
                Password = "myPa$$w0rd",
            },
        },
    });
    // TODO: Handle 'response' of type UsersResponse
}
catch (ApiException<CreateUserError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateUserRequest](src/Activecampaign/Requests/Users/CreateUserRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UsersResponse](src/Activecampaign/Models/UsersResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[CreateUserError](src/Activecampaign/Errors/CreateUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteUser(DeleteUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an existing user

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.DeleteUser(new DeleteUserRequest { Id = 1 });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteUserError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteUserRequest](src/Activecampaign/Requests/Users/DeleteUserRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[DeleteUserError](src/Activecampaign/Errors/DeleteUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UsersResponseGetUser&gt; GetUser(GetUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve an existing user

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.GetUser(new GetUserRequest { Id = 1 });
    // TODO: Handle 'response' of type UsersResponseGetUser
}
catch (ApiException<GetUserError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetUserRequest](src/Activecampaign/Requests/Users/GetUserRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UsersResponseGetUser](src/Activecampaign/Models/UsersResponseGetUser.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetUserError](src/Activecampaign/Errors/GetUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UsersEmailResponse&gt; GetUserEmail(GetUserEmailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve an existing user by looking up their email address

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.GetUserEmail(new GetUserEmailRequest { Email = "some example string" });
    // TODO: Handle 'response' of type UsersEmailResponse
}
catch (ApiException<GetUserEmailError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetUserEmailRequest](src/Activecampaign/Requests/Users/GetUserEmailRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UsersEmailResponse](src/Activecampaign/Models/UsersEmailResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetUserEmailError](src/Activecampaign/Errors/GetUserEmailError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UsersMeResponse&gt; GetUserLoggedin(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve the logged-in user

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.GetUserLoggedin();
    // TODO: Handle 'response' of type UsersMeResponse
}
catch (ApiException<GetUserLoggedinError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UsersMeResponse](src/Activecampaign/Models/UsersMeResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetUserLoggedinError](src/Activecampaign/Errors/GetUserLoggedinError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UsersUsernameResponse&gt; GetUserUsername(GetUserUsernameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve an existing user by looking up their username

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.GetUserUsername(new GetUserUsernameRequest { Username = "some example string" });
    // TODO: Handle 'response' of type UsersUsernameResponse
}
catch (ApiException<GetUserUsernameError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetUserUsernameRequest](src/Activecampaign/Requests/Users/GetUserUsernameRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UsersUsernameResponse](src/Activecampaign/Models/UsersUsernameResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetUserUsernameError](src/Activecampaign/Errors/GetUserUsernameError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UsersResponseListAllUsers&gt; ListAllUsers(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all existing users

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.ListAllUsers();
    // TODO: Handle 'response' of type UsersResponseListAllUsers
}
catch (ApiException<ListAllUsersError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UsersResponseListAllUsers](src/Activecampaign/Models/UsersResponseListAllUsers.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[ListAllUsersError](src/Activecampaign/Errors/ListAllUsersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UsersResponseUpdateUser&gt; UpdateUser(UpdateUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an existing user

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.UpdateUser(new UpdateUserRequest { Id = 1 });
    // TODO: Handle 'response' of type UsersResponseUpdateUser
}
catch (ApiException<UpdateUserError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateUserRequest](src/Activecampaign/Requests/Users/UpdateUserRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UsersResponseUpdateUser](src/Activecampaign/Models/UsersResponseUpdateUser.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[UpdateUserError](src/Activecampaign/Errors/UpdateUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## WebhooksApi

> Source: [WebhooksApi](src/Activecampaign/Api/WebhooksApi.cs)

<details>
<summary><code>Task&lt;WebhooksResponse&gt; CreateWebhook(CreateWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new webhook

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.CreateWebhook(new CreateWebhookRequest
    {
        Body = new WebhooksRequest
        {
            Webhook = new Webhook
            {
                Name = "My Hook",
                Url = "http://example.com/my-hook",
                Events = ["subscribe", "unsubscribe", "sent"],
                Sources = ["public", "system"],
            },
        },
    });
    // TODO: Handle 'response' of type WebhooksResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateWebhookRequest](src/Activecampaign/Requests/WebhooksApi/CreateWebhookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[WebhooksResponse](src/Activecampaign/Models/WebhooksResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteWebhook(DeleteWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an existing webhook

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.DeleteWebhook(new DeleteWebhookRequest { Id = 1 });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteWebhookRequest](src/Activecampaign/Requests/WebhooksApi/DeleteWebhookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;WebhookEventsResponse&gt; GetAListOfWebhookEvents(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all available webhook events

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.GetAListOfWebhookEvents();
    // TODO: Handle 'response' of type WebhookEventsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[WebhookEventsResponse](src/Activecampaign/Models/WebhookEventsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; GetAListOfWebhooks(GetAListOfWebhooksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all existing webhooks

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.GetAListOfWebhooks(new GetAListOfWebhooksRequest());
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<GetAListOfWebhooksError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAListOfWebhooksRequest](src/Activecampaign/Requests/WebhooksApi/GetAListOfWebhooksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[GetAListOfWebhooksError](src/Activecampaign/Errors/GetAListOfWebhooksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;WebhooksResponse&gt; GetWebhook(GetWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve an existing webhook

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.GetWebhook(new GetWebhookRequest { Id = 1 });
    // TODO: Handle 'response' of type WebhooksResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWebhookRequest](src/Activecampaign/Requests/WebhooksApi/GetWebhookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[WebhooksResponse](src/Activecampaign/Models/WebhooksResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Activecampaign/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;WebhooksResponse&gt; UpdateWebhook(UpdateWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an existing webhook

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.UpdateWebhook(new UpdateWebhookRequest
    {
        Id = 1,
        Body = new WebhooksRequestUpdateWebhook
        {
            Webhook = new WebhookWebhooksRequest
            {
                Name = "My Hook",
                Url = "http://example.com/my-hook",
                Events = ["subscribe", "unsubscribe", "sent"],
                Sources = ["public", "system"],
            },
        },
    });
    // TODO: Handle 'response' of type WebhooksResponse
}
catch (ApiException<UpdateWebhookError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateWebhookRequest](src/Activecampaign/Requests/WebhooksApi/UpdateWebhookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[WebhooksResponse](src/Activecampaign/Models/WebhooksResponse.cs)</code>

**OnError**: <code>[ApiException](src/Activecampaign/Core/Exceptions/ApiException.cs)&lt;[UpdateWebhookError](src/Activecampaign/Errors/UpdateWebhookError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

