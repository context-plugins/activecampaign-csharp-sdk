using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record DealTask
{
    /// <summary>
    /// The title to be assigned to the task
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// The name of the relating object. Valid values are <c>contact</c> or <c>deal</c>. (see relationships table)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ownerType")]
    public string? OwnerType { get; init; } = "deal";

    /// <summary>
    /// The id of the relational object for this task
    /// </summary>
    [JsonPropertyName("relid")]
    public required int Relid { get; init; }

    /// <summary>
    /// Task status means complete or incomplete. 1 is complete and 0 is incomplete.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public int? Status { get; init; }

    /// <summary>
    /// The content describing the task
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("note")]
    public string? Note { get; init; }

    /// <summary>
    /// Due date of the task
    /// </summary>
    [JsonPropertyName("duedate")]
    public required DateTimeOffset Duedate { get; init; }

    /// <summary>
    /// The type of the task based on the available Task Types in the account
    /// </summary>
    [JsonPropertyName("dealTasktype")]
    public required int DealTasktype { get; init; }

    /// <summary>
    /// The id of an user the task will be assigned to
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assignee")]
    public int? Assignee { get; init; }

    /// <summary>
    /// Id of an automation that will be triggered when the task is created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("triggerAutomationOnCreate")]
    public int? TriggerAutomationOnCreate { get; init; }

    /// <summary>
    /// Id of an automation that will be triggered when the task is completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("doneAutomation")]
    public int? DoneAutomation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
