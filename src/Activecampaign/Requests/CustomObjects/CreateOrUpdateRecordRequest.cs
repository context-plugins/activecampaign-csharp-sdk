using Activecampaign.Models;

namespace Activecampaign.Requests.CustomObjects;

/// <summary>
/// The inputs of the CreateOrUpdateRecord operation.
/// </summary>
public sealed record CreateOrUpdateRecordRequest
{
    /// <summary>
    /// ID of schema
    /// </summary>
    public required string SchemaId { get; init; }

    public CustomObjectsRecordsRequest? Body { get; init; }
}
