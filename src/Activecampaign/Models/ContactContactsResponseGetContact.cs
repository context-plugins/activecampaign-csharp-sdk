using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record ContactContactsResponseGetContact
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cdate")]
    public string? Cdate { get; init; }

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
    [JsonPropertyName("orgid")]
    public string? Orgid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("segmentio_id")]
    public string? SegmentioId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bounced_hard")]
    public string? BouncedHard { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bounced_soft")]
    public string? BouncedSoft { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bounced_date")]
    public JsonElement? BouncedDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ip")]
    public string? Ip { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ua")]
    public JsonElement? Ua { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hash")]
    public string? Hash { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("socialdata_lastcheck")]
    public JsonElement? SocialdataLastcheck { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("email_local")]
    public string? EmailLocal { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("email_domain")]
    public string? EmailDomain { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentcnt")]
    public string? Sentcnt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rating_tstamp")]
    public JsonElement? RatingTstamp { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gravatar")]
    public string? Gravatar { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deleted")]
    public string? Deleted { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("adate")]
    public JsonElement? Adate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("udate")]
    public JsonElement? Udate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("edate")]
    public JsonElement? Edate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contactAutomations")]
    public IReadOnlyList<string>? ContactAutomations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contactLists")]
    public IReadOnlyList<string>? ContactLists { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldValues")]
    public IReadOnlyList<string>? FieldValues { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("geoIps")]
    public IReadOnlyList<string>? GeoIps { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deals")]
    public IReadOnlyList<string>? Deals { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountContacts")]
    public IReadOnlyList<string>? AccountContacts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("links")]
    public LinksWithBounceLogs? Links { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("organization")]
    public JsonElement? Organization { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContactContactsResponseGetContact? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Cdate.ValueEquals(other.Cdate)
            && Email.ValueEquals(other.Email)
            && Phone.ValueEquals(other.Phone)
            && FirstName.ValueEquals(other.FirstName)
            && LastName.ValueEquals(other.LastName)
            && Orgid.ValueEquals(other.Orgid)
            && SegmentioId.ValueEquals(other.SegmentioId)
            && BouncedHard.ValueEquals(other.BouncedHard)
            && BouncedSoft.ValueEquals(other.BouncedSoft)
            && BouncedDate.ValueEquals(other.BouncedDate)
            && Ip.ValueEquals(other.Ip)
            && Ua.ValueEquals(other.Ua)
            && Hash.ValueEquals(other.Hash)
            && SocialdataLastcheck.ValueEquals(other.SocialdataLastcheck)
            && EmailLocal.ValueEquals(other.EmailLocal)
            && EmailDomain.ValueEquals(other.EmailDomain)
            && Sentcnt.ValueEquals(other.Sentcnt)
            && RatingTstamp.ValueEquals(other.RatingTstamp)
            && Gravatar.ValueEquals(other.Gravatar)
            && Deleted.ValueEquals(other.Deleted)
            && Adate.ValueEquals(other.Adate)
            && Udate.ValueEquals(other.Udate)
            && Edate.ValueEquals(other.Edate)
            && ContactAutomations.ValueEquals(other.ContactAutomations)
            && ContactLists.ValueEquals(other.ContactLists)
            && FieldValues.ValueEquals(other.FieldValues)
            && GeoIps.ValueEquals(other.GeoIps)
            && Deals.ValueEquals(other.Deals)
            && AccountContacts.ValueEquals(other.AccountContacts)
            && Links.ValueEquals(other.Links)
            && Id.ValueEquals(other.Id)
            && Organization.ValueEquals(other.Organization)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Cdate);
        hash.AddValue(Email);
        hash.AddValue(Phone);
        hash.AddValue(FirstName);
        hash.AddValue(LastName);
        hash.AddValue(Orgid);
        hash.AddValue(SegmentioId);
        hash.AddValue(BouncedHard);
        hash.AddValue(BouncedSoft);
        hash.AddValue(BouncedDate);
        hash.AddValue(Ip);
        hash.AddValue(Ua);
        hash.AddValue(Hash);
        hash.AddValue(SocialdataLastcheck);
        hash.AddValue(EmailLocal);
        hash.AddValue(EmailDomain);
        hash.AddValue(Sentcnt);
        hash.AddValue(RatingTstamp);
        hash.AddValue(Gravatar);
        hash.AddValue(Deleted);
        hash.AddValue(Adate);
        hash.AddValue(Udate);
        hash.AddValue(Edate);
        hash.AddValue(ContactAutomations);
        hash.AddValue(ContactLists);
        hash.AddValue(FieldValues);
        hash.AddValue(GeoIps);
        hash.AddValue(Deals);
        hash.AddValue(AccountContacts);
        hash.AddValue(Links);
        hash.AddValue(Id);
        hash.AddValue(Organization);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
