using Activecampaign.Models;

namespace Activecampaign.Requests.CustomObjects;

/// <summary>
/// The inputs of the UpdateASchema operation.
/// </summary>
public sealed record UpdateASchemaRequest
{
    /// <summary>
    /// Id of Schema being updated
    /// </summary>
    public required string SchemaId { get; init; }

    /// <summary>
    /// Toggle which fields are shown in the response body of a schema (if there hidden due to e.g. recently being deleted). Omit this parameter entirely to hide fields by default.
    /// </summary>
    public string ShowFields { get; init; } = "all";

    /// <summary>
    /// When set to <c>true</c> the API will validate the schema update without saving changes
    /// </summary>
    public bool ValidateOnly { get; init; } = false;

    public CustomObjectsSchemasRequestUpdateASchema? Body { get; init; }
}
