using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record DealGroupDealGroupsResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allgroups")]
    public int? Allgroups { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allusers")]
    public int? Allusers { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoassign")]
    public int? Autoassign { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cdate")]
    public string? Cdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dealGroupGroups")]
    public IReadOnlyList<JsonElement>? DealGroupGroups { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dealGroupUsers")]
    public IReadOnlyList<string>? DealGroupUsers { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("links")]
    public LinksDealGroup? Links { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stages")]
    public IReadOnlyList<string>? Stages { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("udate")]
    public string? Udate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DealGroupDealGroupsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Allgroups.ValueEquals(other.Allgroups)
            && Allusers.ValueEquals(other.Allusers)
            && Autoassign.ValueEquals(other.Autoassign)
            && Cdate.ValueEquals(other.Cdate)
            && Currency.ValueEquals(other.Currency)
            && DealGroupGroups.ValueEquals(other.DealGroupGroups)
            && DealGroupUsers.ValueEquals(other.DealGroupUsers)
            && Id.ValueEquals(other.Id)
            && Links.ValueEquals(other.Links)
            && Stages.ValueEquals(other.Stages)
            && Title.ValueEquals(other.Title)
            && Udate.ValueEquals(other.Udate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Allgroups);
        hash.AddValue(Allusers);
        hash.AddValue(Autoassign);
        hash.AddValue(Cdate);
        hash.AddValue(Currency);
        hash.AddValue(DealGroupGroups);
        hash.AddValue(DealGroupUsers);
        hash.AddValue(Id);
        hash.AddValue(Links);
        hash.AddValue(Stages);
        hash.AddValue(Title);
        hash.AddValue(Udate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
