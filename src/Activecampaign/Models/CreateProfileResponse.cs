using System.Text.Json.Serialization;

namespace Activecampaign.Models;

public record CreateProfileResponse
{
    [JsonPropertyName("id")]
    public required int Id { get; init; }
}
