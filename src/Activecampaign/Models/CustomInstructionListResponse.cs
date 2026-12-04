using System;
using System.Text.Json.Serialization;
using Activecampaign.Models.AnyOf;

namespace Activecampaign.Models;

public record CustomInstructionListResponse
{
    [JsonPropertyName("data")]
    public required DataActiveCampaignApiV3AccountsApi Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }
}
