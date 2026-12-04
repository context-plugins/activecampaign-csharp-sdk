using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record AccountContact
{
    /// <summary>
    /// Account ID
    /// </summary>
    [JsonPropertyName("account")]
    public required int Account { get; init; }

    /// <summary>
    /// Contact ID
    /// </summary>
    [JsonPropertyName("contact")]
    public required int Contact { get; init; }

    /// <summary>
    /// Job Title of the contact at the account
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobTitle")]
    public string? JobTitle { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
