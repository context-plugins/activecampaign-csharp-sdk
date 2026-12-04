using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record MessageMessagesResponseUpdateAMessage
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userid")]
    public string? Userid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ed_instanceid")]
    public string? EdInstanceid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ed_version")]
    public string? EdVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cdate")]
    public string? Cdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mdate")]
    public string? Mdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fromname")]
    public string? Fromname { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fromemail")]
    public string? Fromemail { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reply2")]
    public string? Reply2 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("priority")]
    public string? Priority { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("charset")]
    public string? Charset { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("encoding")]
    public string? Encoding { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("format")]
    public string? Format { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subject")]
    public string? Subject { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preheader_text")]
    public string? PreheaderText { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("text")]
    public string? Text { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("html")]
    public string? Html { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("htmlfetch")]
    public string? Htmlfetch { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("textfetch")]
    public string? Textfetch { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hidden")]
    public string? Hidden { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preview_mime")]
    public string? PreviewMime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preview_data")]
    public JsonElement? PreviewData { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("has_predictive_content")]
    public string? HasPredictiveContent { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("links")]
    public LinksActiveCampaignApiV3MessagesApi? Links { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("user")]
    public JsonElement? User { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MessageMessagesResponseUpdateAMessage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Userid.ValueEquals(other.Userid)
            && EdInstanceid.ValueEquals(other.EdInstanceid)
            && EdVersion.ValueEquals(other.EdVersion)
            && Cdate.ValueEquals(other.Cdate)
            && Mdate.ValueEquals(other.Mdate)
            && Name.ValueEquals(other.Name)
            && Fromname.ValueEquals(other.Fromname)
            && Fromemail.ValueEquals(other.Fromemail)
            && Reply2.ValueEquals(other.Reply2)
            && Priority.ValueEquals(other.Priority)
            && Charset.ValueEquals(other.Charset)
            && Encoding.ValueEquals(other.Encoding)
            && Format.ValueEquals(other.Format)
            && Subject.ValueEquals(other.Subject)
            && PreheaderText.ValueEquals(other.PreheaderText)
            && Text.ValueEquals(other.Text)
            && Html.ValueEquals(other.Html)
            && Htmlfetch.ValueEquals(other.Htmlfetch)
            && Textfetch.ValueEquals(other.Textfetch)
            && Hidden.ValueEquals(other.Hidden)
            && PreviewMime.ValueEquals(other.PreviewMime)
            && PreviewData.ValueEquals(other.PreviewData)
            && HasPredictiveContent.ValueEquals(other.HasPredictiveContent)
            && Links.ValueEquals(other.Links)
            && Id.ValueEquals(other.Id)
            && User.ValueEquals(other.User)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Userid);
        hash.AddValue(EdInstanceid);
        hash.AddValue(EdVersion);
        hash.AddValue(Cdate);
        hash.AddValue(Mdate);
        hash.AddValue(Name);
        hash.AddValue(Fromname);
        hash.AddValue(Fromemail);
        hash.AddValue(Reply2);
        hash.AddValue(Priority);
        hash.AddValue(Charset);
        hash.AddValue(Encoding);
        hash.AddValue(Format);
        hash.AddValue(Subject);
        hash.AddValue(PreheaderText);
        hash.AddValue(Text);
        hash.AddValue(Html);
        hash.AddValue(Htmlfetch);
        hash.AddValue(Textfetch);
        hash.AddValue(Hidden);
        hash.AddValue(PreviewMime);
        hash.AddValue(PreviewData);
        hash.AddValue(HasPredictiveContent);
        hash.AddValue(Links);
        hash.AddValue(Id);
        hash.AddValue(User);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
