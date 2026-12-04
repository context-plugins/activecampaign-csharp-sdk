namespace Activecampaign.Requests.Contacts;

/// <summary>
/// The inputs of the ListAllContactautomationsForContact operation.
/// </summary>
public sealed record ListAllContactautomationsForContactRequest
{
    /// <summary>
    /// ID of the contact to receive automations for
    /// </summary>
    public required int Id { get; init; }
}
