using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record ContactAutomationContactAutomationsRequest
{
    /// <summary>
    /// Contact ID of the Contact, to be linked to the contactAutomation
    /// </summary>
    [JsonPropertyName("contact")]
    public required int Contact { get; init; }

    /// <summary>
    /// Automation ID of the automation, to be linked to the contactAutomation
    /// </summary>
    [JsonPropertyName("automation")]
    public required int Automation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
