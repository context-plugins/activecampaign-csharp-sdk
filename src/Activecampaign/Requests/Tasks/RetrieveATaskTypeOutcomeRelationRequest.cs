namespace Activecampaign.Requests.Tasks;

/// <summary>
/// The inputs of the RetrieveATaskTypeOutcomeRelation operation.
/// </summary>
public sealed record RetrieveATaskTypeOutcomeRelationRequest
{
    /// <summary>
    /// Task type - outcome relation's id
    /// </summary>
    public required int Id { get; init; }
}
