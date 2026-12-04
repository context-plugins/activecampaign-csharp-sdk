namespace Activecampaign.Requests.Calendars;

/// <summary>
/// The inputs of the ListAllCalendarFeeds1 operation.
/// </summary>
public sealed record ListAllCalendarFeeds1Request
{
    /// <summary>
    /// ID of the calendar feed to retrieve
    /// </summary>
    public required int Id { get; init; }
}
