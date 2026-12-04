namespace Activecampaign.Requests.Contacts;

/// <summary>
/// The inputs of the GetContactsTrackingLogsevents operation.
/// </summary>
public sealed record GetContactsTrackingLogseventsRequest
{
    /// <summary>
    /// The Contact's ID
    /// </summary>
    public required string ContactId { get; init; }
}
