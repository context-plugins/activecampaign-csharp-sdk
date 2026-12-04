using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record DealDealsNotesResponseUpdateADealNote
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activitycount")]
    public string? Activitycount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cdate")]
    public string? Cdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contact")]
    public string? Contact { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("edate")]
    public string? Edate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("group")]
    public string? Group { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hash")]
    public string? Hash { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("links")]
    public LinksDealActiveCampaignApiV3DealsApi? Links { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mdate")]
    public string? Mdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextTask")]
    public string? NextTask { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextdate")]
    public string? Nextdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextdealid")]
    public string? Nextdealid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nexttaskid")]
    public string? Nexttaskid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("organization")]
    public JsonElement? Organization { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("owner")]
    public string? Owner { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("percent")]
    public string? Percent { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stage")]
    public string? Stage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("value")]
    public string? Value { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DealDealsNotesResponseUpdateADealNote? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Activitycount.ValueEquals(other.Activitycount)
            && Cdate.ValueEquals(other.Cdate)
            && Contact.ValueEquals(other.Contact)
            && Currency.ValueEquals(other.Currency)
            && Edate.ValueEquals(other.Edate)
            && Group.ValueEquals(other.Group)
            && Hash.ValueEquals(other.Hash)
            && Id.ValueEquals(other.Id)
            && Links.ValueEquals(other.Links)
            && Mdate.ValueEquals(other.Mdate)
            && NextTask.ValueEquals(other.NextTask)
            && Nextdate.ValueEquals(other.Nextdate)
            && Nextdealid.ValueEquals(other.Nextdealid)
            && Nexttaskid.ValueEquals(other.Nexttaskid)
            && Organization.ValueEquals(other.Organization)
            && Owner.ValueEquals(other.Owner)
            && Percent.ValueEquals(other.Percent)
            && Stage.ValueEquals(other.Stage)
            && Status.ValueEquals(other.Status)
            && Title.ValueEquals(other.Title)
            && Value.ValueEquals(other.Value)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Activitycount);
        hash.AddValue(Cdate);
        hash.AddValue(Contact);
        hash.AddValue(Currency);
        hash.AddValue(Edate);
        hash.AddValue(Group);
        hash.AddValue(Hash);
        hash.AddValue(Id);
        hash.AddValue(Links);
        hash.AddValue(Mdate);
        hash.AddValue(NextTask);
        hash.AddValue(Nextdate);
        hash.AddValue(Nextdealid);
        hash.AddValue(Nexttaskid);
        hash.AddValue(Organization);
        hash.AddValue(Owner);
        hash.AddValue(Percent);
        hash.AddValue(Stage);
        hash.AddValue(Status);
        hash.AddValue(Title);
        hash.AddValue(Value);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
