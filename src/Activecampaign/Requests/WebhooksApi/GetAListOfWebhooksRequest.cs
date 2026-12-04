namespace Activecampaign.Requests.WebhooksApi;

/// <summary>
/// The inputs of the GetAListOfWebhooks operation.
/// </summary>
public sealed record GetAListOfWebhooksRequest
{
    /// <summary>
    /// Filter by webhook name
    /// </summary>
    public string? FiltersName { get; init; }

    /// <summary>
    /// Filter by webhook url
    /// </summary>
    public string? FiltersUrl { get; init; }

    /// <summary>
    /// Filter by webhook's associated list
    /// </summary>
    public string? FiltersListid { get; init; }
}
