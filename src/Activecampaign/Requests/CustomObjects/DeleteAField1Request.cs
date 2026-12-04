namespace Activecampaign.Requests.CustomObjects;

/// <summary>
/// The inputs of the DeleteAField1 operation.
/// </summary>
public sealed record DeleteAField1Request
{
    /// <summary>
    /// Schema ID of the field to be deleted
    /// </summary>
    public required string SchemaId { get; init; }

    /// <summary>
    /// Field ID of the field to be deleted
    /// </summary>
    public required string FieldId { get; init; }

    /// <summary>
    /// Toggle which fields are shown in the response body of a schema (if there hidden due to e.g. recently being deleted). Omit this parameter entirely to hide fields by default.
    /// </summary>
    public string ShowFields { get; init; } = "all";
}
