using Activecampaign.Models;

namespace Activecampaign.Requests.Accounts;

/// <summary>
/// The inputs of the CreateACustomFieldValue operation.
/// </summary>
public sealed record CreateACustomFieldValueRequest
{
    public AccountCustomFieldDataRequest? Body { get; init; }
}
