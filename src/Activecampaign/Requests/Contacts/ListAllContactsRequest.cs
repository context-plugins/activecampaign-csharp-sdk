using System;
using Activecampaign.Models.Enums;

namespace Activecampaign.Requests.Contacts;

/// <summary>
/// The inputs of the ListAllContacts operation.
/// </summary>
public sealed record ListAllContactsRequest
{
    /// <summary>
    /// Filter contacts by ID. Can be repeated for multiple IDs. Example: ids[]=1&amp;ids[]=2&amp;ids[]=42
    /// </summary>
    public string? Ids { get; init; }

    /// <summary>
    /// Email address of the contact you want to get
    /// </summary>
    public string? Email { get; init; }

    /// <summary>
    /// Filter contacts that contain the given value in the email address
    /// </summary>
    public string? EmailLike { get; init; }

    /// <summary>
    /// Exclude from the response the contact with the given ID
    /// </summary>
    public int? Exclude { get; init; }

    /// <summary>
    /// Filter contacts associated with the given form
    /// </summary>
    public int? Formid { get; init; }

    /// <summary>
    /// Only include contacts with an ID greater than the given ID
    /// </summary>
    public int? IdGreater { get; init; }

    /// <summary>
    /// Only include contacts with an ID less than the given ID
    /// </summary>
    public int? IdLess { get; init; }

    /// <summary>
    /// Filter contacts associated with the given list
    /// </summary>
    public string? Listid { get; init; }

    /// <summary>
    /// Filter contacts where the phone number starts with the given value
    /// </summary>
    public string? Phone { get; init; }

    /// <summary>
    /// (Deprecated) Please use Account-Contact end points. Filter contacts associated with the given organization ID
    /// </summary>
    public int? Organization { get; init; }

    /// <summary>
    /// Filter contacts that match the given value in the contact names, organization, phone or email
    /// </summary>
    public string Search { get; init; } = "null";

    /// <summary>
    /// Return only contacts that match a list segment. The first API call within 1 hour or an API call with the param <c>forceQuery=1</c> will kick off an new segment request. When the segment results are ready, subsequent API calls without the <c>forceQuery</c> param will return contacts that match the segment - timeout 1hr)
    /// </summary>
    public string? Segmentid { get; init; }

    /// <summary>
    /// Filter contacts associated with the given automation
    /// </summary>
    public int? Seriesid { get; init; }

    /// <summary>
    /// See <see href="https://developers.activecampaign.com/reference/contact">available values</see>
    /// </summary>
    public int Status { get; init; } = -1;

    /// <summary>
    /// Filter contacts associated with the given tag
    /// </summary>
    public int? Tagid { get; init; }

    /// <summary>
    /// Filter contacts that were created prior to this date
    /// </summary>
    public DateTimeOffset? FiltersCreatedBefore { get; init; }

    /// <summary>
    /// Filter contacts that were created after this date
    /// </summary>
    public DateTimeOffset? FiltersCreatedAfter { get; init; }

    /// <summary>
    /// Filter contacts that were updated before this date
    /// </summary>
    public DateTimeOffset? FiltersUpdatedBefore { get; init; }

    /// <summary>
    /// Filter contacts that were updated after this date
    /// </summary>
    public DateTimeOffset? FiltersUpdatedAfter { get; init; }

    /// <summary>
    /// Filter by contacts in the wait queue of an automation block
    /// </summary>
    public int? Waitid { get; init; }

    /// <summary>
    /// Order contacts by unique ID
    /// </summary>
    public OrdersId? OrdersId { get; init; }

    /// <summary>
    /// Order contacts by creation date
    /// </summary>
    public OrdersCdate? OrdersCdate { get; init; }

    /// <summary>
    /// Order contacts by email
    /// </summary>
    public OrdersEmail? OrdersEmail { get; init; }

    /// <summary>
    /// Order contacts by first name
    /// </summary>
    public OrdersFirstName? OrdersFirstName { get; init; }

    /// <summary>
    /// Order contacts by last name
    /// </summary>
    public OrdersLastName? OrdersLastName { get; init; }

    /// <summary>
    /// Order contacts by full name
    /// </summary>
    public OrdersName? OrdersName { get; init; }

    /// <summary>
    /// Order contacts by score. Must be used in conjunction with the <c>sortId</c> parameter
    /// </summary>
    public OrdersScore? OrdersScore { get; init; }

    /// <summary>
    /// Set this to "true" in order to return only contacts that the current user has permissions to see.
    /// </summary>
    public string? InGroupLists { get; init; }

    /// <summary>
    /// If present and equal to 1, a new segment request is kicked off which will return an updated result set. Otherwise, a segmented API request with a consistent sorting will return the same results for 1 hour. Note that re-ordering the results will also cause an updated result set to be returned.
    /// </summary>
    public ForceQuery ForceQuery { get; init; } = ForceQuery.Value0;

    /// <summary>
    /// If sorting results by a score or custom field, this parameter holds the id of the score or custom field respectively
    /// </summary>
    public double? SortId { get; init; }
}
