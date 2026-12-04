using System.Text.Json.Serialization;

namespace Activecampaign.Models;

public record AssignAccountsToProfileRequestPatchAiCustomizationsProfilesAssignAccounts
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reassign")]
    public bool? Reassign { get; init; }

    [JsonPropertyName("assign_to_all_accounts")]
    public required bool AssignToAllAccounts { get; init; }
}
