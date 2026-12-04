namespace Activecampaign.Requests.Other;

/// <summary>
/// The inputs of the GetConnection operation.
/// </summary>
public sealed record GetConnectionRequest
{
    /// <summary>
    /// The id of the connection to retrieve
    /// </summary>
    public required string Id { get; init; }
}
