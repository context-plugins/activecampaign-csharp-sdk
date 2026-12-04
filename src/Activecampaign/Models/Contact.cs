using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record Contact
{
    /// <summary>
    /// The contact's email.
    /// </summary>
    [JsonPropertyName("email")]
    public required string Email
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The contact's first name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("first_name")]
    public string? FirstName { get; init; }

    /// <summary>
    /// The contact's last name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_name")]
    public string? LastName { get; init; }

    /// <summary>
    /// The contact’s phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("phone")]
    public string? Phone { get; init; }

    /// <summary>
    /// The name of the contact’s account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customer_acct_name")]
    public string? CustomerAcctName { get; init; }

    /// <summary>
    /// Each string in the array will be added as a single tag to the contact. New tags will be created if they do not already exist.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<string>? Tags { get; init; }

    /// <summary>
    /// A list of custom fields to apply to the contact. Each field must contain two fields: Each contact may have up to N custom fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fields")]
    public IReadOnlyList<FieldActiveCampaignApiV3BulkImportApi>? Fields { get; init; }

    /// <summary>
    /// An array of lists to subscribe the contact to. Contacts may not be subscribed to lists which they have previously unsubscribed from. Each list object contains a single field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subscribe")]
    public IReadOnlyList<Subscribe>? Subscribe { get; init; }

    /// <summary>
    /// An array of lists to unsubscribe the contact to. Each list object contains a single field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unsubscribe")]
    public IReadOnlyList<Unsubscribe>? Unsubscribe { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Contact? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Email.ValueEquals(other.Email)
            && FirstName.ValueEquals(other.FirstName)
            && LastName.ValueEquals(other.LastName)
            && Phone.ValueEquals(other.Phone)
            && CustomerAcctName.ValueEquals(other.CustomerAcctName)
            && Tags.ValueEquals(other.Tags)
            && Fields.ValueEquals(other.Fields)
            && Subscribe.ValueEquals(other.Subscribe)
            && Unsubscribe.ValueEquals(other.Unsubscribe)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Email);
        hash.AddValue(FirstName);
        hash.AddValue(LastName);
        hash.AddValue(Phone);
        hash.AddValue(CustomerAcctName);
        hash.AddValue(Tags);
        hash.AddValue(Fields);
        hash.AddValue(Subscribe);
        hash.AddValue(Unsubscribe);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
