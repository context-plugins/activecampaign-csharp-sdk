using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record DealCustomFieldDataRequestUpdateACustomDealFieldValue
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dealCustomFieldDatum")]
    public DealCustomFieldDatumDealCustomFieldDataRequest? DealCustomFieldDatum { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
