namespace Activecampaign.Requests.BulkImport;

/// <summary>
/// The inputs of the BulkImportStatusInfo operation.
/// </summary>
public sealed record BulkImportStatusInfoRequest
{
    public string? BatchId { get; init; }
}
