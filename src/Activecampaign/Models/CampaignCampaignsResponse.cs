using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record CampaignCampaignsResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userid")]
    public string? Userid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("segmentid")]
    public string? Segmentid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bounceid")]
    public string? Bounceid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("realcid")]
    public string? Realcid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sendid")]
    public string? Sendid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("threadid")]
    public string? Threadid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("seriesid")]
    public string? Seriesid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("formid")]
    public string? Formid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("basetemplateid")]
    public string? Basetemplateid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("basemessageid")]
    public string? Basemessageid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addressid")]
    public string? Addressid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source")]
    public string? Source { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cdate")]
    public string? Cdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mdate")]
    public string? Mdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sdate")]
    public JsonElement? Sdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ldate")]
    public JsonElement? Ldate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("send_amt")]
    public string? SendAmt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total_amt")]
    public string? TotalAmt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("opens")]
    public string? Opens { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uniqueopens")]
    public string? Uniqueopens { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("linkclicks")]
    public string? Linkclicks { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uniquelinkclicks")]
    public string? Uniquelinkclicks { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subscriberclicks")]
    public string? Subscriberclicks { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("forwards")]
    public string? Forwards { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uniqueforwards")]
    public string? Uniqueforwards { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hardbounces")]
    public string? Hardbounces { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("softbounces")]
    public string? Softbounces { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unsubscribes")]
    public string? Unsubscribes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unsubreasons")]
    public string? Unsubreasons { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updates")]
    public string? Updates { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("socialshares")]
    public string? Socialshares { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replies")]
    public string? Replies { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uniquereplies")]
    public string? Uniquereplies { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("public")]
    public string? Public { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mail_transfer")]
    public string? MailTransfer { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mail_send")]
    public string? MailSend { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mail_cleanup")]
    public string? MailCleanup { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mailer_log_file")]
    public string? MailerLogFile { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tracklinks")]
    public string? Tracklinks { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tracklinksanalytics")]
    public string? Tracklinksanalytics { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trackreads")]
    public string? Trackreads { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trackreadsanalytics")]
    public string? Trackreadsanalytics { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("analytics_campaign_name")]
    public string? AnalyticsCampaignName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tweet")]
    public string? Tweet { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("facebook")]
    public string? Facebook { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("survey")]
    public string? Survey { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("embed_images")]
    public string? EmbedImages { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("htmlunsub")]
    public string? Htmlunsub { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("textunsub")]
    public string? Textunsub { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("htmlunsubdata")]
    public JsonElement? Htmlunsubdata { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("textunsubdata")]
    public JsonElement? Textunsubdata { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recurring")]
    public string? Recurring { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("willrecur")]
    public string? Willrecur { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("split_type")]
    public string? SplitType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("split_content")]
    public string? SplitContent { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("split_offset")]
    public string? SplitOffset { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("split_offset_type")]
    public string? SplitOffsetType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("split_winner_messageid")]
    public string? SplitWinnerMessageid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("split_winner_awaiting")]
    public string? SplitWinnerAwaiting { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("responder_offset")]
    public string? ResponderOffset { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("responder_type")]
    public string? ResponderType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("responder_existing")]
    public string? ResponderExisting { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reminder_field")]
    public string? ReminderField { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reminder_format")]
    public JsonElement? ReminderFormat { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reminder_type")]
    public string? ReminderType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reminder_offset")]
    public string? ReminderOffset { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reminder_offset_type")]
    public string? ReminderOffsetType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reminder_offset_sign")]
    public string? ReminderOffsetSign { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reminder_last_cron_run")]
    public JsonElement? ReminderLastCronRun { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activerss_interval")]
    public string? ActiverssInterval { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activerss_url")]
    public JsonElement? ActiverssUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activerss_items")]
    public string? ActiverssItems { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ip4")]
    public string? Ip4 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("laststep")]
    public string? Laststep { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("managetext")]
    public string? Managetext { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schedule")]
    public string? Schedule { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduleddate")]
    public JsonElement? Scheduleddate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("waitpreview")]
    public string? Waitpreview { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deletestamp")]
    public JsonElement? Deletestamp { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replysys")]
    public string? Replysys { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("links")]
    public LinksCampaign? Links { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("user")]
    public string? User { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("automation")]
    public JsonElement? Automation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CampaignCampaignsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && Userid.ValueEquals(other.Userid)
            && Segmentid.ValueEquals(other.Segmentid)
            && Bounceid.ValueEquals(other.Bounceid)
            && Realcid.ValueEquals(other.Realcid)
            && Sendid.ValueEquals(other.Sendid)
            && Threadid.ValueEquals(other.Threadid)
            && Seriesid.ValueEquals(other.Seriesid)
            && Formid.ValueEquals(other.Formid)
            && Basetemplateid.ValueEquals(other.Basetemplateid)
            && Basemessageid.ValueEquals(other.Basemessageid)
            && Addressid.ValueEquals(other.Addressid)
            && Source.ValueEquals(other.Source)
            && Name.ValueEquals(other.Name)
            && Cdate.ValueEquals(other.Cdate)
            && Mdate.ValueEquals(other.Mdate)
            && Sdate.ValueEquals(other.Sdate)
            && Ldate.ValueEquals(other.Ldate)
            && SendAmt.ValueEquals(other.SendAmt)
            && TotalAmt.ValueEquals(other.TotalAmt)
            && Opens.ValueEquals(other.Opens)
            && Uniqueopens.ValueEquals(other.Uniqueopens)
            && Linkclicks.ValueEquals(other.Linkclicks)
            && Uniquelinkclicks.ValueEquals(other.Uniquelinkclicks)
            && Subscriberclicks.ValueEquals(other.Subscriberclicks)
            && Forwards.ValueEquals(other.Forwards)
            && Uniqueforwards.ValueEquals(other.Uniqueforwards)
            && Hardbounces.ValueEquals(other.Hardbounces)
            && Softbounces.ValueEquals(other.Softbounces)
            && Unsubscribes.ValueEquals(other.Unsubscribes)
            && Unsubreasons.ValueEquals(other.Unsubreasons)
            && Updates.ValueEquals(other.Updates)
            && Socialshares.ValueEquals(other.Socialshares)
            && Replies.ValueEquals(other.Replies)
            && Uniquereplies.ValueEquals(other.Uniquereplies)
            && Status.ValueEquals(other.Status)
            && Public.ValueEquals(other.Public)
            && MailTransfer.ValueEquals(other.MailTransfer)
            && MailSend.ValueEquals(other.MailSend)
            && MailCleanup.ValueEquals(other.MailCleanup)
            && MailerLogFile.ValueEquals(other.MailerLogFile)
            && Tracklinks.ValueEquals(other.Tracklinks)
            && Tracklinksanalytics.ValueEquals(other.Tracklinksanalytics)
            && Trackreads.ValueEquals(other.Trackreads)
            && Trackreadsanalytics.ValueEquals(other.Trackreadsanalytics)
            && AnalyticsCampaignName.ValueEquals(other.AnalyticsCampaignName)
            && Tweet.ValueEquals(other.Tweet)
            && Facebook.ValueEquals(other.Facebook)
            && Survey.ValueEquals(other.Survey)
            && EmbedImages.ValueEquals(other.EmbedImages)
            && Htmlunsub.ValueEquals(other.Htmlunsub)
            && Textunsub.ValueEquals(other.Textunsub)
            && Htmlunsubdata.ValueEquals(other.Htmlunsubdata)
            && Textunsubdata.ValueEquals(other.Textunsubdata)
            && Recurring.ValueEquals(other.Recurring)
            && Willrecur.ValueEquals(other.Willrecur)
            && SplitType.ValueEquals(other.SplitType)
            && SplitContent.ValueEquals(other.SplitContent)
            && SplitOffset.ValueEquals(other.SplitOffset)
            && SplitOffsetType.ValueEquals(other.SplitOffsetType)
            && SplitWinnerMessageid.ValueEquals(other.SplitWinnerMessageid)
            && SplitWinnerAwaiting.ValueEquals(other.SplitWinnerAwaiting)
            && ResponderOffset.ValueEquals(other.ResponderOffset)
            && ResponderType.ValueEquals(other.ResponderType)
            && ResponderExisting.ValueEquals(other.ResponderExisting)
            && ReminderField.ValueEquals(other.ReminderField)
            && ReminderFormat.ValueEquals(other.ReminderFormat)
            && ReminderType.ValueEquals(other.ReminderType)
            && ReminderOffset.ValueEquals(other.ReminderOffset)
            && ReminderOffsetType.ValueEquals(other.ReminderOffsetType)
            && ReminderOffsetSign.ValueEquals(other.ReminderOffsetSign)
            && ReminderLastCronRun.ValueEquals(other.ReminderLastCronRun)
            && ActiverssInterval.ValueEquals(other.ActiverssInterval)
            && ActiverssUrl.ValueEquals(other.ActiverssUrl)
            && ActiverssItems.ValueEquals(other.ActiverssItems)
            && Ip4.ValueEquals(other.Ip4)
            && Laststep.ValueEquals(other.Laststep)
            && Managetext.ValueEquals(other.Managetext)
            && Schedule.ValueEquals(other.Schedule)
            && Scheduleddate.ValueEquals(other.Scheduleddate)
            && Waitpreview.ValueEquals(other.Waitpreview)
            && Deletestamp.ValueEquals(other.Deletestamp)
            && Replysys.ValueEquals(other.Replysys)
            && Links.ValueEquals(other.Links)
            && Id.ValueEquals(other.Id)
            && User.ValueEquals(other.User)
            && Automation.ValueEquals(other.Automation)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(Userid);
        hash.AddValue(Segmentid);
        hash.AddValue(Bounceid);
        hash.AddValue(Realcid);
        hash.AddValue(Sendid);
        hash.AddValue(Threadid);
        hash.AddValue(Seriesid);
        hash.AddValue(Formid);
        hash.AddValue(Basetemplateid);
        hash.AddValue(Basemessageid);
        hash.AddValue(Addressid);
        hash.AddValue(Source);
        hash.AddValue(Name);
        hash.AddValue(Cdate);
        hash.AddValue(Mdate);
        hash.AddValue(Sdate);
        hash.AddValue(Ldate);
        hash.AddValue(SendAmt);
        hash.AddValue(TotalAmt);
        hash.AddValue(Opens);
        hash.AddValue(Uniqueopens);
        hash.AddValue(Linkclicks);
        hash.AddValue(Uniquelinkclicks);
        hash.AddValue(Subscriberclicks);
        hash.AddValue(Forwards);
        hash.AddValue(Uniqueforwards);
        hash.AddValue(Hardbounces);
        hash.AddValue(Softbounces);
        hash.AddValue(Unsubscribes);
        hash.AddValue(Unsubreasons);
        hash.AddValue(Updates);
        hash.AddValue(Socialshares);
        hash.AddValue(Replies);
        hash.AddValue(Uniquereplies);
        hash.AddValue(Status);
        hash.AddValue(Public);
        hash.AddValue(MailTransfer);
        hash.AddValue(MailSend);
        hash.AddValue(MailCleanup);
        hash.AddValue(MailerLogFile);
        hash.AddValue(Tracklinks);
        hash.AddValue(Tracklinksanalytics);
        hash.AddValue(Trackreads);
        hash.AddValue(Trackreadsanalytics);
        hash.AddValue(AnalyticsCampaignName);
        hash.AddValue(Tweet);
        hash.AddValue(Facebook);
        hash.AddValue(Survey);
        hash.AddValue(EmbedImages);
        hash.AddValue(Htmlunsub);
        hash.AddValue(Textunsub);
        hash.AddValue(Htmlunsubdata);
        hash.AddValue(Textunsubdata);
        hash.AddValue(Recurring);
        hash.AddValue(Willrecur);
        hash.AddValue(SplitType);
        hash.AddValue(SplitContent);
        hash.AddValue(SplitOffset);
        hash.AddValue(SplitOffsetType);
        hash.AddValue(SplitWinnerMessageid);
        hash.AddValue(SplitWinnerAwaiting);
        hash.AddValue(ResponderOffset);
        hash.AddValue(ResponderType);
        hash.AddValue(ResponderExisting);
        hash.AddValue(ReminderField);
        hash.AddValue(ReminderFormat);
        hash.AddValue(ReminderType);
        hash.AddValue(ReminderOffset);
        hash.AddValue(ReminderOffsetType);
        hash.AddValue(ReminderOffsetSign);
        hash.AddValue(ReminderLastCronRun);
        hash.AddValue(ActiverssInterval);
        hash.AddValue(ActiverssUrl);
        hash.AddValue(ActiverssItems);
        hash.AddValue(Ip4);
        hash.AddValue(Laststep);
        hash.AddValue(Managetext);
        hash.AddValue(Schedule);
        hash.AddValue(Scheduleddate);
        hash.AddValue(Waitpreview);
        hash.AddValue(Deletestamp);
        hash.AddValue(Replysys);
        hash.AddValue(Links);
        hash.AddValue(Id);
        hash.AddValue(User);
        hash.AddValue(Automation);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
