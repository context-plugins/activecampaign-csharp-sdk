using Activecampaign.Models;

namespace Activecampaign.Requests.Accounts;

/// <summary>
/// The inputs of the BulkUpdateACustomAccountFieldValue operation.
/// </summary>
public sealed record BulkUpdateACustomAccountFieldValueRequest
{
    public AccountCustomFieldDataBulkUpdateRequest? Body { get; init; }
}
