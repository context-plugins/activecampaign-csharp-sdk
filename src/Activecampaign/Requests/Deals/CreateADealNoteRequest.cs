using Activecampaign.Models;

namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the CreateADealNote operation.
/// </summary>
public sealed record CreateADealNoteRequest
{
    /// <summary>
    /// The Deal's id to assign new note to
    /// </summary>
    public required string Id { get; init; }

    public DealsNotesRequest? Body { get; init; }
}
