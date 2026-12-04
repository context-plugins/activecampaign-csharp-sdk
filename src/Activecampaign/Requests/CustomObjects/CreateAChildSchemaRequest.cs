namespace Activecampaign.Requests.CustomObjects;

/// <summary>
/// The inputs of the CreateAChildSchema operation.
/// </summary>
public sealed record CreateAChildSchemaRequest
{
    /// <summary>
    /// Id of the parent schema the new child schema will extend
    /// </summary>
    public required string Id { get; init; }
}
