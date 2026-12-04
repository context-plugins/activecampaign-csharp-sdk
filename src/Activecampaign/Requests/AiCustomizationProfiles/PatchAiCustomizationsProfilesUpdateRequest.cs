using Activecampaign.Core.Validation.Attributes;
using Activecampaign.Models;

namespace Activecampaign.Requests.AiCustomizationProfiles;

/// <summary>
/// The inputs of the PatchAiCustomizationsProfilesUpdate operation.
/// </summary>
public sealed record PatchAiCustomizationsProfilesUpdateRequest
{
    [Minimum(1)]
    [Maximum(2147483647)]
    public required int Id { get; init; }

    public required UpdateProfileRequest Body { get; init; }
}
