using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Activecampaign.Models;

public record CreateProfileRequest
{
    [JsonPropertyName("name")]
    [StringLength(255, MinimumLength = 1)]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }
}
