using System;

namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the ListAllTasks operation.
/// </summary>
public sealed record ListAllTasksRequest
{
    /// <summary>
    /// The title to be assigned to the task
    /// </summary>
    public string? FiltersTitle { get; init; }

    /// <summary>
    /// The name of the relating object (see relationships table)
    /// </summary>
    public string? FiltersReltype { get; init; }

    /// <summary>
    /// The id of the relational object for this task
    /// </summary>
    public int? FiltersRelid { get; init; }

    /// <summary>
    /// Task status means complete or incomplete. 1 is complete and 0 is incomplete.
    /// </summary>
    public int? FiltersStatus { get; init; }

    /// <summary>
    /// The content describing the task
    /// </summary>
    public string? FiltersNote { get; init; }

    /// <summary>
    /// Due date of the task
    /// </summary>
    public DateTimeOffset? FiltersDuedate { get; init; }

    /// <summary>
    /// The type of the task based on the available Task Types in the account
    /// </summary>
    public int? FiltersDTasktypeid { get; init; }

    /// <summary>
    /// User ID this task belongs to
    /// </summary>
    public int? FiltersUserid { get; init; }

    /// <summary>
    /// Filter deal tasks that are due after a specific date
    /// </summary>
    public string? FiltersDueAfter { get; init; }

    /// <summary>
    /// Filter deal tasks that are due before a specific date
    /// </summary>
    public string? FitlersDueBefore { get; init; }

    /// <summary>
    /// Filter deal tasks that are due between specific date range (YYYY-MM-DD+YYYY-MM-DD format) or get categorized tasks (upcoming, scheduled, overdue values)
    /// </summary>
    public string? FiltersDuedateRange { get; init; }

    /// <summary>
    /// The id of the user a task is assigned to
    /// </summary>
    public int? FiltersAssigneeUserid { get; init; }

    /// <summary>
    /// The id of a task outcome that the task belongs to.
    /// </summary>
    public int? FiltersOutcomeId { get; init; }
}
