using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record DealCustomFieldMetaRequestUpdateACustomDealFieldMeta
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dealCustomFieldMetum")]
    public DealCustomFieldMetumDealCustomFieldMetaRequest? DealCustomFieldMetum { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
