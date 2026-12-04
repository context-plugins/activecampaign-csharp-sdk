using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Validation;
using Activecampaign.Core.Validation.Attributes;

namespace Activecampaign.Models;

public record DocumentDownloadUrlResponse
{
    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Seconds until the URL expires
    /// </summary>
    [JsonPropertyName("expires_in")]
    public required int ExpiresIn { get; init; }
}
