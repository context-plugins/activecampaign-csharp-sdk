namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the RetrieveAPipeline operation.
/// </summary>
public sealed record RetrieveAPipelineRequest
{
    /// <summary>
    /// Pipeline's id
    /// </summary>
    public required string Id { get; init; }
}
