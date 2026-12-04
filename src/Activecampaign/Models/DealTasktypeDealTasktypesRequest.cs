using System.Text.Json.Serialization;
using Activecampaign.Core.Models;
using Activecampaign.Models.Enums;

namespace Activecampaign.Models;

public record DealTasktypeDealTasktypesRequest
{
    /// <summary>
    /// Deal task type's title. The title should be unique among deal task types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// 0 - Active status, 1 - Disabled status
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusActiveCampaignApiV3DealsApi? Status { get; init; } = StatusActiveCampaignApiV3DealsApi._0;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
