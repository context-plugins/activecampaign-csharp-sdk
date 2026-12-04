using Activecampaign.Core.Validation.Attributes;
using Activecampaign.Models.AnyOf;

namespace Activecampaign.Requests.AiCustomizationInstructions;

/// <summary>
/// The inputs of the PatchAiCustomizationsInstructionsUpdate operation.
/// </summary>
public sealed record PatchAiCustomizationsInstructionsUpdateRequest
{
    [Minimum(1)]
    [Maximum(2147483647)]
    public required int ProfileId { get; init; }

    [Minimum(1)]
    [Maximum(2147483647)]
    public required int InstructionId { get; init; }

    public required UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdateOneOf Body { get; init; }
}
