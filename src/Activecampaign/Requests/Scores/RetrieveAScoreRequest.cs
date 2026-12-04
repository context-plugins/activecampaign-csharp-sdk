namespace Activecampaign.Requests.Scores;

/// <summary>
/// The inputs of the RetrieveAScore operation.
/// </summary>
public sealed record RetrieveAScoreRequest
{
    /// <summary>
    /// ID of the score to retrieve
    /// </summary>
    public required int Id { get; init; }
}
