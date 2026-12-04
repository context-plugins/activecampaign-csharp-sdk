using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record ContactActiveCampaignApiV3ContactsApi
{
    /// <summary>
    /// Email address of the new contact. Example: 'test@example.com'. This field is required unless a phone number is provided and the account has opted-in to phone only contacts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("email")]
    public string? Email { get; init; }

    /// <summary>
    /// Option to allow phone-only contacts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowNullEmail")]
    public bool? AllowNullEmail { get; init; }

    /// <summary>
    /// First name of the new contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("firstName")]
    public string? FirstName { get; init; }

    /// <summary>
    /// Last name of the new contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastName")]
    public string? LastName { get; init; }

    /// <summary>
    /// Phone number of the contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("phone")]
    public string? Phone { get; init; }

    /// <summary>
    /// Contact's custom field values [{field id, value}]
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldValues")]
    public IReadOnlyList<JsonElement>? FieldValues { get; init; }

    /// <summary>
    /// (Deprecated) Please use Account-Contact end points
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("orgid")]
    public int? Orgid { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContactActiveCampaignApiV3ContactsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Email.ValueEquals(other.Email)
            && AllowNullEmail.ValueEquals(other.AllowNullEmail)
            && FirstName.ValueEquals(other.FirstName)
            && LastName.ValueEquals(other.LastName)
            && Phone.ValueEquals(other.Phone)
            && FieldValues.ValueEquals(other.FieldValues)
            && Orgid.ValueEquals(other.Orgid)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Email);
        hash.AddValue(AllowNullEmail);
        hash.AddValue(FirstName);
        hash.AddValue(LastName);
        hash.AddValue(Phone);
        hash.AddValue(FieldValues);
        hash.AddValue(Orgid);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
