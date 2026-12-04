using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record ContactAutomationContactAutomationsResponseRetrieveAContactautomation
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contact")]
    public string? Contact { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("seriesid")]
    public string? Seriesid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startid")]
    public string? Startid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("batchid")]
    public JsonElement? Batchid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("adddate")]
    public string? Adddate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("remdate")]
    public string? Remdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timespan")]
    public string? Timespan { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastblock")]
    public string? Lastblock { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastlogid")]
    public string? Lastlogid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastdate")]
    public string? Lastdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completedElements")]
    public string? CompletedElements { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalElements")]
    public string? TotalElements { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completed")]
    public int? Completed { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completeValue")]
    public int? CompleteValue { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("links")]
    public LinksWithAutomation? Links { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("automation")]
    public string? Automation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContactAutomationContactAutomationsResponseRetrieveAContactautomation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Contact.ValueEquals(other.Contact)
            && Seriesid.ValueEquals(other.Seriesid)
            && Startid.ValueEquals(other.Startid)
            && Status.ValueEquals(other.Status)
            && Batchid.ValueEquals(other.Batchid)
            && Adddate.ValueEquals(other.Adddate)
            && Remdate.ValueEquals(other.Remdate)
            && Timespan.ValueEquals(other.Timespan)
            && Lastblock.ValueEquals(other.Lastblock)
            && Lastlogid.ValueEquals(other.Lastlogid)
            && Lastdate.ValueEquals(other.Lastdate)
            && CompletedElements.ValueEquals(other.CompletedElements)
            && TotalElements.ValueEquals(other.TotalElements)
            && Completed.ValueEquals(other.Completed)
            && CompleteValue.ValueEquals(other.CompleteValue)
            && Links.ValueEquals(other.Links)
            && Id.ValueEquals(other.Id)
            && Automation.ValueEquals(other.Automation)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Contact);
        hash.AddValue(Seriesid);
        hash.AddValue(Startid);
        hash.AddValue(Status);
        hash.AddValue(Batchid);
        hash.AddValue(Adddate);
        hash.AddValue(Remdate);
        hash.AddValue(Timespan);
        hash.AddValue(Lastblock);
        hash.AddValue(Lastlogid);
        hash.AddValue(Lastdate);
        hash.AddValue(CompletedElements);
        hash.AddValue(TotalElements);
        hash.AddValue(Completed);
        hash.AddValue(CompleteValue);
        hash.AddValue(Links);
        hash.AddValue(Id);
        hash.AddValue(Automation);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
