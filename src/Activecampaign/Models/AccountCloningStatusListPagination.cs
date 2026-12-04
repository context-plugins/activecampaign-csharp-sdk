using System.Text.Json.Serialization;

namespace Activecampaign.Models;

public record AccountCloningStatusListPagination
{
    [JsonPropertyName("total")]
    public required int Total { get; init; }

    [JsonPropertyName("page")]
    public required int Page { get; init; }

    [JsonPropertyName("per_page")]
    public required int PerPage { get; init; }

    [JsonPropertyName("total_pages")]
    public required int TotalPages { get; init; }
}
