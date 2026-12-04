using Activecampaign.Models;

namespace Activecampaign.Requests.EventTrackingApi;

/// <summary>
/// The inputs of the EnableDisableEventTracking operation.
/// </summary>
public sealed record EnableDisableEventTrackingRequest
{
    public EventTrackingRequest? Body { get; init; }
}
