using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record DealTaskDealTasktypesDealTasksResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("automation")]
    public JsonElement? Automation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cdate")]
    public string? Cdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dealTasktype")]
    public string? DealTasktype { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("doneAutomation")]
    public JsonElement? DoneAutomation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("donedate")]
    public JsonElement? Donedate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("duedate")]
    public string? Duedate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("duration")]
    public string? Duration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("edate")]
    public string? Edate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("links")]
    public LinksDealTaskDealTasktypesDealTasksResponse? Links { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("note")]
    public string? Note { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("owner")]
    public Owner? Owner { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("relid")]
    public string? Relid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reltype")]
    public string? Reltype { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("udate")]
    public string? Udate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("user")]
    public string? User { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DealTaskDealTasktypesDealTasksResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Automation.ValueEquals(other.Automation)
            && Cdate.ValueEquals(other.Cdate)
            && DealTasktype.ValueEquals(other.DealTasktype)
            && DoneAutomation.ValueEquals(other.DoneAutomation)
            && Donedate.ValueEquals(other.Donedate)
            && Duedate.ValueEquals(other.Duedate)
            && Duration.ValueEquals(other.Duration)
            && Edate.ValueEquals(other.Edate)
            && Id.ValueEquals(other.Id)
            && Links.ValueEquals(other.Links)
            && Note.ValueEquals(other.Note)
            && Owner.ValueEquals(other.Owner)
            && Relid.ValueEquals(other.Relid)
            && Reltype.ValueEquals(other.Reltype)
            && Status.ValueEquals(other.Status)
            && Title.ValueEquals(other.Title)
            && Udate.ValueEquals(other.Udate)
            && User.ValueEquals(other.User)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Automation);
        hash.AddValue(Cdate);
        hash.AddValue(DealTasktype);
        hash.AddValue(DoneAutomation);
        hash.AddValue(Donedate);
        hash.AddValue(Duedate);
        hash.AddValue(Duration);
        hash.AddValue(Edate);
        hash.AddValue(Id);
        hash.AddValue(Links);
        hash.AddValue(Note);
        hash.AddValue(Owner);
        hash.AddValue(Relid);
        hash.AddValue(Reltype);
        hash.AddValue(Status);
        hash.AddValue(Title);
        hash.AddValue(Udate);
        hash.AddValue(User);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
