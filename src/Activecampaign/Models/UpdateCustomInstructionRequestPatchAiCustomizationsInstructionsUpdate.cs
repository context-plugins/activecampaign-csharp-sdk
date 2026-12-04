using System.Text.Json.Serialization;

namespace Activecampaign.Models;

public record UpdateCustomInstructionRequestPatchAiCustomizationsInstructionsUpdate
{
    [JsonPropertyName("is_enabled")]
    public required bool IsEnabled { get; init; }
}
