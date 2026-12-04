using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record PageInputMeta
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("segmentid")]
    public int? Segmentid { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("formid")]
    public int? Formid { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("listid")]
    public int? Listid { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tagid")]
    public int? Tagid { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("limit")]
    public int? Limit { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("offset")]
    public int? Offset { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("search")]
    public JsonElement? Search { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sort")]
    public JsonElement? Sort { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("seriesid")]
    public int? Seriesid { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("waitid")]
    public int? Waitid { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public int? Status { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("forceQuery")]
    public int? ForceQuery { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cacheid")]
    public string? Cacheid { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PageInputMeta? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Segmentid.ValueEquals(other.Segmentid)
            && Formid.ValueEquals(other.Formid)
            && Listid.ValueEquals(other.Listid)
            && Tagid.ValueEquals(other.Tagid)
            && Limit.ValueEquals(other.Limit)
            && Offset.ValueEquals(other.Offset)
            && Search.ValueEquals(other.Search)
            && Sort.ValueEquals(other.Sort)
            && Seriesid.ValueEquals(other.Seriesid)
            && Waitid.ValueEquals(other.Waitid)
            && Status.ValueEquals(other.Status)
            && ForceQuery.ValueEquals(other.ForceQuery)
            && Cacheid.ValueEquals(other.Cacheid)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Segmentid);
        hash.AddValue(Formid);
        hash.AddValue(Listid);
        hash.AddValue(Tagid);
        hash.AddValue(Limit);
        hash.AddValue(Offset);
        hash.AddValue(Search);
        hash.AddValue(Sort);
        hash.AddValue(Seriesid);
        hash.AddValue(Waitid);
        hash.AddValue(Status);
        hash.AddValue(ForceQuery);
        hash.AddValue(Cacheid);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
