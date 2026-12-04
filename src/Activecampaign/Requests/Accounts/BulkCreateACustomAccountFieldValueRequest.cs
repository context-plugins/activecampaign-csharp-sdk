using Activecampaign.Models;

namespace Activecampaign.Requests.Accounts;

/// <summary>
/// The inputs of the BulkCreateACustomAccountFieldValue operation.
/// </summary>
public sealed record BulkCreateACustomAccountFieldValueRequest
{
    public AccountCustomFieldDataBulkCreateRequest? Body { get; init; }
}
