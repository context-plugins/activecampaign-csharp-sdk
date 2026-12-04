using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record TasktypeOutcomeRelsResponseRetrieveATaskTypeOutcomeRelation
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tasktypeOutcomeRel")]
    public TasktypeOutcomeRel? TasktypeOutcomeRel { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
