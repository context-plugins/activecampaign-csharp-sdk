using Activecampaign.Models;

namespace Activecampaign.Requests.Tags;

/// <summary>
/// The inputs of the UpdateATag operation.
/// </summary>
public sealed record UpdateATagRequest
{
    /// <summary>
    /// ID of the tag to update
    /// </summary>
    public required int Id { get; init; }

    public TagsRequestUpdateATag? Body { get; init; }
}
