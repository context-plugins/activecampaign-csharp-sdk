using System;
using System.Text.Json.Serialization;
using Activecampaign.Models.AnyOf;

namespace Activecampaign.Models;

public record ProfileListResponse
{
    [JsonPropertyName("profiles")]
    public required Profiles Profiles
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }
}
