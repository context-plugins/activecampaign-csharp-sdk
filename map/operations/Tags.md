<!-- Generated file — do not edit; regenerated with the SDK. -->

# Tags — operations

Accessor: `client.Tags` · Source: `src/Activecampaign/Api/Tags.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateANewTag

- **Auth**: `options.ApiToken`
- **Signature**: `CreateANewTag(CreateANewTagRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `TagsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateANewTagRequest` | `src/Activecampaign/Requests/Tags/CreateANewTagRequest.cs` |
| `TagsRequest` | `src/Activecampaign/Models/TagsRequest.cs` |
| `TagsResponse` | `src/Activecampaign/Models/TagsResponse.cs` |

### DeleteATag

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteATag(DeleteATagRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteATagError>` — **Case A (typed)**
- **Error accessors**: `TryGetTags404ErrorModel([NotNullWhen(true)] out Tags404ErrorModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteATagRequest` | `src/Activecampaign/Requests/Tags/DeleteATagRequest.cs` |
| `DeleteATagError` | `src/Activecampaign/Errors/DeleteATagError.cs` |
| `Tags404ErrorModel` | `src/Activecampaign/Models/Tags404ErrorModel.cs` |

### RetrieveATag

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveATag(RetrieveATagRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `TagsResponseRetrieveATag`
- **Error**: `ApiException<RetrieveATagError>` — **Case A (typed)**
- **Error accessors**: `TryGetTags404ErrorModel([NotNullWhen(true)] out Tags404ErrorModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveATagRequest` | `src/Activecampaign/Requests/Tags/RetrieveATagRequest.cs` |
| `TagsResponseRetrieveATag` | `src/Activecampaign/Models/TagsResponseRetrieveATag.cs` |
| `RetrieveATagError` | `src/Activecampaign/Errors/RetrieveATagError.cs` |
| `Tags404ErrorModel` | `src/Activecampaign/Models/Tags404ErrorModel.cs` |

### RetrieveAllTags

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveAllTags(RetrieveAllTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `search` ← `Search`, `filters[search][<operator>]` ← `FiltersSearchOperator`, `orders[search]` ← `OrdersSearch`
- **Returns**: `TagsResponseRetrieveAllTags`
- **Error**: `ApiException<RetrieveAllTagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveAllTagsRequest` | `src/Activecampaign/Requests/Tags/RetrieveAllTagsRequest.cs` |
| `OrdersSearch` | `src/Activecampaign/Models/Enums/OrdersSearch.cs` |
| `TagsResponseRetrieveAllTags` | `src/Activecampaign/Models/TagsResponseRetrieveAllTags.cs` |
| `RetrieveAllTagsError` | `src/Activecampaign/Errors/RetrieveAllTagsError.cs` |

### UpdateATag

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateATag(UpdateATagRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `TagsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateATagRequest` | `src/Activecampaign/Requests/Tags/UpdateATagRequest.cs` |
| `TagsRequestUpdateATag` | `src/Activecampaign/Models/TagsRequestUpdateATag.cs` |
| `TagsResponse` | `src/Activecampaign/Models/TagsResponse.cs` |

