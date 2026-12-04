namespace Activecampaign.Requests.Notes;

/// <summary>
/// The inputs of the DeleteNote operation.
/// </summary>
public sealed record DeleteNoteRequest
{
    /// <summary>
    /// ID of the note to delete
    /// </summary>
    public required string Id { get; init; }
}
