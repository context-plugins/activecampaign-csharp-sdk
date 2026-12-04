using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record FormFormsResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("action")]
    public string? Action { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actiondata")]
    public ActiondataForm? Actiondata { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("submit")]
    public string? Submit { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("submitdata")]
    public Submitdata? Submitdata { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("url")]
    public string? Url { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("layout")]
    public string? Layout { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("body")]
    public string? Body { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("button")]
    public string? Button { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thanks")]
    public string? Thanks { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("style")]
    public StyleForm? Style { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("options")]
    public OptionsForm? Options { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cfields")]
    public IReadOnlyList<CfieldForm>? Cfields { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parentformid")]
    public string? Parentformid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userid")]
    public string? Userid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addressid")]
    public string? Addressid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cdate")]
    public string? Cdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("udate")]
    public string? Udate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entries")]
    public string? Entries { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aid")]
    public string? Aid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultscreenshot")]
    public string? Defaultscreenshot { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recent")]
    public IReadOnlyList<JsonElement>? Recent { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contacts")]
    public int? Contacts { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deals")]
    public int? Deals { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("links")]
    public LinksActiveCampaignApiV3FormsApi? Links { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("address")]
    public JsonElement? Address { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FormFormsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Action.ValueEquals(other.Action)
            && Actiondata.ValueEquals(other.Actiondata)
            && Submit.ValueEquals(other.Submit)
            && Submitdata.ValueEquals(other.Submitdata)
            && Url.ValueEquals(other.Url)
            && Layout.ValueEquals(other.Layout)
            && Title.ValueEquals(other.Title)
            && Body.ValueEquals(other.Body)
            && Button.ValueEquals(other.Button)
            && Thanks.ValueEquals(other.Thanks)
            && Style.ValueEquals(other.Style)
            && Options.ValueEquals(other.Options)
            && Cfields.ValueEquals(other.Cfields)
            && Parentformid.ValueEquals(other.Parentformid)
            && Userid.ValueEquals(other.Userid)
            && Addressid.ValueEquals(other.Addressid)
            && Cdate.ValueEquals(other.Cdate)
            && Udate.ValueEquals(other.Udate)
            && Entries.ValueEquals(other.Entries)
            && Aid.ValueEquals(other.Aid)
            && Defaultscreenshot.ValueEquals(other.Defaultscreenshot)
            && Recent.ValueEquals(other.Recent)
            && Contacts.ValueEquals(other.Contacts)
            && Deals.ValueEquals(other.Deals)
            && Links.ValueEquals(other.Links)
            && Id.ValueEquals(other.Id)
            && Address.ValueEquals(other.Address)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Action);
        hash.AddValue(Actiondata);
        hash.AddValue(Submit);
        hash.AddValue(Submitdata);
        hash.AddValue(Url);
        hash.AddValue(Layout);
        hash.AddValue(Title);
        hash.AddValue(Body);
        hash.AddValue(Button);
        hash.AddValue(Thanks);
        hash.AddValue(Style);
        hash.AddValue(Options);
        hash.AddValue(Cfields);
        hash.AddValue(Parentformid);
        hash.AddValue(Userid);
        hash.AddValue(Addressid);
        hash.AddValue(Cdate);
        hash.AddValue(Udate);
        hash.AddValue(Entries);
        hash.AddValue(Aid);
        hash.AddValue(Defaultscreenshot);
        hash.AddValue(Recent);
        hash.AddValue(Contacts);
        hash.AddValue(Deals);
        hash.AddValue(Links);
        hash.AddValue(Id);
        hash.AddValue(Address);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
