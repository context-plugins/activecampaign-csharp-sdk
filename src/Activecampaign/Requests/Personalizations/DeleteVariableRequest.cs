namespace Activecampaign.Requests.Personalizations;

/// <summary>
/// The inputs of the DeleteVariable operation.
/// </summary>
public sealed record DeleteVariableRequest
{
    /// <summary>
    /// ID (int) of personalization/variable
    /// </summary>
    public required int VariableId { get; init; }
}
