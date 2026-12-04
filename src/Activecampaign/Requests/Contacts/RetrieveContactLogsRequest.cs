namespace Activecampaign.Requests.Contacts;

/// <summary>
/// The inputs of the RetrieveContactLogs operation.
/// </summary>
public sealed record RetrieveContactLogsRequest
{
    /// <summary>
    /// ID of the contact
    /// </summary>
    public required int Id { get; init; }
}
