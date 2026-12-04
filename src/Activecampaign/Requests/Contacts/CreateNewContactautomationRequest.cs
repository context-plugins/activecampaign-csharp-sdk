using Activecampaign.Models;

namespace Activecampaign.Requests.Contacts;

/// <summary>
/// The inputs of the CreateNewContactautomation operation.
/// </summary>
public sealed record CreateNewContactautomationRequest
{
    public ContactAutomationsRequest? Body { get; init; }
}
