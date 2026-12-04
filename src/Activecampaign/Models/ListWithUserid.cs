using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record ListWithUserid
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stringid")]
    public string? Stringid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userid")]
    public string? Userid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cdate")]
    public string? Cdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("p_use_tracking")]
    public string? PUseTracking { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("p_use_analytics_read")]
    public string? PUseAnalyticsRead { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("p_use_analytics_link")]
    public string? PUseAnalyticsLink { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("p_use_twitter")]
    public string? PUseTwitter { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("p_use_facebook")]
    public string? PUseFacebook { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("p_embed_image")]
    public string? PEmbedImage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("p_use_captcha")]
    public string? PUseCaptcha { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("send_last_broadcast")]
    public string? SendLastBroadcast { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("private")]
    public string? Private { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("analytics_domains")]
    public JsonElement? AnalyticsDomains { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("analytics_source")]
    public string? AnalyticsSource { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("analytics_ua")]
    public string? AnalyticsUa { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("twitter_token")]
    public string? TwitterToken { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("twitter_token_secret")]
    public string? TwitterTokenSecret { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("facebook_session")]
    public JsonElement? FacebookSession { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("carboncopy")]
    public JsonElement? Carboncopy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subscription_notify")]
    public JsonElement? SubscriptionNotify { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unsubscription_notify")]
    public JsonElement? UnsubscriptionNotify { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("require_name")]
    public string? RequireName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("get_unsubscribe_reason")]
    public string? GetUnsubscribeReason { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("to_name")]
    public string? ToName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("optinoptout")]
    public string? Optinoptout { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sender_name")]
    public string? SenderName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sender_addr1")]
    public string? SenderAddr1 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sender_addr2")]
    public string? SenderAddr2 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sender_city")]
    public string? SenderCity { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sender_state")]
    public string? SenderState { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sender_zip")]
    public string? SenderZip { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sender_country")]
    public string? SenderCountry { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sender_phone")]
    public string? SenderPhone { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sender_url")]
    public string? SenderUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sender_reminder")]
    public string? SenderReminder { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fulladdress")]
    public string? Fulladdress { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("optinmessageid")]
    public string? Optinmessageid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("optoutconf")]
    public string? Optoutconf { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deletestamp")]
    public JsonElement? Deletestamp { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("udate")]
    public JsonElement? Udate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("links")]
    public LinksActiveCampaignApiV3ListsApi? Links { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("user")]
    public string? User { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListWithUserid? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Stringid.ValueEquals(other.Stringid)
            && Userid.ValueEquals(other.Userid)
            && Name.ValueEquals(other.Name)
            && Cdate.ValueEquals(other.Cdate)
            && PUseTracking.ValueEquals(other.PUseTracking)
            && PUseAnalyticsRead.ValueEquals(other.PUseAnalyticsRead)
            && PUseAnalyticsLink.ValueEquals(other.PUseAnalyticsLink)
            && PUseTwitter.ValueEquals(other.PUseTwitter)
            && PUseFacebook.ValueEquals(other.PUseFacebook)
            && PEmbedImage.ValueEquals(other.PEmbedImage)
            && PUseCaptcha.ValueEquals(other.PUseCaptcha)
            && SendLastBroadcast.ValueEquals(other.SendLastBroadcast)
            && Private.ValueEquals(other.Private)
            && AnalyticsDomains.ValueEquals(other.AnalyticsDomains)
            && AnalyticsSource.ValueEquals(other.AnalyticsSource)
            && AnalyticsUa.ValueEquals(other.AnalyticsUa)
            && TwitterToken.ValueEquals(other.TwitterToken)
            && TwitterTokenSecret.ValueEquals(other.TwitterTokenSecret)
            && FacebookSession.ValueEquals(other.FacebookSession)
            && Carboncopy.ValueEquals(other.Carboncopy)
            && SubscriptionNotify.ValueEquals(other.SubscriptionNotify)
            && UnsubscriptionNotify.ValueEquals(other.UnsubscriptionNotify)
            && RequireName.ValueEquals(other.RequireName)
            && GetUnsubscribeReason.ValueEquals(other.GetUnsubscribeReason)
            && ToName.ValueEquals(other.ToName)
            && Optinoptout.ValueEquals(other.Optinoptout)
            && SenderName.ValueEquals(other.SenderName)
            && SenderAddr1.ValueEquals(other.SenderAddr1)
            && SenderAddr2.ValueEquals(other.SenderAddr2)
            && SenderCity.ValueEquals(other.SenderCity)
            && SenderState.ValueEquals(other.SenderState)
            && SenderZip.ValueEquals(other.SenderZip)
            && SenderCountry.ValueEquals(other.SenderCountry)
            && SenderPhone.ValueEquals(other.SenderPhone)
            && SenderUrl.ValueEquals(other.SenderUrl)
            && SenderReminder.ValueEquals(other.SenderReminder)
            && Fulladdress.ValueEquals(other.Fulladdress)
            && Optinmessageid.ValueEquals(other.Optinmessageid)
            && Optoutconf.ValueEquals(other.Optoutconf)
            && Deletestamp.ValueEquals(other.Deletestamp)
            && Udate.ValueEquals(other.Udate)
            && Links.ValueEquals(other.Links)
            && Id.ValueEquals(other.Id)
            && User.ValueEquals(other.User)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Stringid);
        hash.AddValue(Userid);
        hash.AddValue(Name);
        hash.AddValue(Cdate);
        hash.AddValue(PUseTracking);
        hash.AddValue(PUseAnalyticsRead);
        hash.AddValue(PUseAnalyticsLink);
        hash.AddValue(PUseTwitter);
        hash.AddValue(PUseFacebook);
        hash.AddValue(PEmbedImage);
        hash.AddValue(PUseCaptcha);
        hash.AddValue(SendLastBroadcast);
        hash.AddValue(Private);
        hash.AddValue(AnalyticsDomains);
        hash.AddValue(AnalyticsSource);
        hash.AddValue(AnalyticsUa);
        hash.AddValue(TwitterToken);
        hash.AddValue(TwitterTokenSecret);
        hash.AddValue(FacebookSession);
        hash.AddValue(Carboncopy);
        hash.AddValue(SubscriptionNotify);
        hash.AddValue(UnsubscriptionNotify);
        hash.AddValue(RequireName);
        hash.AddValue(GetUnsubscribeReason);
        hash.AddValue(ToName);
        hash.AddValue(Optinoptout);
        hash.AddValue(SenderName);
        hash.AddValue(SenderAddr1);
        hash.AddValue(SenderAddr2);
        hash.AddValue(SenderCity);
        hash.AddValue(SenderState);
        hash.AddValue(SenderZip);
        hash.AddValue(SenderCountry);
        hash.AddValue(SenderPhone);
        hash.AddValue(SenderUrl);
        hash.AddValue(SenderReminder);
        hash.AddValue(Fulladdress);
        hash.AddValue(Optinmessageid);
        hash.AddValue(Optoutconf);
        hash.AddValue(Deletestamp);
        hash.AddValue(Udate);
        hash.AddValue(Links);
        hash.AddValue(Id);
        hash.AddValue(User);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
