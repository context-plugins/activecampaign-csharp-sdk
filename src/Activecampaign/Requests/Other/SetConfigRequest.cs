namespace Activecampaign.Requests.Other;

/// <summary>
/// The inputs of the SetConfig operation.
/// </summary>
public sealed record SetConfigRequest
{
    /// <summary>
    /// ID of the config to edit
    /// </summary>
    public required string Id { get; init; }
}
