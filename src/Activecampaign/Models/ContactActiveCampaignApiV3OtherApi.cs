using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record ContactActiveCampaignApiV3OtherApi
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
    [JsonPropertyName("orgname")]
    public string? Orgname { get; init; }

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
    public string? BouncedDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ip")]
    public string? Ip { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ua")]
    public string? Ua { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hash")]
    public string? Hash { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("socialdata_lastcheck")]
    public string? SocialdataLastcheck { get; init; }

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
    public string? RatingTstamp { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gravatar")]
    public string? Gravatar { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deleted")]
    public string? Deleted { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("anonymized")]
    public string? Anonymized { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("adate")]
    public string? Adate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("udate")]
    public string? Udate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("edate")]
    public string? Edate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deleted_at")]
    public string? DeletedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created_utc_timestamp")]
    public string? CreatedUtcTimestamp { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updated_utc_timestamp")]
    public string? UpdatedUtcTimestamp { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created_timestamp")]
    public string? CreatedTimestamp { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updated_timestamp")]
    public string? UpdatedTimestamp { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created_by")]
    public string? CreatedBy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updated_by")]
    public string? UpdatedBy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("email_empty")]
    public bool? EmailEmpty { get; init; } = true;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mpp_tracking")]
    public string? MppTracking { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("links")]
    public LinksContact? Links { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("organization")]
    public JsonElement? Organization { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContactActiveCampaignApiV3OtherApi? other)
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
            && Orgname.ValueEquals(other.Orgname)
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
            && Anonymized.ValueEquals(other.Anonymized)
            && Adate.ValueEquals(other.Adate)
            && Udate.ValueEquals(other.Udate)
            && Edate.ValueEquals(other.Edate)
            && DeletedAt.ValueEquals(other.DeletedAt)
            && CreatedUtcTimestamp.ValueEquals(other.CreatedUtcTimestamp)
            && UpdatedUtcTimestamp.ValueEquals(other.UpdatedUtcTimestamp)
            && CreatedTimestamp.ValueEquals(other.CreatedTimestamp)
            && UpdatedTimestamp.ValueEquals(other.UpdatedTimestamp)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && UpdatedBy.ValueEquals(other.UpdatedBy)
            && EmailEmpty.ValueEquals(other.EmailEmpty)
            && MppTracking.ValueEquals(other.MppTracking)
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
        hash.AddValue(Orgname);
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
        hash.AddValue(Anonymized);
        hash.AddValue(Adate);
        hash.AddValue(Udate);
        hash.AddValue(Edate);
        hash.AddValue(DeletedAt);
        hash.AddValue(CreatedUtcTimestamp);
        hash.AddValue(UpdatedUtcTimestamp);
        hash.AddValue(CreatedTimestamp);
        hash.AddValue(UpdatedTimestamp);
        hash.AddValue(CreatedBy);
        hash.AddValue(UpdatedBy);
        hash.AddValue(EmailEmpty);
        hash.AddValue(MppTracking);
        hash.AddValue(Links);
        hash.AddValue(Id);
        hash.AddValue(Organization);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
