using Activecampaign.Models;

namespace Activecampaign.Requests.Fields;

/// <summary>
/// The inputs of the CreateACustomFieldRelationshipToLists operation.
/// </summary>
public sealed record CreateACustomFieldRelationshipToListsRequest
{
    public FieldRelsRequest? Body { get; init; }
}
