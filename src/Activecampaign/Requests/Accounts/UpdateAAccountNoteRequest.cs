using Activecampaign.Models;

namespace Activecampaign.Requests.Accounts;

/// <summary>
/// The inputs of the UpdateAAccountNote operation.
/// </summary>
public sealed record UpdateAAccountNoteRequest
{
    /// <summary>
    /// Account's id to assign new note to
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Account note's id to update
    /// </summary>
    public required string Noteid { get; init; }

    public AccountsNotesRequest? Body { get; init; }
}
