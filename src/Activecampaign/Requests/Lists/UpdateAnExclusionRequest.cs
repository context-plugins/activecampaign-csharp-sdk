using Activecampaign.Models;

namespace Activecampaign.Requests.Lists;

/// <summary>
/// The inputs of the UpdateAnExclusion operation.
/// </summary>
public sealed record UpdateAnExclusionRequest
{
    /// <summary>
    /// The Exclusion's ID
    /// </summary>
    public required int Id { get; init; }

    public ListsExclusionsRequest? Body { get; init; }
}
