using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record DealTaskDealTasksResponseGetTask
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("relid")]
    public string? Relid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reltype")]
    public string? Reltype { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dealTasktype")]
    public string? DealTasktype { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("user")]
    public string? User { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assignee")]
    public string? Assignee { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("automation")]
    public JsonElement? Automation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cdate")]
    public string? Cdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("duedate")]
    public string? Duedate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("edate")]
    public string? Edate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("duration")]
    public string? Duration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("note")]
    public string? Note { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("donedate")]
    public JsonElement? Donedate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("doneAutomation")]
    public JsonElement? DoneAutomation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("udate")]
    public string? Udate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("owner")]
    public Owner? Owner { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outcomeId")]
    public int? OutcomeId { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outcomeInfo")]
    public string? OutcomeInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("links")]
    public LinksDealTask? Links { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DealTaskDealTasksResponseGetTask? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Relid.ValueEquals(other.Relid)
            && Reltype.ValueEquals(other.Reltype)
            && DealTasktype.ValueEquals(other.DealTasktype)
            && User.ValueEquals(other.User)
            && Assignee.ValueEquals(other.Assignee)
            && Automation.ValueEquals(other.Automation)
            && Cdate.ValueEquals(other.Cdate)
            && Duedate.ValueEquals(other.Duedate)
            && Edate.ValueEquals(other.Edate)
            && Duration.ValueEquals(other.Duration)
            && Status.ValueEquals(other.Status)
            && Title.ValueEquals(other.Title)
            && Note.ValueEquals(other.Note)
            && Donedate.ValueEquals(other.Donedate)
            && DoneAutomation.ValueEquals(other.DoneAutomation)
            && Udate.ValueEquals(other.Udate)
            && Owner.ValueEquals(other.Owner)
            && Id.ValueEquals(other.Id)
            && OutcomeId.ValueEquals(other.OutcomeId)
            && OutcomeInfo.ValueEquals(other.OutcomeInfo)
            && Links.ValueEquals(other.Links)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Relid);
        hash.AddValue(Reltype);
        hash.AddValue(DealTasktype);
        hash.AddValue(User);
        hash.AddValue(Assignee);
        hash.AddValue(Automation);
        hash.AddValue(Cdate);
        hash.AddValue(Duedate);
        hash.AddValue(Edate);
        hash.AddValue(Duration);
        hash.AddValue(Status);
        hash.AddValue(Title);
        hash.AddValue(Note);
        hash.AddValue(Donedate);
        hash.AddValue(DoneAutomation);
        hash.AddValue(Udate);
        hash.AddValue(Owner);
        hash.AddValue(Id);
        hash.AddValue(OutcomeId);
        hash.AddValue(OutcomeInfo);
        hash.AddValue(Links);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
