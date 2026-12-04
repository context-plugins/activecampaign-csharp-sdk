using Activecampaign.Models;

namespace Activecampaign.Requests.Calendars;

/// <summary>
/// The inputs of the UpdateACalendarFeed operation.
/// </summary>
public sealed record UpdateACalendarFeedRequest
{
    /// <summary>
    /// ID of the calendar feed to update
    /// </summary>
    public required int Id { get; init; }

    public CalendarsRequestUpdateACalendarFeed? Body { get; init; }
}
