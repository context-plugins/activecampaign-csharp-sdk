using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Validation;
using Activecampaign.Core.Validation.Attributes;

namespace Activecampaign.Models;

public record AccountForSnapshotResponse
{
    [JsonPropertyName("id")]
    public required int Id { get; init; }

    [JsonPropertyName("account_name")]
    public required string AccountName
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
}
