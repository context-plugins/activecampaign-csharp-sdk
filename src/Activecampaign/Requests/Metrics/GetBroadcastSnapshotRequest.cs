using System;

namespace Activecampaign.Requests.Metrics;

/// <summary>
/// The inputs of the GetBroadcastSnapshot operation.
/// </summary>
public sealed record GetBroadcastSnapshotRequest
{
    /// <summary>
    /// Start date for snapshot (YYYY-MM-DD)
    /// </summary>
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// End date for snapshot (YYYY-MM-DD)
    /// </summary>
    public DateTimeOffset? EndDate { get; init; }
}
