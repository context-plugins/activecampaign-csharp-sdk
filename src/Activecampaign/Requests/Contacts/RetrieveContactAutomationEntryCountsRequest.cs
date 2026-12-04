namespace Activecampaign.Requests.Contacts;

/// <summary>
/// The inputs of the RetrieveContactAutomationEntryCounts operation.
/// </summary>
public sealed record RetrieveContactAutomationEntryCountsRequest
{
    /// <summary>
    /// ID of the contact
    /// </summary>
    public required int Id { get; init; }
}
