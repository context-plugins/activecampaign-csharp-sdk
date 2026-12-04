using System.Collections.Generic;

namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the RetrieveInaccessiblePipelinesByUser operation.
/// </summary>
public sealed record RetrieveInaccessiblePipelinesByUserRequest
{
    /// <summary>
    /// Deal Ids
    /// </summary>
    public required IReadOnlyList<int> DealIds { get; init; }

    /// <summary>
    /// User's Id
    /// </summary>
    public required int UserId { get; init; }
}
