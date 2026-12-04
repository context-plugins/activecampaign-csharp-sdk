namespace Activecampaign.Requests.Tasks;

/// <summary>
/// The inputs of the DeleteATaskOutcome operation.
/// </summary>
public sealed record DeleteATaskOutcomeRequest
{
    /// <summary>
    /// Task outcome's id
    /// </summary>
    public required string Id { get; init; }
}
