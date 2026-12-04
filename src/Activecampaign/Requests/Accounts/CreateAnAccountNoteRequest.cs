using Activecampaign.Models;

namespace Activecampaign.Requests.Accounts;

/// <summary>
/// The inputs of the CreateAnAccountNote operation.
/// </summary>
public sealed record CreateAnAccountNoteRequest
{
    /// <summary>
    /// Account's id to assign new note to
    /// </summary>
    public required string Id { get; init; }

    public AccountsNotesRequest? Body { get; init; }
}
