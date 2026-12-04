namespace Activecampaign.Requests.Contacts;

/// <summary>
/// The inputs of the GetContact operation.
/// </summary>
public sealed record GetContactRequest
{
    /// <summary>
    /// ID of the contact
    /// </summary>
    public required int Id { get; init; }
}
