using System.Text.Json.Serialization;

namespace Activecampaign.Models;

public record ApiAiCustomizationsV1ProfilesChildAccountsResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("profile")]
    public ChildAccountProfileResponse? Profile { get; init; }
}
