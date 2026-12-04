using Activecampaign.Models;

namespace Activecampaign.Requests.Event;

/// <summary>
/// The inputs of the TrackEvent operation.
/// </summary>
public sealed record TrackEventRequest
{
    public EventRequest? Body { get; init; }
}
