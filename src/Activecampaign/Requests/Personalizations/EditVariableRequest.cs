using Activecampaign.Models;

namespace Activecampaign.Requests.Personalizations;

/// <summary>
/// The inputs of the EditVariable operation.
/// </summary>
public sealed record EditVariableRequest
{
    /// <summary>
    /// ID (int) of personalization/variable
    /// </summary>
    public required int VariableId { get; init; }

    public PersonalizationsRequest? Body { get; init; }
}
