namespace Activecampaign.Requests.Contacts;

/// <summary>
/// The inputs of the RetrieveContactFieldValues operation.
/// </summary>
public sealed record RetrieveContactFieldValuesRequest
{
    /// <summary>
    /// ID of the contact
    /// </summary>
    public required int Id { get; init; }
}
