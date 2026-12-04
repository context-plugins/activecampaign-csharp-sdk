using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record DealStage
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardRegion1")]
    public string? CardRegion1 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardRegion2")]
    public string? CardRegion2 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardRegion3")]
    public string? CardRegion3 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardRegion4")]
    public string? CardRegion4 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardRegion5")]
    public string? CardRegion5 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cdate")]
    public JsonElement? Cdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("color")]
    public string? Color { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dealOrder")]
    public string? DealOrder { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("group")]
    public string? Group { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("links")]
    public LinksDealStage? Links { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("order")]
    public string? Order { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("udate")]
    public JsonElement? Udate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("width")]
    public string? Width { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DealStage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CardRegion1.ValueEquals(other.CardRegion1)
            && CardRegion2.ValueEquals(other.CardRegion2)
            && CardRegion3.ValueEquals(other.CardRegion3)
            && CardRegion4.ValueEquals(other.CardRegion4)
            && CardRegion5.ValueEquals(other.CardRegion5)
            && Cdate.ValueEquals(other.Cdate)
            && Color.ValueEquals(other.Color)
            && DealOrder.ValueEquals(other.DealOrder)
            && Group.ValueEquals(other.Group)
            && Id.ValueEquals(other.Id)
            && Links.ValueEquals(other.Links)
            && Order.ValueEquals(other.Order)
            && Title.ValueEquals(other.Title)
            && Udate.ValueEquals(other.Udate)
            && Width.ValueEquals(other.Width)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CardRegion1);
        hash.AddValue(CardRegion2);
        hash.AddValue(CardRegion3);
        hash.AddValue(CardRegion4);
        hash.AddValue(CardRegion5);
        hash.AddValue(Cdate);
        hash.AddValue(Color);
        hash.AddValue(DealOrder);
        hash.AddValue(Group);
        hash.AddValue(Id);
        hash.AddValue(Links);
        hash.AddValue(Order);
        hash.AddValue(Title);
        hash.AddValue(Udate);
        hash.AddValue(Width);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
