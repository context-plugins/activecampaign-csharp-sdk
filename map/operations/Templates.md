<!-- Generated file — do not edit; regenerated with the SDK. -->

# Templates — operations

Accessor: `client.Templates` · Source: `src/Activecampaign/Api/Templates.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ChannelsWhatsappTemplateUpdate

- **Server group**: `DefaultWhatsAppConversationsApi`
- **Auth**: `options.TokenAuth`
- **Signature**: `ChannelsWhatsappTemplateUpdate(ChannelsWhatsappTemplateUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdTemplate`, `Name`, `Language`, `Id`, `Category`, `Channel`
- **Returns**: `WhatsAppTemplateRead`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ChannelsWhatsappTemplateUpdateRequest` | `src/Activecampaign/Requests/Templates/ChannelsWhatsappTemplateUpdateRequest.cs` |
| `LanguageEnum` | `src/Activecampaign/Models/Enums/LanguageEnum.cs` |
| `CategoryEnum` | `src/Activecampaign/Models/Enums/CategoryEnum.cs` |
| `SimpleChannel` | `src/Activecampaign/Models/SimpleChannel.cs` |
| `WhatsAppTemplateStatusEnum` | `src/Activecampaign/Models/Enums/WhatsAppTemplateStatusEnum.cs` |
| `WhatsAppTemplateRead` | `src/Activecampaign/Models/WhatsAppTemplateRead.cs` |

### DeleteWhatsAppTemplate

- **Server group**: `DefaultWhatsAppConversationsApi`
- **Auth**: `options.TokenAuth`
- **Signature**: `DeleteWhatsAppTemplate(DeleteWhatsAppTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteWhatsAppTemplateRequest` | `src/Activecampaign/Requests/Templates/DeleteWhatsAppTemplateRequest.cs` |

### GetWhatsAppTemplate

- **Server group**: `DefaultWhatsAppConversationsApi`
- **Auth**: `options.TokenAuth`
- **Signature**: `GetWhatsAppTemplate(GetWhatsAppTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `WhatsAppTemplateRead`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetWhatsAppTemplateRequest` | `src/Activecampaign/Requests/Templates/GetWhatsAppTemplateRequest.cs` |
| `WhatsAppTemplateRead` | `src/Activecampaign/Models/WhatsAppTemplateRead.cs` |

### ListWhatsAppTemplates

- **Server group**: `DefaultWhatsAppConversationsApi`
- **Auth**: `options.TokenAuth`
- **Signature**: `ListWhatsAppTemplates(ListWhatsAppTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `category` ← `Category`, `category__in` ← `CategoryIn` (comma-separated), `channel` ← `Channel`, `channel__in` ← `ChannelIn` (comma-separated), `ordering` ← `Ordering`, `page` ← `Page`, `page_size` ← `PageSize`, `search` ← `Search`, `status` ← `Status`, `status__in` ← `StatusIn` (comma-separated)
- **Returns**: `PaginatedWhatsAppTemplateSimpleReadList`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListWhatsAppTemplatesRequest` | `src/Activecampaign/Requests/Templates/ListWhatsAppTemplatesRequest.cs` |
| `CategoryActivecampaignTemplatesApi` | `src/Activecampaign/Models/Enums/CategoryActivecampaignTemplatesApi.cs` |
| `StatusActivecampaignTemplatesApi` | `src/Activecampaign/Models/Enums/StatusActivecampaignTemplatesApi.cs` |
| `PaginatedWhatsAppTemplateSimpleReadList` | `src/Activecampaign/Models/PaginatedWhatsAppTemplateSimpleReadList.cs` |

### RetrieveATemplate

- **Auth**: `options.ApiToken`
- **Signature**: `RetrieveATemplate(RetrieveATemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `TemplatesResponse`
- **Error**: `ApiException<RetrieveATemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetTemplates404ErrorRetrieveATemplate([NotNullWhen(true)] out Templates404ErrorRetrieveATemplate? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveATemplateRequest` | `src/Activecampaign/Requests/Templates/RetrieveATemplateRequest.cs` |
| `TemplatesResponse` | `src/Activecampaign/Models/TemplatesResponse.cs` |
| `RetrieveATemplateError` | `src/Activecampaign/Errors/RetrieveATemplateError.cs` |
| `Templates404ErrorRetrieveATemplate` | `src/Activecampaign/Models/Templates404ErrorRetrieveATemplate.cs` |

### SendAWhatsAppTemplateMessage

- **Server group**: `DefaultWhatsAppConversationsApi`
- **Auth**: `options.TokenAuth`
- **Signature**: `SendAWhatsAppTemplateMessage(SendAWhatsAppTemplateMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Phone`
- **Returns**: `WhatsAppTemplateSendPublicResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `SendAWhatsAppTemplateMessageRequest` | `src/Activecampaign/Requests/Templates/SendAWhatsAppTemplateMessageRequest.cs` |
| `WhatsAppTemplateSendPublicResponse` | `src/Activecampaign/Models/WhatsAppTemplateSendPublicResponse.cs` |

