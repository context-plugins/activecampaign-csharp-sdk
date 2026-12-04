using Activecampaign.Models;

namespace Activecampaign.Requests.Contacts;

/// <summary>
/// The inputs of the CreateANewContact operation.
/// </summary>
public sealed record CreateANewContactRequest
{
    public ContactsRequest? Body { get; init; }
}
