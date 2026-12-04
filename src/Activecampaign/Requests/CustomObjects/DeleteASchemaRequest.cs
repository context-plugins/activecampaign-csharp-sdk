namespace Activecampaign.Requests.CustomObjects;

/// <summary>
/// The inputs of the DeleteASchema operation.
/// </summary>
public sealed record DeleteASchemaRequest
{
    /// <summary>
    /// Id of schema to delete
    /// </summary>
    public required string Id { get; init; }
}
