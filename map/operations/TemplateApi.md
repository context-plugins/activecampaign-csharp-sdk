<!-- Generated file — do not edit; regenerated with the SDK. -->

# TemplateApi — operations

Accessor: `client.TemplateApi` · Source: `src/Activecampaign/Api/TemplateApi.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateShareableCampaignTemplateLink

- **Server group**: `DefaultV2TemplateApi`
- **Signature**: `CreateShareableCampaignTemplateLink(CreateShareableCampaignTemplateLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `api_key` ← `ApiKey`, `id` ← `Id`
- **Returns**: `TemplateShareResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateShareableCampaignTemplateLinkRequest` | `src/Activecampaign/Requests/TemplateApi/CreateShareableCampaignTemplateLinkRequest.cs` |
| `TemplateShareResponse` | `src/Activecampaign/Models/AnyOf/TemplateShareResponse.cs` |

