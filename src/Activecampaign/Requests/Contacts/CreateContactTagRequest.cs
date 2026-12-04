using Activecampaign.Models;

namespace Activecampaign.Requests.Contacts;

/// <summary>
/// The inputs of the CreateContactTag operation.
/// </summary>
public sealed record CreateContactTagRequest
{
    public ContactTagsRequest? Body { get; init; }
}
