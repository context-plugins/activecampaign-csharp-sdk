namespace Activecampaign.Requests.Contacts;

/// <summary>
/// The inputs of the RetrieveContactTrackingLogs operation.
/// </summary>
public sealed record RetrieveContactTrackingLogsRequest
{
    /// <summary>
    /// ID of the contact
    /// </summary>
    public required int Id { get; init; }
}
