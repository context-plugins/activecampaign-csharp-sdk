using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record AccountCustomFieldDataRequestUpdateACustomFieldValue
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountCustomFieldDatum")]
    public AccountCustomFieldDatumAccountCustomFieldDataRequest? AccountCustomFieldDatum { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
