<!-- Generated file — do not edit; regenerated with the SDK. -->

# Recipients — operations

Accessor: `client.Recipients` · Source: `src/Activecampaign/Api/Recipients.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ExportBroadcastRecipients

- **Auth**: `options.Sec0`
- **Signature**: `ExportBroadcastRecipients(ExportBroadcastRecipientsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BroadcastId`, `Body`
- **Returns**: `string`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ExportBroadcastRecipientsRequest` | `src/Activecampaign/Requests/Recipients/ExportBroadcastRecipientsRequest.cs` |
| `SmsBroadcastsRecipientsExportRequest` | `src/Activecampaign/Models/SmsBroadcastsRecipientsExportRequest.cs` |

### GetBroadcastRecipients

- **Auth**: `options.Sec0`
- **Signature**: `GetBroadcastRecipients(GetBroadcastRecipientsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BroadcastId`
- **Query params (wire ← C#)**: `start_date` ← `StartDate`, `end_date` ← `EndDate`, `filters[deliverability][]` ← `FiltersDeliverability`, `filters[engagement][]` ← `FiltersEngagement`, `search` ← `Search`, `order[field]` ← `OrderField`, `offset` ← `Offset`, `limit` ← `Limit`
- **Returns**: `RecipientsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetBroadcastRecipientsRequest` | `src/Activecampaign/Requests/Recipients/GetBroadcastRecipientsRequest.cs` |
| `FiltersDeliverability` | `src/Activecampaign/Models/Enums/FiltersDeliverability.cs` |
| `FiltersEngagement` | `src/Activecampaign/Models/Enums/FiltersEngagement.cs` |
| `OrderField` | `src/Activecampaign/Models/Enums/OrderField.cs` |
| `RecipientsResponse` | `src/Activecampaign/Models/RecipientsResponse.cs` |

