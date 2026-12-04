using Activecampaign.Models;

namespace Activecampaign.Requests.Fields;

/// <summary>
/// The inputs of the UpdateAField operation.
/// </summary>
public sealed record UpdateAFieldRequest
{
    /// <summary>
    /// ID of the field to update
    /// </summary>
    public required int Id { get; init; }

    public FieldsRequestUpdateAField? Body { get; init; }
}
