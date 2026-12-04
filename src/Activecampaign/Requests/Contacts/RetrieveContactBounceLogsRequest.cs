namespace Activecampaign.Requests.Contacts;

/// <summary>
/// The inputs of the RetrieveContactBounceLogs operation.
/// </summary>
public sealed record RetrieveContactBounceLogsRequest
{
    /// <summary>
    /// ID of the contact
    /// </summary>
    public required int Id { get; init; }
}
