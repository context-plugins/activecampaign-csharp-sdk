namespace Activecampaign.Requests.Contacts;

/// <summary>
/// The inputs of the RetrieveContactData operation.
/// </summary>
public sealed record RetrieveContactDataRequest
{
    /// <summary>
    /// ID of the contact
    /// </summary>
    public required int Id { get; init; }
}
