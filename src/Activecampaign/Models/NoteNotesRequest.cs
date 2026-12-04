using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record NoteNotesRequest
{
    [JsonPropertyName("note")]
    public required string Note
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Possible Values: Activity, Deal, DealTask, Subscriber, CustomerAccount
    /// </summary>
    [JsonPropertyName("reltype")]
    public required string Reltype
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("relid")]
    public required int Relid { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
