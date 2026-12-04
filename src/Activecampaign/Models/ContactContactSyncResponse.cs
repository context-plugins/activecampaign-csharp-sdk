using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record ContactContactSyncResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("email")]
    public string? Email { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("phone")]
    public string? Phone { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("firstName")]
    public string? FirstName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastName")]
    public string? LastName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("email_empty")]
    public bool? EmailEmpty { get; init; } = true;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cdate")]
    public string? Cdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("udate")]
    public string? Udate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("orgid")]
    public string? Orgid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("orgname")]
    public string? Orgname { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("links")]
    public LinksContact? Links { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hash")]
    public string? Hash { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldValues")]
    public IReadOnlyList<string>? FieldValues { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("organization")]
    public string? Organization { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContactContactSyncResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Email.ValueEquals(other.Email)
            && Phone.ValueEquals(other.Phone)
            && FirstName.ValueEquals(other.FirstName)
            && LastName.ValueEquals(other.LastName)
            && EmailEmpty.ValueEquals(other.EmailEmpty)
            && Cdate.ValueEquals(other.Cdate)
            && Udate.ValueEquals(other.Udate)
            && Orgid.ValueEquals(other.Orgid)
            && Orgname.ValueEquals(other.Orgname)
            && Links.ValueEquals(other.Links)
            && Hash.ValueEquals(other.Hash)
            && FieldValues.ValueEquals(other.FieldValues)
            && Id.ValueEquals(other.Id)
            && Organization.ValueEquals(other.Organization)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Email);
        hash.AddValue(Phone);
        hash.AddValue(FirstName);
        hash.AddValue(LastName);
        hash.AddValue(EmailEmpty);
        hash.AddValue(Cdate);
        hash.AddValue(Udate);
        hash.AddValue(Orgid);
        hash.AddValue(Orgname);
        hash.AddValue(Links);
        hash.AddValue(Hash);
        hash.AddValue(FieldValues);
        hash.AddValue(Id);
        hash.AddValue(Organization);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
