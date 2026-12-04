namespace Activecampaign.Requests.Calendars;

/// <summary>
/// The inputs of the RemoveACalendarFeed operation.
/// </summary>
public sealed record RemoveACalendarFeedRequest
{
    /// <summary>
    /// ID of the calendar feed to delete
    /// </summary>
    public required int Id { get; init; }
}
