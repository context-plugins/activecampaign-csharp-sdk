using Activecampaign.Models;

namespace Activecampaign.Requests.Tags;

/// <summary>
/// The inputs of the CreateANewTag operation.
/// </summary>
public sealed record CreateANewTagRequest
{
    public TagsRequest? Body { get; init; }
}
