namespace Activecampaign.Requests.CustomObjects;

/// <summary>
/// The inputs of the RetrieveASchema operation.
/// </summary>
public sealed record RetrieveASchemaRequest
{
    /// <summary>
    /// Id of the Schema
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Toggle which fields are shown in the response body of a schema (if there hidden due to e.g. recently being deleted). Omit this parameter entirely to hide fields by default.
    /// </summary>
    public string ShowFields { get; init; } = "all";
}
