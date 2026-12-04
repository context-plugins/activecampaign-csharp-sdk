namespace Activecampaign.Requests.Contacts;

/// <summary>
/// The inputs of the RetrieveASecondaryContact operation.
/// </summary>
public sealed record RetrieveASecondaryContactRequest
{
    /// <summary>
    /// Secondary Contact's id
    /// </summary>
    public required int Id { get; init; }
}
