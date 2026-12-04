using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record DealTaskDealTasksResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("duedate")]
    public string? Duedate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("edate")]
    public string? Edate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public int? Status { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public JsonElement? Title { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("note")]
    public string? Note { get; init; }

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
    [JsonPropertyName("cdate")]
    public string? Cdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("udate")]
    public string? Udate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("automation")]
    public JsonElement? Automation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("doneAutomation")]
    public JsonElement? DoneAutomation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("user")]
    public string? User { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assignee")]
    public string? Assignee { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("owner")]
    public Owner? Owner { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outcomeId")]
    public JsonElement? OutcomeId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outcomeInfo")]
    public JsonElement? OutcomeInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("links")]
    public LinksDealTask? Links { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DealTaskDealTasksResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Duedate.ValueEquals(other.Duedate)
            && Edate.ValueEquals(other.Edate)
            && Status.ValueEquals(other.Status)
            && Title.ValueEquals(other.Title)
            && Note.ValueEquals(other.Note)
            && Relid.ValueEquals(other.Relid)
            && Reltype.ValueEquals(other.Reltype)
            && DealTasktype.ValueEquals(other.DealTasktype)
            && Cdate.ValueEquals(other.Cdate)
            && Udate.ValueEquals(other.Udate)
            && Automation.ValueEquals(other.Automation)
            && DoneAutomation.ValueEquals(other.DoneAutomation)
            && User.ValueEquals(other.User)
            && Assignee.ValueEquals(other.Assignee)
            && Owner.ValueEquals(other.Owner)
            && OutcomeId.ValueEquals(other.OutcomeId)
            && OutcomeInfo.ValueEquals(other.OutcomeInfo)
            && Links.ValueEquals(other.Links)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Duedate);
        hash.AddValue(Edate);
        hash.AddValue(Status);
        hash.AddValue(Title);
        hash.AddValue(Note);
        hash.AddValue(Relid);
        hash.AddValue(Reltype);
        hash.AddValue(DealTasktype);
        hash.AddValue(Cdate);
        hash.AddValue(Udate);
        hash.AddValue(Automation);
        hash.AddValue(DoneAutomation);
        hash.AddValue(User);
        hash.AddValue(Assignee);
        hash.AddValue(Owner);
        hash.AddValue(OutcomeId);
        hash.AddValue(OutcomeInfo);
        hash.AddValue(Links);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
