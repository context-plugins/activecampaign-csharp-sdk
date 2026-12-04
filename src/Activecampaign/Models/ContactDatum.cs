using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record ContactDatum
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contact")]
    public string? Contact { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tstamp")]
    public string? Tstamp { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("geoTstamp")]
    public JsonElement? GeoTstamp { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("geoIp4")]
    public string? GeoIp4 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("geoCountry2")]
    public string? GeoCountry2 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("geo_country")]
    public string? GeoCountry { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("geoState")]
    public string? GeoState { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("geoCity")]
    public string? GeoCity { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("geoZip")]
    public string? GeoZip { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("geoArea")]
    public string? GeoArea { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("geoLat")]
    public string? GeoLat { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("geoLon")]
    public string? GeoLon { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("geoTz")]
    public string? GeoTz { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("geoTzOffset")]
    public string? GeoTzOffset { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ga_campaign_source")]
    public string? GaCampaignSource { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ga_campaign_name")]
    public string? GaCampaignName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ga_campaign_medium")]
    public string? GaCampaignMedium { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ga_campaign_term")]
    public string? GaCampaignTerm { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ga_campaign_content")]
    public string? GaCampaignContent { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ga_campaign_customsegment")]
    public string? GaCampaignCustomsegment { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ga_first_visit")]
    public JsonElement? GaFirstVisit { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ga_times_visited")]
    public string? GaTimesVisited { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fb_id")]
    public string? FbId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fb_name")]
    public string? FbName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tw_id")]
    public string? TwId { get; init; }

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
    [JsonPropertyName("links")]
    public IReadOnlyList<JsonElement>? Links { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContactDatum? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Contact.ValueEquals(other.Contact)
            && Tstamp.ValueEquals(other.Tstamp)
            && GeoTstamp.ValueEquals(other.GeoTstamp)
            && GeoIp4.ValueEquals(other.GeoIp4)
            && GeoCountry2.ValueEquals(other.GeoCountry2)
            && GeoCountry.ValueEquals(other.GeoCountry)
            && GeoState.ValueEquals(other.GeoState)
            && GeoCity.ValueEquals(other.GeoCity)
            && GeoZip.ValueEquals(other.GeoZip)
            && GeoArea.ValueEquals(other.GeoArea)
            && GeoLat.ValueEquals(other.GeoLat)
            && GeoLon.ValueEquals(other.GeoLon)
            && GeoTz.ValueEquals(other.GeoTz)
            && GeoTzOffset.ValueEquals(other.GeoTzOffset)
            && GaCampaignSource.ValueEquals(other.GaCampaignSource)
            && GaCampaignName.ValueEquals(other.GaCampaignName)
            && GaCampaignMedium.ValueEquals(other.GaCampaignMedium)
            && GaCampaignTerm.ValueEquals(other.GaCampaignTerm)
            && GaCampaignContent.ValueEquals(other.GaCampaignContent)
            && GaCampaignCustomsegment.ValueEquals(other.GaCampaignCustomsegment)
            && GaFirstVisit.ValueEquals(other.GaFirstVisit)
            && GaTimesVisited.ValueEquals(other.GaTimesVisited)
            && FbId.ValueEquals(other.FbId)
            && FbName.ValueEquals(other.FbName)
            && TwId.ValueEquals(other.TwId)
            && CreatedTimestamp.ValueEquals(other.CreatedTimestamp)
            && UpdatedTimestamp.ValueEquals(other.UpdatedTimestamp)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && UpdatedBy.ValueEquals(other.UpdatedBy)
            && Links.ValueEquals(other.Links)
            && Id.ValueEquals(other.Id)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Contact);
        hash.AddValue(Tstamp);
        hash.AddValue(GeoTstamp);
        hash.AddValue(GeoIp4);
        hash.AddValue(GeoCountry2);
        hash.AddValue(GeoCountry);
        hash.AddValue(GeoState);
        hash.AddValue(GeoCity);
        hash.AddValue(GeoZip);
        hash.AddValue(GeoArea);
        hash.AddValue(GeoLat);
        hash.AddValue(GeoLon);
        hash.AddValue(GeoTz);
        hash.AddValue(GeoTzOffset);
        hash.AddValue(GaCampaignSource);
        hash.AddValue(GaCampaignName);
        hash.AddValue(GaCampaignMedium);
        hash.AddValue(GaCampaignTerm);
        hash.AddValue(GaCampaignContent);
        hash.AddValue(GaCampaignCustomsegment);
        hash.AddValue(GaFirstVisit);
        hash.AddValue(GaTimesVisited);
        hash.AddValue(FbId);
        hash.AddValue(FbName);
        hash.AddValue(TwId);
        hash.AddValue(CreatedTimestamp);
        hash.AddValue(UpdatedTimestamp);
        hash.AddValue(CreatedBy);
        hash.AddValue(UpdatedBy);
        hash.AddValue(Links);
        hash.AddValue(Id);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
