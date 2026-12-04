namespace Activecampaign.Requests.CustomObjects;

/// <summary>
/// The inputs of the DeleteARecord operation.
/// </summary>
public sealed record DeleteARecordRequest
{
    /// <summary>
    /// ID of schema
    /// </summary>
    public required string SchemaId { get; init; }

    /// <summary>
    /// ID of record
    /// </summary>
    public required string RecordId { get; init; }
}
