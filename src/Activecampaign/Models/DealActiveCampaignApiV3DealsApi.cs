using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record DealActiveCampaignApiV3DealsApi
{
    /// <summary>
    /// Deal's title.
    /// </summary>
    [JsonPropertyName("title")]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Deal's description
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Deal’s account id. Required if <c>deal.contact</c> is not provided.
    /// </summary>
    [JsonPropertyName("account")]
    public required string Account
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Deal's primary contact's id. Required if <c>deal.account</c> is not provided.
    /// </summary>
    [JsonPropertyName("contact")]
    public required string Contact
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Deal's value in cents. (i.e. $456.78 =&gt; 45678). Must be greater than or equal to zero.
    /// </summary>
    [JsonPropertyName("value")]
    public required int Value { get; init; }

    /// <summary>
    /// Deal's currency in 3-digit ISO format, lowercased.
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Deal's pipeline id. Required if <c>deal.stage</c> is not provided. If <c>deal.group</c> is not provided, the stage's pipeline will be assigned to the deal automatically.
    /// </summary>
    [JsonPropertyName("group")]
    public required string Group
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Deal's stage id. Required if <c>deal.group</c> is not provided. If <c>deal.stage</c> is not provided, the deal will be assigned with the first stage in the pipeline provided in <c>deal.group</c>.
    /// </summary>
    [JsonPropertyName("stage")]
    public required string Stage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Deal's owner id. Required if pipeline's auto-assign option is disabled.
    /// </summary>
    [JsonPropertyName("owner")]
    public required string Owner
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Deal's percentage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("percent")]
    public int? Percent { get; init; }

    /// <summary>
    /// Deal's status. See <see href="ref:deal">available values</see>.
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

    public virtual bool Equals(DealActiveCampaignApiV3DealsApi? other)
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
