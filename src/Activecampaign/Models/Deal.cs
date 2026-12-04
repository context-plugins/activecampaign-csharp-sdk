using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record Deal
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("owner")]
    public string? Owner { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contact")]
    public string? Contact { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("organization")]
    public JsonElement? Organization { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("group")]
    public JsonElement? Group { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nexttaskid")]
    public string? Nexttaskid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("links")]
    public LinksDeal? Links { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextTask")]
    public JsonElement? NextTask { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Deal? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Owner.ValueEquals(other.Owner)
            && Contact.ValueEquals(other.Contact)
            && Organization.ValueEquals(other.Organization)
            && Group.ValueEquals(other.Group)
            && Title.ValueEquals(other.Title)
            && Nexttaskid.ValueEquals(other.Nexttaskid)
            && Currency.ValueEquals(other.Currency)
            && Status.ValueEquals(other.Status)
            && Links.ValueEquals(other.Links)
            && Id.ValueEquals(other.Id)
            && NextTask.ValueEquals(other.NextTask)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Owner);
        hash.AddValue(Contact);
        hash.AddValue(Organization);
        hash.AddValue(Group);
        hash.AddValue(Title);
        hash.AddValue(Nexttaskid);
        hash.AddValue(Currency);
        hash.AddValue(Status);
        hash.AddValue(Links);
        hash.AddValue(Id);
        hash.AddValue(NextTask);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
