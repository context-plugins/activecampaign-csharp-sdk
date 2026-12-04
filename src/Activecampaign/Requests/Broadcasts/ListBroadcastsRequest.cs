using System;
using Activecampaign.Models.Enums;

namespace Activecampaign.Requests.Broadcasts;

/// <summary>
/// The inputs of the ListBroadcasts operation.
/// </summary>
public sealed record ListBroadcastsRequest
{
    /// <summary>
    /// Offset for pagination
    /// </summary>
    public int Offset { get; init; } = 0;

    /// <summary>
    /// Number of items to return
    /// </summary>
    public int Limit { get; init; } = 20;

    /// <summary>
    /// Filter by broadcast name
    /// </summary>
    public string? FiltersName { get; init; }

    /// <summary>
    /// Filter by broadcast status
    /// </summary>
    public FiltersStatus? FiltersStatus { get; init; }

    /// <summary>
    /// Filter by broadcast type (future feature)
    /// </summary>
    public string? FiltersType { get; init; }

    /// <summary>
    /// Order results by field (ASC or DESC)
    /// </summary>
    public OrdersField? OrdersField { get; init; }

    /// <summary>
    /// Filter by start date (YYYY-MM-DD)
    /// </summary>
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// Filter by end date (YYYY-MM-DD)
    /// </summary>
    public DateTimeOffset? EndDate { get; init; }
}
