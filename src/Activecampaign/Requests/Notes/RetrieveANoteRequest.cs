namespace Activecampaign.Requests.Notes;

/// <summary>
/// The inputs of the RetrieveANote operation.
/// </summary>
public sealed record RetrieveANoteRequest
{
    /// <summary>
    /// ID of the note to retrieve
    /// </summary>
    public required string Id { get; init; }
}
