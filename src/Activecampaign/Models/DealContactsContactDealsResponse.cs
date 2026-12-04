using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record DealContactsContactDealsResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hash")]
    public string? Hash { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("owner")]
    public string? Owner { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contact")]
    public string? Contact { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("organization")]
    public string? Organization { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("group")]
    public string? Group { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stage")]
    public string? Stage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("percent")]
    public string? Percent { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cdate")]
    public string? Cdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mdate")]
    public string? Mdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextdate")]
    public JsonElement? Nextdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nexttaskid")]
    public string? Nexttaskid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("value")]
    public string? Value { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("winProbability")]
    public JsonElement? WinProbability { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("winProbabilityMdate")]
    public JsonElement? WinProbabilityMdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activitycount")]
    public string? Activitycount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextdealid")]
    public string? Nextdealid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("edate")]
    public string? Edate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("links")]
    public LinksWithDealActivities? Links { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isDisabled")]
    public bool? IsDisabled { get; init; } = true;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextTask")]
    public JsonElement? NextTask { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("account")]
    public string? Account { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customerAccount")]
    public string? CustomerAccount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DealContactsContactDealsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Hash.ValueEquals(other.Hash)
            && Owner.ValueEquals(other.Owner)
            && Contact.ValueEquals(other.Contact)
            && Organization.ValueEquals(other.Organization)
            && Group.ValueEquals(other.Group)
            && Stage.ValueEquals(other.Stage)
            && Title.ValueEquals(other.Title)
            && Description.ValueEquals(other.Description)
            && Percent.ValueEquals(other.Percent)
            && Cdate.ValueEquals(other.Cdate)
            && Mdate.ValueEquals(other.Mdate)
            && Nextdate.ValueEquals(other.Nextdate)
            && Nexttaskid.ValueEquals(other.Nexttaskid)
            && Value.ValueEquals(other.Value)
            && Currency.ValueEquals(other.Currency)
            && WinProbability.ValueEquals(other.WinProbability)
            && WinProbabilityMdate.ValueEquals(other.WinProbabilityMdate)
            && Status.ValueEquals(other.Status)
            && Activitycount.ValueEquals(other.Activitycount)
            && Nextdealid.ValueEquals(other.Nextdealid)
            && Edate.ValueEquals(other.Edate)
            && Links.ValueEquals(other.Links)
            && Id.ValueEquals(other.Id)
            && IsDisabled.ValueEquals(other.IsDisabled)
            && NextTask.ValueEquals(other.NextTask)
            && Account.ValueEquals(other.Account)
            && CustomerAccount.ValueEquals(other.CustomerAccount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Hash);
        hash.AddValue(Owner);
        hash.AddValue(Contact);
        hash.AddValue(Organization);
        hash.AddValue(Group);
        hash.AddValue(Stage);
        hash.AddValue(Title);
        hash.AddValue(Description);
        hash.AddValue(Percent);
        hash.AddValue(Cdate);
        hash.AddValue(Mdate);
        hash.AddValue(Nextdate);
        hash.AddValue(Nexttaskid);
        hash.AddValue(Value);
        hash.AddValue(Currency);
        hash.AddValue(WinProbability);
        hash.AddValue(WinProbabilityMdate);
        hash.AddValue(Status);
        hash.AddValue(Activitycount);
        hash.AddValue(Nextdealid);
        hash.AddValue(Edate);
        hash.AddValue(Links);
        hash.AddValue(Id);
        hash.AddValue(IsDisabled);
        hash.AddValue(NextTask);
        hash.AddValue(Account);
        hash.AddValue(CustomerAccount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
