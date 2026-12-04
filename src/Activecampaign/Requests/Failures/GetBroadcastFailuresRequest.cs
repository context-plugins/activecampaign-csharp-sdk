using System;

namespace Activecampaign.Requests.Failures;

/// <summary>
/// The inputs of the GetBroadcastFailures operation.
/// </summary>
public sealed record GetBroadcastFailuresRequest
{
    /// <summary>
    /// Broadcast ID
    /// </summary>
    public required int BroadcastId { get; init; }

    /// <summary>
    /// Start date (YYYY-MM-DD)
    /// </summary>
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// End date (YYYY-MM-DD)
    /// </summary>
    public DateTimeOffset? EndDate { get; init; }
}
