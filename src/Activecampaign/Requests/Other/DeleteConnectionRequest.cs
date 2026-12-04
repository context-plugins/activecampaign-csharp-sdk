namespace Activecampaign.Requests.Other;

/// <summary>
/// The inputs of the DeleteConnection operation.
/// </summary>
public sealed record DeleteConnectionRequest
{
    /// <summary>
    /// The id of the connection to delete.
    /// </summary>
    public required string Id { get; init; }
}
