using System.Text.Json.Serialization;

namespace Activecampaign.Models;

public record AiCustomizationsPaginationMetadata
{
    [JsonPropertyName("total")]
    public required int Total { get; init; }

    [JsonPropertyName("page")]
    public required int Page { get; init; }

    [JsonPropertyName("limit")]
    public required int Limit { get; init; }

    [JsonPropertyName("total_pages")]
    public required int TotalPages { get; init; }
}
