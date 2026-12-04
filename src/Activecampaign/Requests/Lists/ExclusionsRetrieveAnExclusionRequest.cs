namespace Activecampaign.Requests.Lists;

/// <summary>
/// The inputs of the ExclusionsRetrieveAnExclusion operation.
/// </summary>
public sealed record ExclusionsRetrieveAnExclusionRequest
{
    /// <summary>
    /// ID of the exclusion to retrieve
    /// </summary>
    public required string Id { get; init; }
}
