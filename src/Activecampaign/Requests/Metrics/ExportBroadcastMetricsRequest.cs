using Activecampaign.Models;

namespace Activecampaign.Requests.Metrics;

/// <summary>
/// The inputs of the ExportBroadcastMetrics operation.
/// </summary>
public sealed record ExportBroadcastMetricsRequest
{
    public required SmsBroadcastsExportRequest Body { get; init; }
}
