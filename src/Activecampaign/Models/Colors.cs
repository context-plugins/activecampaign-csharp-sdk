using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record Colors
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("primary")]
    public string? Primary { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lightBackground")]
    public string? LightBackground { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("darkBackground")]
    public string? DarkBackground { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accents")]
    public IReadOnlyList<JsonElement>? Accents { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Colors? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Primary.ValueEquals(other.Primary)
            && LightBackground.ValueEquals(other.LightBackground)
            && DarkBackground.ValueEquals(other.DarkBackground)
            && Accents.ValueEquals(other.Accents)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Primary);
        hash.AddValue(LightBackground);
        hash.AddValue(DarkBackground);
        hash.AddValue(Accents);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
