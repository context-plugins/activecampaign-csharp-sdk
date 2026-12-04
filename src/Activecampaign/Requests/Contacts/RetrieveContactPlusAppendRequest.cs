namespace Activecampaign.Requests.Contacts;

/// <summary>
/// The inputs of the RetrieveContactPlusAppend operation.
/// </summary>
public sealed record RetrieveContactPlusAppendRequest
{
    /// <summary>
    /// ID of the contact
    /// </summary>
    public required int Id { get; init; }
}
