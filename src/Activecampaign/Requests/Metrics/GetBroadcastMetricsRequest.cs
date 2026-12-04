using System;
using Activecampaign.Models;

namespace Activecampaign.Requests.Metrics;

/// <summary>
/// The inputs of the GetBroadcastMetrics operation.
/// </summary>
public sealed record GetBroadcastMetricsRequest
{
    /// <summary>
    /// Start date for metrics (YYYY-MM-DD)
    /// </summary>
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// End date for metrics (YYYY-MM-DD)
    /// </summary>
    public DateTimeOffset? EndDate { get; init; }

    public required SmsBroadcastsMetricsRequest Body { get; init; }
}
