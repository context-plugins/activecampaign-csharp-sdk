using Activecampaign.Models;

namespace Activecampaign.Requests.Accounts;

/// <summary>
/// The inputs of the UpdateACustomFieldValue operation.
/// </summary>
public sealed record UpdateACustomFieldValueRequest
{
    /// <summary>
    /// ID of the custom fields value to update
    /// </summary>
    public required int Id { get; init; }

    public AccountCustomFieldDataRequestUpdateACustomFieldValue? Body { get; init; }
}
