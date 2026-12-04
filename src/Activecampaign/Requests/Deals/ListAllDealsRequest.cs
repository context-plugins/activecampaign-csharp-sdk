using System;

namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the ListAllDeals operation.
/// </summary>
public sealed record ListAllDealsRequest
{
    /// <summary>
    /// Search text to use with <c>search_field</c> parameter.
    /// </summary>
    public string? FiltersSearch { get; init; }

    /// <summary>
    /// Field to search for. See <see href="https://developers.activecampaign.com/reference/deal#deals-parameters-available-values">available values</see>.
    /// </summary>
    public string? FiltersSearchField { get; init; }

    /// <summary>
    /// Filter by deal's title
    /// </summary>
    public string? FiltersTitle { get; init; }

    /// <summary>
    /// Filter by deal's stage
    /// </summary>
    public int? FiltersStage { get; init; }

    /// <summary>
    /// Filter by deal's pipeline
    /// </summary>
    public int? FiltersGroup { get; init; }

    /// <summary>
    /// Filter by deal's status.  See <see href="https://developers.activecampaign.com/reference/deal#deals-parameters-available-values">available values</see>
    /// </summary>
    public int? FiltersStatus { get; init; }

    /// <summary>
    /// Filter by deal's owner
    /// </summary>
    public int? FiltersOwner { get; init; }

    /// <summary>
    /// Filter by deal's tasks due dates. See <see href="https://developers.activecampaign.com/reference/deal#deals-parameters-available-values">available values</see>
    /// </summary>
    public string? FiltersNextdateRange { get; init; }

    /// <summary>
    /// Filter by tag names associated with deal's primary contact. See <see href="https://developers.activecampaign.com/reference/deal#deals-parameters-available-values">available values</see>.
    /// </summary>
    public string? FiltersTag { get; init; }

    /// <summary>
    /// Filter by deals that have tasks with given type
    /// </summary>
    public string? FiltersTasktype { get; init; }

    /// <summary>
    /// Returns deals that are created less than given date
    /// </summary>
    public DateTimeOffset? FiltersCreatedBefore { get; init; }

    /// <summary>
    /// Returns deals that are created greater than or equal to given date
    /// </summary>
    public DateTimeOffset? FiltersCreatedAfter { get; init; }

    /// <summary>
    /// Returns deals that are updated less than given date
    /// </summary>
    public DateTimeOffset? FiltersUpdatedBefore { get; init; }

    /// <summary>
    /// Returns deals that are updated greater than or equal to given date
    /// </summary>
    public DateTimeOffset? FiltersUpdatedAfter { get; init; }

    /// <summary>
    /// Filter by deal's primary contact's organization's id
    /// </summary>
    public int? FiltersOrganization { get; init; }

    /// <summary>
    /// In USD with dollar portion. Returns deals whose values are greater than or equal to given value
    /// </summary>
    public int? FiltersMinimumValue { get; init; }

    /// <summary>
    /// In USD with dollar portion. Returns deals whose values are less than or equal to given value
    /// </summary>
    public int? FiltersMaximumValue { get; init; }

    /// <summary>
    /// In a format of <c>&lt;score_id&gt;:&lt;score_value&gt;</c>. Returns deals whose score value is greater than given value
    /// </summary>
    public string? FiltersScoreGreaterThan { get; init; }

    /// <summary>
    /// In a format of <c>&lt;score_id&gt;:&lt;score_value&gt;</c>. Returns deals whose score value is less than given value
    /// </summary>
    public string? FiltersScoreLessThan { get; init; }

    /// <summary>
    /// In a format of <c>&lt;score_id&gt;:&lt;score_value&gt;</c>. Returns deals whose score value is equal to given value
    /// </summary>
    public string? FiltersScore { get; init; }

    /// <summary>
    /// Order by deal's title.
    /// </summary>
    public string OrdersTitle { get; init; } = "ASC";

    /// <summary>
    /// Order by deal's value.
    /// </summary>
    public string OrdersValue { get; init; } = "ASC";

    /// <summary>
    /// Order by deal's created date.
    /// </summary>
    public string OrdersCdate { get; init; } = "ASC";

    /// <summary>
    /// Order by deal's primary contact's first name.
    /// </summary>
    public string OrdersContactName { get; init; } = "ASC";

    /// <summary>
    /// Order by deal's primary contact's organization name.
    /// </summary>
    public string OrdersContactOrgname { get; init; } = "ASC";

    /// <summary>
    /// Order by deal's next task's due date first. Then append deals with no next task. Lastly append deals with overdue tasks. If dates are the same, order by deal's id.
    /// </summary>
    public string OrdersNextAction { get; init; } = "ASC";
}
