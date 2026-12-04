using Activecampaign.Models;

namespace Activecampaign.Requests.Fields;

/// <summary>
/// The inputs of the CreateAContactCustomField operation.
/// </summary>
public sealed record CreateAContactCustomFieldRequest
{
    public FieldsRequest? Body { get; init; }
}
