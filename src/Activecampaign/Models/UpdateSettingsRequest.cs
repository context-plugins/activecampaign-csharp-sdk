using System;
using System.Text.Json.Serialization;
using Activecampaign.Models.Enums;

namespace Activecampaign.Models;

public record UpdateSettingsRequest
{
    [JsonPropertyName("sync_every")]
    public required SyncEvery SyncEvery
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }
}
