using System;
using System.Collections.Generic;
using Activecampaign.Models.Enums;

namespace Activecampaign.Requests.Recipients;

/// <summary>
/// The inputs of the GetBroadcastRecipients operation.
/// </summary>
public sealed record GetBroadcastRecipientsRequest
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

    /// <summary>
    /// Filter by deliverability status
    /// </summary>
    public IReadOnlyList<FiltersDeliverability>? FiltersDeliverability { get; init; }

    /// <summary>
    /// Filter by engagement type
    /// </summary>
    public IReadOnlyList<FiltersEngagement>? FiltersEngagement { get; init; }

    /// <summary>
    /// Search contacts by name or phone
    /// </summary>
    public string? Search { get; init; }

    /// <summary>
    /// Order by field
    /// </summary>
    public OrderField? OrderField { get; init; }

    /// <summary>
    /// Offset for pagination
    /// </summary>
    public int Offset { get; init; } = 0;

    /// <summary>
    /// Number of items to return
    /// </summary>
    public int Limit { get; init; } = 20;
}
