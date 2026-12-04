using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Models;
using Activecampaign.Core.Validation;
using Activecampaign.Core.Validation.Attributes;

namespace Activecampaign.Models;

public record UserSimple
{
    [JsonPropertyName("id")]
    public required int Id { get; init; }

    [JsonPropertyName("first_name")]
    public required string FirstName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("last_name")]
    public required string LastName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("email")]
    [Format(FormatKind.Email)]
    public required string Email
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("account")]
    public required int? Account { get; init; }

    [JsonPropertyName("profile_image")]
    [Format(FormatKind.Uri)]
    public required string? ProfileImage { get; init; }

    [JsonPropertyName("date_joined")]
    public required DateTimeOffset DateJoined { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
