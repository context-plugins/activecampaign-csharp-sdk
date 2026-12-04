using Activecampaign.Core.Validation.Attributes;
using Activecampaign.Models.AnyOf;

namespace Activecampaign.Requests.AiCustomizationProfiles;

/// <summary>
/// The inputs of the PatchAiCustomizationsProfilesAssignAccounts operation.
/// </summary>
public sealed record PatchAiCustomizationsProfilesAssignAccountsRequest
{
    [Minimum(1)]
    [Maximum(2147483647)]
    public required int Id { get; init; }

    public required AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccountsOneOf Body { get; init; }
}
