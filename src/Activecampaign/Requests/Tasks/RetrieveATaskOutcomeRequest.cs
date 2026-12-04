namespace Activecampaign.Requests.Tasks;

/// <summary>
/// The inputs of the RetrieveATaskOutcome operation.
/// </summary>
public sealed record RetrieveATaskOutcomeRequest
{
    /// <summary>
    /// Task outcome's id
    /// </summary>
    public required int Id { get; init; }
}
