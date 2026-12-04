using Activecampaign.Core.Validation.Attributes;

namespace Activecampaign.Requests.AiCustomizationProfiles;

/// <summary>
/// The inputs of the GetAiCustomizationsProfilesGetByChildAccount operation.
/// </summary>
public sealed record GetAiCustomizationsProfilesGetByChildAccountRequest
{
    [Minimum(1)]
    [Maximum(2147483647)]
    public required int ChildAccountId { get; init; }
}
