using Activecampaign.Core.Validation.Attributes;

namespace Activecampaign.Requests.AiCustomizationInstructions;

/// <summary>
/// The inputs of the DeleteAiCustomizationsInstructionsDelete operation.
/// </summary>
public sealed record DeleteAiCustomizationsInstructionsDeleteRequest
{
    [Minimum(1)]
    [Maximum(2147483647)]
    public required int ProfileId { get; init; }

    [Minimum(1)]
    [Maximum(2147483647)]
    public required int InstructionId { get; init; }
}
