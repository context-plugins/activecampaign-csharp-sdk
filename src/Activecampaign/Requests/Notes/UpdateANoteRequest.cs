using Activecampaign.Models;

namespace Activecampaign.Requests.Notes;

/// <summary>
/// The inputs of the UpdateANote operation.
/// </summary>
public sealed record UpdateANoteRequest
{
    /// <summary>
    /// ID of the note to update
    /// </summary>
    public required string Id { get; init; }

    public NotesRequestUpdateANote? Body { get; init; }
}
