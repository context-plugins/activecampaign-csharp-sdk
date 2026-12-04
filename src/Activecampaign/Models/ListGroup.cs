using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record ListGroup
{
    /// <summary>
    /// ID of the list
    /// </summary>
    [JsonPropertyName("listid")]
    public required int Listid { get; init; }

    /// <summary>
    /// ID of the group that list should be associated with
    /// </summary>
    [JsonPropertyName("groupid")]
    public required int Groupid { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
