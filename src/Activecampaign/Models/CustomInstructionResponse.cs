using System;
using System.Text.Json.Serialization;

namespace Activecampaign.Models;

public record CustomInstructionResponse
{
    [JsonPropertyName("id")]
    public required int Id { get; init; }

    [JsonPropertyName("profile_id")]
    public required int ProfileId { get; init; }

    [JsonPropertyName("custom_instruction")]
    public required string CustomInstruction
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("is_enabled")]
    public required bool IsEnabled { get; init; }

    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }
}
