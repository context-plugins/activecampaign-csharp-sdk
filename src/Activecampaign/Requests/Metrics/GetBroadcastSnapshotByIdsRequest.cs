using Activecampaign.Models;

namespace Activecampaign.Requests.Metrics;

/// <summary>
/// The inputs of the GetBroadcastSnapshotByIds operation.
/// </summary>
public sealed record GetBroadcastSnapshotByIdsRequest
{
    public required SmsBroadcastsMetricsSnapshotRequest Body { get; init; }
}
