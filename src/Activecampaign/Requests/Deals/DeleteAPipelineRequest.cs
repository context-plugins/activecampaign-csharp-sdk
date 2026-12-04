namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the DeleteAPipeline operation.
/// </summary>
public sealed record DeleteAPipelineRequest
{
    /// <summary>
    /// Pipeline's id
    /// </summary>
    public required int Id { get; init; }
}
