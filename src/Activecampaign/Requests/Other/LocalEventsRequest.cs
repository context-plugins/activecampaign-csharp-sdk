using Activecampaign.Models;

namespace Activecampaign.Requests.Other;

/// <summary>
/// The inputs of the LocalEvents operation.
/// </summary>
public sealed record LocalEventsRequest
{
    public LocaleventRequest? Body { get; init; }
}
