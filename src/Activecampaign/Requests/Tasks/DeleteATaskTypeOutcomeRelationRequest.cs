namespace Activecampaign.Requests.Tasks;

/// <summary>
/// The inputs of the DeleteATaskTypeOutcomeRelation operation.
/// </summary>
public sealed record DeleteATaskTypeOutcomeRelationRequest
{
    /// <summary>
    /// Task type - outcome relation's id
    /// </summary>
    public required int Id { get; init; }
}
