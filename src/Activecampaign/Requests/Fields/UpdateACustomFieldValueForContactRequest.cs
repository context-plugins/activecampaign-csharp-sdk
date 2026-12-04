using Activecampaign.Models;

namespace Activecampaign.Requests.Fields;

/// <summary>
/// The inputs of the UpdateACustomFieldValueForContact operation.
/// </summary>
public sealed record UpdateACustomFieldValueForContactRequest
{
    /// <summary>
    /// ID of the fieldValue to update
    /// </summary>
    public required string Id { get; init; }

    public FieldValuesRequestUpdateACustomFieldValueForContact? Body { get; init; }
}
