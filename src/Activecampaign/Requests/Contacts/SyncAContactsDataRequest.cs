using Activecampaign.Models;

namespace Activecampaign.Requests.Contacts;

/// <summary>
/// The inputs of the SyncAContactsData operation.
/// </summary>
public sealed record SyncAContactsDataRequest
{
    public ContactSyncRequest? Body { get; init; }
}
