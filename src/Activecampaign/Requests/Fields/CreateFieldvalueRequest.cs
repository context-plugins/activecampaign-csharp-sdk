using Activecampaign.Models;

namespace Activecampaign.Requests.Fields;

/// <summary>
/// The inputs of the CreateFieldvalue operation.
/// </summary>
public sealed record CreateFieldvalueRequest
{
    public FieldValuesRequest? Body { get; init; }
}
