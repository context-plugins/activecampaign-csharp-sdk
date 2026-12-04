using Activecampaign.Models;

namespace Activecampaign.Requests.Notes;

/// <summary>
/// The inputs of the CreateANote operation.
/// </summary>
public sealed record CreateANoteRequest
{
    public NotesRequest? Body { get; init; }
}
