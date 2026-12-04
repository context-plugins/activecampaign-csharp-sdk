namespace Activecampaign.Requests.Personalizations;

/// <summary>
/// The inputs of the GetPersonalizationIdLock operation.
/// </summary>
public sealed record GetPersonalizationIdLockRequest
{
    public required string VariableId { get; init; }
}
