using Activecampaign.Models;

namespace Activecampaign.Requests.Fields;

/// <summary>
/// The inputs of the CreateCustomFieldOptions operation.
/// </summary>
public sealed record CreateCustomFieldOptionsRequest
{
    public FieldOptionBulkRequest? Body { get; init; }
}
