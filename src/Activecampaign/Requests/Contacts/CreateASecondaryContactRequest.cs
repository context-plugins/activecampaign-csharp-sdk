using Activecampaign.Models;

namespace Activecampaign.Requests.Contacts;

/// <summary>
/// The inputs of the CreateASecondaryContact operation.
/// </summary>
public sealed record CreateASecondaryContactRequest
{
    public ContactDealsRequest? Body { get; init; }
}
