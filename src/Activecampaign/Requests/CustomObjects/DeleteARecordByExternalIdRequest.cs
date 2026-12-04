namespace Activecampaign.Requests.CustomObjects;

/// <summary>
/// The inputs of the DeleteARecordByExternalId operation.
/// </summary>
public sealed record DeleteARecordByExternalIdRequest
{
    /// <summary>
    /// ID of schema
    /// </summary>
    public required string SchemaId { get; init; }

    /// <summary>
    /// External ID of record
    /// </summary>
    public required string ExternalId { get; init; }
}
