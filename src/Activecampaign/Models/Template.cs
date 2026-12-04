using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record Template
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
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subject")]
    public JsonElement? Subject { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("content")]
    public string? Content { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("categoryid")]
    public string? Categoryid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("used")]
    public string? Used { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("waitpreview")]
    public string? Waitpreview { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("importnum")]
    public string? Importnum { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mdate")]
    public string? Mdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preview_content")]
    public JsonElement? PreviewContent { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modified")]
    public string? Modified { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hidden")]
    public string? Hidden { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("links")]
    public IReadOnlyList<JsonElement>? Links { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Template? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Userid.ValueEquals(other.Userid)
            && EdInstanceid.ValueEquals(other.EdInstanceid)
            && EdVersion.ValueEquals(other.EdVersion)
            && Name.ValueEquals(other.Name)
            && Subject.ValueEquals(other.Subject)
            && Content.ValueEquals(other.Content)
            && Categoryid.ValueEquals(other.Categoryid)
            && Used.ValueEquals(other.Used)
            && Waitpreview.ValueEquals(other.Waitpreview)
            && Importnum.ValueEquals(other.Importnum)
            && Mdate.ValueEquals(other.Mdate)
            && PreviewContent.ValueEquals(other.PreviewContent)
            && Modified.ValueEquals(other.Modified)
            && Hidden.ValueEquals(other.Hidden)
            && Links.ValueEquals(other.Links)
            && Id.ValueEquals(other.Id)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Userid);
        hash.AddValue(EdInstanceid);
        hash.AddValue(EdVersion);
        hash.AddValue(Name);
        hash.AddValue(Subject);
        hash.AddValue(Content);
        hash.AddValue(Categoryid);
        hash.AddValue(Used);
        hash.AddValue(Waitpreview);
        hash.AddValue(Importnum);
        hash.AddValue(Mdate);
        hash.AddValue(PreviewContent);
        hash.AddValue(Modified);
        hash.AddValue(Hidden);
        hash.AddValue(Links);
        hash.AddValue(Id);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
