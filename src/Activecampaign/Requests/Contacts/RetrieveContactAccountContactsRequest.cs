namespace Activecampaign.Requests.Contacts;

/// <summary>
/// The inputs of the RetrieveContactAccountContacts operation.
/// </summary>
public sealed record RetrieveContactAccountContactsRequest
{
    /// <summary>
    /// ID of the contact
    /// </summary>
    public required int Id { get; init; }
}
