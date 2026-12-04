using System;

namespace Activecampaign.Requests.Conversations;

/// <summary>
/// The inputs of the ListConversations operation.
/// </summary>
public sealed record ListConversationsRequest
{
    /// <summary>
    /// A Contact Id to filter the Conversations and only get those from that Contact.
    /// </summary>
    public Guid? Contact { get; init; }

    /// <summary>
    /// A page number within the paginated result set.
    /// </summary>
    public int? Page { get; init; }

    /// <summary>
    /// Number of results to return per page.
    /// </summary>
    public int? PageSize { get; init; }

    /// <summary>
    /// A search term.
    /// </summary>
    public string? Search { get; init; }
}
