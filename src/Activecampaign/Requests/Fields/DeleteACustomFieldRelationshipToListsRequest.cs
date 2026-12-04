namespace Activecampaign.Requests.Fields;

/// <summary>
/// The inputs of the DeleteACustomFieldRelationshipToLists operation.
/// </summary>
public sealed record DeleteACustomFieldRelationshipToListsRequest
{
    /// <summary>
    /// Field relationship ID to be deleted
    /// </summary>
    public required int FieldRelId { get; init; }
}
