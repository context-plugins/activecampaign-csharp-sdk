<!-- Generated file — do not edit; regenerated with the SDK. -->

# Metrics — operations

Accessor: `client.Metrics` · Source: `src/Activecampaign/Api/Metrics.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ExportBroadcastMetrics

- **Auth**: `options.Sec0`
- **Signature**: `ExportBroadcastMetrics(ExportBroadcastMetricsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `string`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ExportBroadcastMetricsRequest` | `src/Activecampaign/Requests/Metrics/ExportBroadcastMetricsRequest.cs` |
| `SmsBroadcastsExportRequest` | `src/Activecampaign/Models/SmsBroadcastsExportRequest.cs` |

### GetBroadcastMetrics

- **Auth**: `options.Sec0`
- **Signature**: `GetBroadcastMetrics(GetBroadcastMetricsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Query params (wire ← C#)**: `start_date` ← `StartDate`, `end_date` ← `EndDate`
- **Returns**: `BroadcastMetricsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetBroadcastMetricsRequest` | `src/Activecampaign/Requests/Metrics/GetBroadcastMetricsRequest.cs` |
| `SmsBroadcastsMetricsRequest` | `src/Activecampaign/Models/SmsBroadcastsMetricsRequest.cs` |
| `BroadcastMetricsResponse` | `src/Activecampaign/Models/BroadcastMetricsResponse.cs` |

### GetBroadcastSnapshot

- **Auth**: `options.Sec0`
- **Signature**: `GetBroadcastSnapshot(GetBroadcastSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `start_date` ← `StartDate`, `end_date` ← `EndDate`
- **Returns**: `SnapshotResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetBroadcastSnapshotRequest` | `src/Activecampaign/Requests/Metrics/GetBroadcastSnapshotRequest.cs` |
| `SnapshotResponse` | `src/Activecampaign/Models/SnapshotResponse.cs` |

### GetBroadcastSnapshotByIds

- **Auth**: `options.Sec0`
- **Signature**: `GetBroadcastSnapshotByIds(GetBroadcastSnapshotByIdsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `SnapshotResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetBroadcastSnapshotByIdsRequest` | `src/Activecampaign/Requests/Metrics/GetBroadcastSnapshotByIdsRequest.cs` |
| `SmsBroadcastsMetricsSnapshotRequest` | `src/Activecampaign/Models/SmsBroadcastsMetricsSnapshotRequest.cs` |
| `SnapshotResponse` | `src/Activecampaign/Models/SnapshotResponse.cs` |

