using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record FieldFieldsResponseRetrieveACustomFieldContact
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("descript")]
    public string? Descript { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isrequired")]
    public string? Isrequired { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("perstag")]
    public string? Perstag { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defval")]
    public string? Defval { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("show_in_list")]
    public string? ShowInList { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rows")]
    public string? Rows { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cols")]
    public string? Cols { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("visible")]
    public string? Visible { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("service")]
    public string? Service { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ordernum")]
    public string? Ordernum { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cdate")]
    public string? Cdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("udate")]
    public string? Udate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("options")]
    public IReadOnlyList<JsonElement>? Options { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("relations")]
    public IReadOnlyList<string>? Relations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("links")]
    public LinksActiveCampaignApiV3FieldsApi? Links { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FieldFieldsResponseRetrieveACustomFieldContact? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Title.ValueEquals(other.Title)
            && Descript.ValueEquals(other.Descript)
            && Type.ValueEquals(other.Type)
            && Isrequired.ValueEquals(other.Isrequired)
            && Perstag.ValueEquals(other.Perstag)
            && Defval.ValueEquals(other.Defval)
            && ShowInList.ValueEquals(other.ShowInList)
            && Rows.ValueEquals(other.Rows)
            && Cols.ValueEquals(other.Cols)
            && Visible.ValueEquals(other.Visible)
            && Service.ValueEquals(other.Service)
            && Ordernum.ValueEquals(other.Ordernum)
            && Cdate.ValueEquals(other.Cdate)
            && Udate.ValueEquals(other.Udate)
            && Options.ValueEquals(other.Options)
            && Relations.ValueEquals(other.Relations)
            && Links.ValueEquals(other.Links)
            && Id.ValueEquals(other.Id)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Title);
        hash.AddValue(Descript);
        hash.AddValue(Type);
        hash.AddValue(Isrequired);
        hash.AddValue(Perstag);
        hash.AddValue(Defval);
        hash.AddValue(ShowInList);
        hash.AddValue(Rows);
        hash.AddValue(Cols);
        hash.AddValue(Visible);
        hash.AddValue(Service);
        hash.AddValue(Ordernum);
        hash.AddValue(Cdate);
        hash.AddValue(Udate);
        hash.AddValue(Options);
        hash.AddValue(Relations);
        hash.AddValue(Links);
        hash.AddValue(Id);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
