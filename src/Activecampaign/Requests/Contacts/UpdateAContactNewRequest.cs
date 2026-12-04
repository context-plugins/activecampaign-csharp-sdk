using Activecampaign.Models;

namespace Activecampaign.Requests.Contacts;

/// <summary>
/// The inputs of the UpdateAContactNew operation.
/// </summary>
public sealed record UpdateAContactNewRequest
{
    /// <summary>
    /// ID of the contact to update
    /// </summary>
    public required int Id { get; init; }

    public ContactsRequestUpdateAContactNew? Body { get; init; }
}
