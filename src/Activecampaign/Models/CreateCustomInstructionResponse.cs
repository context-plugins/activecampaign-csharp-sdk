using System.Text.Json.Serialization;

namespace Activecampaign.Models;

public record CreateCustomInstructionResponse
{
    [JsonPropertyName("id")]
    public required int Id { get; init; }
}
