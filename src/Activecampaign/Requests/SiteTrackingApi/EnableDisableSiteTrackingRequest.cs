using Activecampaign.Models;

namespace Activecampaign.Requests.SiteTrackingApi;

/// <summary>
/// The inputs of the EnableDisableSiteTracking operation.
/// </summary>
public sealed record EnableDisableSiteTrackingRequest
{
    public SiteTrackingRequest? Body { get; init; }
}
