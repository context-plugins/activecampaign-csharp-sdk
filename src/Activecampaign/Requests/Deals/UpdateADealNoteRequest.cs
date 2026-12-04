using Activecampaign.Models;

namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the UpdateADealNote operation.
/// </summary>
public sealed record UpdateADealNoteRequest
{
    /// <summary>
    /// Deal's id to assign new note to
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Deal note's id to update
    /// </summary>
    public required string NoteId { get; init; }

    public DealsNotesRequestUpdateADealNote? Body { get; init; }
}
