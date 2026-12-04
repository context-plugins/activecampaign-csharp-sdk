using Activecampaign.Models;

namespace Activecampaign.Requests.BulkImport;

/// <summary>
/// The inputs of the BulkImportContacts operation.
/// </summary>
public sealed record BulkImportContactsRequest
{
    public string? ApiToken { get; init; }

    public ImportBulkImportRequest? Body { get; init; }
}
