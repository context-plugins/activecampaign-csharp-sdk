using Activecampaign.Models;

namespace Activecampaign.Requests.Accounts;

/// <summary>
/// The inputs of the CreateACustomfieldmeta operation.
/// </summary>
public sealed record CreateACustomfieldmetaRequest
{
    public AccountCustomFieldMetaRequest? Body { get; init; }
}
