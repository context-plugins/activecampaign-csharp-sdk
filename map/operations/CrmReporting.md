<!-- Generated file — do not edit; regenerated with the SDK. -->

# CrmReporting — operations

Accessor: `client.CrmReporting` · Source: `src/Activecampaign/Api/CrmReporting.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetCrmReportingListPipelines

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerApiKey` OR `options.PartnerJwtBearerAuth`
- **Signature**: `GetCrmReportingListPipelines(GetCrmReportingListPipelinesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StartDate`, `EndDate`
- **Query params (wire ← C#)**: `start_date` ← `StartDate`, `end_date` ← `EndDate`, `timezone` ← `Timezone`, `search` ← `Search`, `page` ← `Page`, `limit` ← `Limit`
- **Returns**: `PipelinesListResponse`
- **Error**: `ApiException<GetCrmReportingListPipelinesError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400, 404] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCrmReportingListPipelinesRequest` | `src/Activecampaign/Requests/CrmReporting/GetCrmReportingListPipelinesRequest.cs` |
| `PipelinesListResponse` | `src/Activecampaign/Models/PipelinesListResponse.cs` |
| `GetCrmReportingListPipelinesError` | `src/Activecampaign/Errors/GetCrmReportingListPipelinesError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

### GetCrmReportingPipelinesSummary

- **Server group**: `DefaultPartnersAiCustomizationDocumentsApi`
- **Auth**: `options.PartnerApiKey` OR `options.PartnerJwtBearerAuth`
- **Signature**: `GetCrmReportingPipelinesSummary(GetCrmReportingPipelinesSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StartDate`, `EndDate`
- **Query params (wire ← C#)**: `start_date` ← `StartDate`, `end_date` ← `EndDate`, `timezone` ← `Timezone`, `search` ← `Search`
- **Returns**: `PipelinesSummaryResponse`
- **Error**: `ApiException<GetCrmReportingPipelinesSummaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400, 404] · `TryGetJsonElement(out JsonElement value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCrmReportingPipelinesSummaryRequest` | `src/Activecampaign/Requests/CrmReporting/GetCrmReportingPipelinesSummaryRequest.cs` |
| `PipelinesSummaryResponse` | `src/Activecampaign/Models/PipelinesSummaryResponse.cs` |
| `GetCrmReportingPipelinesSummaryError` | `src/Activecampaign/Errors/GetCrmReportingPipelinesSummaryError.cs` |
| `ApiErrorResponseModel` | `src/Activecampaign/Models/ApiErrorResponseModel.cs` |

