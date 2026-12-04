using Activecampaign.Core.Validation.Attributes;

namespace Activecampaign.Requests.AiCustomizationProfiles;

/// <summary>
/// The inputs of the DeleteAiCustomizationsProfilesDelete operation.
/// </summary>
public sealed record DeleteAiCustomizationsProfilesDeleteRequest
{
    [Minimum(1)]
    [Maximum(2147483647)]
    public required int Id { get; init; }
}
