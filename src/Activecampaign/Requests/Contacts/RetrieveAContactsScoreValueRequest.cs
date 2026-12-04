namespace Activecampaign.Requests.Contacts;

/// <summary>
/// The inputs of the RetrieveAContactsScoreValue operation.
/// </summary>
public sealed record RetrieveAContactsScoreValueRequest
{
    /// <summary>
    /// id of the Contact
    /// </summary>
    public required int Id { get; init; }
}
