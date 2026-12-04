<!-- Generated file — do not edit; regenerated with the SDK. -->

# Flows — operations

Accessor: `client.Flows` · Source: `src/Activecampaign/Api/Flows.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAFlowExecution

- **Server group**: `DefaultWhatsAppConversationsApi`
- **Auth**: `options.TokenAuth`
- **Signature**: `CreateAFlowExecution(CreateAFlowExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `ExecuteFor`, `ContactList`
- **Returns**: `FlowExecutionEdit`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateAFlowExecutionRequest` | `src/Activecampaign/Requests/Flows/CreateAFlowExecutionRequest.cs` |
| `FlowExecutionCreateRequestExecuteForEnum` | `src/Activecampaign/Models/Enums/FlowExecutionCreateRequestExecuteForEnum.cs` |
| `PatchedContactEdit` | `src/Activecampaign/Models/PatchedContactEdit.cs` |
| `FlowExecutionEdit` | `src/Activecampaign/Models/FlowExecutionEdit.cs` |

### GetFlowExecution

- **Server group**: `DefaultWhatsAppConversationsApi`
- **Auth**: `options.TokenAuth`
- **Signature**: `GetFlowExecution(GetFlowExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `FlowExecutionReadDetail`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetFlowExecutionRequest` | `src/Activecampaign/Requests/Flows/GetFlowExecutionRequest.cs` |
| `FlowExecutionReadDetail` | `src/Activecampaign/Models/FlowExecutionReadDetail.cs` |

### GetFlowExecutionContact

- **Server group**: `DefaultWhatsAppConversationsApi`
- **Auth**: `options.TokenAuth`
- **Signature**: `GetFlowExecutionContact(GetFlowExecutionContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `FlowExecutionContactReadDetail`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetFlowExecutionContactRequest` | `src/Activecampaign/Requests/Flows/GetFlowExecutionContactRequest.cs` |
| `FlowExecutionContactReadDetail` | `src/Activecampaign/Models/FlowExecutionContactReadDetail.cs` |

### ListFlowExecution

- **Server group**: `DefaultWhatsAppConversationsApi`
- **Auth**: `options.TokenAuth`
- **Signature**: `ListFlowExecution(ListFlowExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `flow` ← `Flow`, `flow_version` ← `FlowVersion`, `page` ← `Page`, `search` ← `Search`
- **Returns**: `PaginatedFlowExecutionListList`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListFlowExecutionRequest` | `src/Activecampaign/Requests/Flows/ListFlowExecutionRequest.cs` |
| `PaginatedFlowExecutionListList` | `src/Activecampaign/Models/PaginatedFlowExecutionListList.cs` |

### ListFlowExecutionContact

- **Server group**: `DefaultWhatsAppConversationsApi`
- **Auth**: `options.TokenAuth`
- **Signature**: `ListFlowExecutionContact(ListFlowExecutionContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `contact` ← `Contact`, `execution_steps__step_id` ← `ExecutionStepsStepId`, `flow` ← `Flow`, `flow_execution` ← `FlowExecution`, `flow_version` ← `FlowVersion`, `id` ← `Id`, `is_active` ← `IsActive`, `page` ← `Page`, `page_size` ← `PageSize`, `search` ← `Search`
- **Returns**: `PaginatedFlowExecutionContactListSimpleList`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListFlowExecutionContactRequest` | `src/Activecampaign/Requests/Flows/ListFlowExecutionContactRequest.cs` |
| `PaginatedFlowExecutionContactListSimpleList` | `src/Activecampaign/Models/PaginatedFlowExecutionContactListSimpleList.cs` |

