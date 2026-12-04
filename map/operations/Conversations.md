<!-- Generated file — do not edit; regenerated with the SDK. -->

# Conversations — operations

Accessor: `client.Conversations` · Source: `src/Activecampaign/Api/Conversations.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListConversations

- **Server group**: `DefaultWhatsAppConversationsApi`
- **Auth**: `options.TokenAuth`
- **Signature**: `ListConversations(ListConversationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `contact` ← `Contact`, `page` ← `Page`, `page_size` ← `PageSize`, `search` ← `Search`
- **Returns**: `PaginatedConversationReadSimpleList`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListConversationsRequest` | `src/Activecampaign/Requests/Conversations/ListConversationsRequest.cs` |
| `PaginatedConversationReadSimpleList` | `src/Activecampaign/Models/PaginatedConversationReadSimpleList.cs` |

### PartiallyUpdateAConversation

- **Server group**: `DefaultWhatsAppConversationsApi`
- **Auth**: `options.TokenAuth`
- **Signature**: `PartiallyUpdateAConversation(PartiallyUpdateAConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdTemplate`
- **Returns**: `ConversationEdit`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `PartiallyUpdateAConversationRequest` | `src/Activecampaign/Requests/Conversations/PartiallyUpdateAConversationRequest.cs` |
| `ConversationStatusEnum` | `src/Activecampaign/Models/Enums/ConversationStatusEnum.cs` |
| `UserBasicEdit` | `src/Activecampaign/Models/UserBasicEdit.cs` |
| `ConversationTag` | `src/Activecampaign/Models/ConversationTag.cs` |
| `ConversationSourceEnum` | `src/Activecampaign/Models/Enums/ConversationSourceEnum.cs` |
| `ConversationEdit` | `src/Activecampaign/Models/ConversationEdit.cs` |

### UpdateAConversation

- **Server group**: `DefaultWhatsAppConversationsApi`
- **Auth**: `options.TokenAuth`
- **Signature**: `UpdateAConversation(UpdateAConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdTemplate`, `Id`, `Contact`, `Assigned`, `CreatedOn`, `Source`
- **Returns**: `ConversationEdit`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateAConversationRequest` | `src/Activecampaign/Requests/Conversations/UpdateAConversationRequest.cs` |
| `UserBasicEdit` | `src/Activecampaign/Models/UserBasicEdit.cs` |
| `ConversationSourceEnum` | `src/Activecampaign/Models/Enums/ConversationSourceEnum.cs` |
| `ConversationStatusEnum` | `src/Activecampaign/Models/Enums/ConversationStatusEnum.cs` |
| `ConversationTag` | `src/Activecampaign/Models/ConversationTag.cs` |
| `ConversationEdit` | `src/Activecampaign/Models/ConversationEdit.cs` |

