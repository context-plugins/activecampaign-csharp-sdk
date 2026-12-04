namespace Activecampaign.Requests.Broadcasts;

/// <summary>
/// The inputs of the ListBroadcastLists operation.
/// </summary>
public sealed record ListBroadcastListsRequest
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
    /// Filter by list name
    /// </summary>
    public string? FiltersName { get; init; }
}
