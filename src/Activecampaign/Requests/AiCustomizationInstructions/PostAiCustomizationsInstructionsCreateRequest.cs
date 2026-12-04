using Activecampaign.Core.Validation.Attributes;
using Activecampaign.Models;

namespace Activecampaign.Requests.AiCustomizationInstructions;

/// <summary>
/// The inputs of the PostAiCustomizationsInstructionsCreate operation.
/// </summary>
public sealed record PostAiCustomizationsInstructionsCreateRequest
{
    [Minimum(1)]
    [Maximum(2147483647)]
    public required int ProfileId { get; init; }

    public required CreateCustomInstructionRequest Body { get; init; }
}
