using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record AccountCustomFieldMetaRequestUpdateACustomField
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountCustomFieldMetum")]
    public AccountCustomFieldMetumAccountCustomFieldMetaRequest? AccountCustomFieldMetum { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
