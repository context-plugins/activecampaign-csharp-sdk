namespace Activecampaign.Requests.Contacts;

/// <summary>
/// The inputs of the RetrieveContactOrganization operation.
/// </summary>
public sealed record RetrieveContactOrganizationRequest
{
    /// <summary>
    /// ID of the contact
    /// </summary>
    public required int Id { get; init; }
}
