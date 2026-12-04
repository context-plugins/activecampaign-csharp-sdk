using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record DealDealsRequest
{
    /// <summary>
    /// Deal's title.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// Deal's description
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Deal's account id
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("account")]
    public string? Account { get; init; }

    /// <summary>
    /// Deal's primary contact id.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contact")]
    public string? Contact { get; init; }

    /// <summary>
    /// Deal's value in cents. (i.e. $456.78 =&gt; 45678). Must be greater than or equal to zero.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("value")]
    public int? Value { get; init; }

    /// <summary>
    /// Deal's currency in 3-digit ISO format, lowercased.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    /// <summary>
    /// Deal's pipeline id. Deal's stage or <c>deal.stage</c> should belong to <c>deal.group</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("group")]
    public string? Group { get; init; }

    /// <summary>
    /// Deal's stage id. <c>deal.stage</c> should belong to Deal's pipeline or <c>deal.group</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stage")]
    public string? Stage { get; init; } = "0";

    /// <summary>
    /// Deal's owner id.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("owner")]
    public string? Owner { get; init; }

    /// <summary>
    /// Deal's percentage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("percent")]
    public int? Percent { get; init; }

    /// <summary>
    /// Deal's status (0="open", 1="won", or 2="lost")
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public int? Status { get; init; } = 0;

    /// <summary>
    /// Deal's custom field values <c>{customFieldId: string, fieldValue: string, fieldCurrency?:string}[]</c>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fields")]
    public IReadOnlyList<Field>? Fields { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DealDealsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Title.ValueEquals(other.Title)
            && Description.ValueEquals(other.Description)
            && Account.ValueEquals(other.Account)
            && Contact.ValueEquals(other.Contact)
            && Value.ValueEquals(other.Value)
            && Currency.ValueEquals(other.Currency)
            && Group.ValueEquals(other.Group)
            && Stage.ValueEquals(other.Stage)
            && Owner.ValueEquals(other.Owner)
            && Percent.ValueEquals(other.Percent)
            && Status.ValueEquals(other.Status)
            && Fields.ValueEquals(other.Fields)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Title);
        hash.AddValue(Description);
        hash.AddValue(Account);
        hash.AddValue(Contact);
        hash.AddValue(Value);
        hash.AddValue(Currency);
        hash.AddValue(Group);
        hash.AddValue(Stage);
        hash.AddValue(Owner);
        hash.AddValue(Percent);
        hash.AddValue(Status);
        hash.AddValue(Fields);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
