namespace Activecampaign.Requests.Other;

/// <summary>
/// The inputs of the GetASingleRecordUsingExternalId operation.
/// </summary>
public sealed record GetASingleRecordUsingExternalIdRequest
{
    /// <summary>
    /// ID of schema
    /// </summary>
    public required string SchemdId { get; init; }

    /// <summary>
    /// External ID for record
    /// </summary>
    public required string ExternalId { get; init; }
}
