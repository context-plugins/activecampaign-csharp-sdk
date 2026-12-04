using Activecampaign.Models;

namespace Activecampaign.Requests.Calendars;

/// <summary>
/// The inputs of the CreateACalendarFeed operation.
/// </summary>
public sealed record CreateACalendarFeedRequest
{
    public CalendarsRequest? Body { get; init; }
}
