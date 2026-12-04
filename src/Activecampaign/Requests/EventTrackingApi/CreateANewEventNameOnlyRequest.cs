using Activecampaign.Models;

namespace Activecampaign.Requests.EventTrackingApi;

/// <summary>
/// The inputs of the CreateANewEventNameOnly operation.
/// </summary>
public sealed record CreateANewEventNameOnlyRequest
{
    public EventTrackingEventsRequest? Body { get; init; }
}
