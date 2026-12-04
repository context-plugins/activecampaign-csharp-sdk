using Activecampaign.Models;

namespace Activecampaign.Requests.Accounts;

/// <summary>
/// The inputs of the UpdateACustomField operation.
/// </summary>
public sealed record UpdateACustomFieldRequest
{
    /// <summary>
    /// ID of the custom field to update
    /// </summary>
    public required int Id { get; init; }

    public AccountCustomFieldMetaRequestUpdateACustomField? Body { get; init; }
}
