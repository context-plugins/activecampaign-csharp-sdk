namespace Activecampaign.Requests.Contacts;

/// <summary>
/// The inputs of the RetrieveContactListMemberships operation.
/// </summary>
public sealed record RetrieveContactListMembershipsRequest
{
    /// <summary>
    /// ID of the contact
    /// </summary>
    public required int Id { get; init; }
}
