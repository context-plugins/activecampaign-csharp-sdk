using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record ContactNote
{
    [JsonPropertyName("id")]
    public required int Id { get; init; }

    [JsonPropertyName("notes")]
    public required string Notes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("contact")]
    public required Guid Contact { get; init; }

    [JsonPropertyName("created_on")]
    public required DateTimeOffset CreatedOn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created_by")]
    public SimpleUser? CreatedBy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
