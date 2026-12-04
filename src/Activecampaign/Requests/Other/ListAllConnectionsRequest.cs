namespace Activecampaign.Requests.Other;

/// <summary>
/// The inputs of the ListAllConnections operation.
/// </summary>
public sealed record ListAllConnectionsRequest
{
    /// <summary>
    /// Filter by the external service name.
    /// </summary>
    public string? FiltersService { get; init; }

    /// <summary>
    /// Filter by the external id associated with a connection.
    /// </summary>
    public string? FiltersExternalid { get; init; }
}
