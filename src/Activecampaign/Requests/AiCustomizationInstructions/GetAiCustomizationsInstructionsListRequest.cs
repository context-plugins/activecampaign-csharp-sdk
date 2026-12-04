using Activecampaign.Core.Validation.Attributes;

namespace Activecampaign.Requests.AiCustomizationInstructions;

/// <summary>
/// The inputs of the GetAiCustomizationsInstructionsList operation.
/// </summary>
public sealed record GetAiCustomizationsInstructionsListRequest
{
    [Minimum(1)]
    [Maximum(2147483647)]
    public required int ProfileId { get; init; }
}
