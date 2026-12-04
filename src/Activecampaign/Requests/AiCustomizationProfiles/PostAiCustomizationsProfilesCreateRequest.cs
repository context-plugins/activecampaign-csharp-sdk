using Activecampaign.Models;

namespace Activecampaign.Requests.AiCustomizationProfiles;

/// <summary>
/// The inputs of the PostAiCustomizationsProfilesCreate operation.
/// </summary>
public sealed record PostAiCustomizationsProfilesCreateRequest
{
    public required CreateProfileRequest Body { get; init; }
}
