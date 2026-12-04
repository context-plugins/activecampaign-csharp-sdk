using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record ScoreValue
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("score")]
    public string? Score { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contact")]
    public string? Contact { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deal")]
    public JsonElement? Deal { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cdate")]
    public string? Cdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mdate")]
    public string? Mdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scoreValue")]
    public string? ScoreValueValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("links")]
    public LinksScoreValue? Links { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ScoreValue? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Score.ValueEquals(other.Score)
            && Contact.ValueEquals(other.Contact)
            && Deal.ValueEquals(other.Deal)
            && Cdate.ValueEquals(other.Cdate)
            && Mdate.ValueEquals(other.Mdate)
            && ScoreValueValue.ValueEquals(other.ScoreValueValue)
            && Links.ValueEquals(other.Links)
            && Id.ValueEquals(other.Id)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Score);
        hash.AddValue(Contact);
        hash.AddValue(Deal);
        hash.AddValue(Cdate);
        hash.AddValue(Mdate);
        hash.AddValue(ScoreValueValue);
        hash.AddValue(Links);
        hash.AddValue(Id);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
