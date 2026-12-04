using Activecampaign.Models;

namespace Activecampaign.Requests.Contacts;

/// <summary>
/// The inputs of the UpdateListStatusForContact operation.
/// </summary>
public sealed record UpdateListStatusForContactRequest
{
    public ContactListsRequest? Body { get; init; }
}
