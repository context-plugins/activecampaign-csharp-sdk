using System.Collections.Generic;
using Activecampaign.Models.Enums;

namespace Activecampaign.Requests.Templates;

/// <summary>
/// The inputs of the ListWhatsAppTemplates operation.
/// </summary>
public sealed record ListWhatsAppTemplatesRequest
{
    /// <summary>
    /// <list type="bullet">
    ///   <item><description><c>ACCOUNT_UPDATE</c> - Account Update</description></item>
    ///   <item><description><c>PAYMENT_UPDATE</c> - Payment Update</description></item>
    ///   <item><description><c>PERSONAL_FINANCE_UPDATE</c> - Personal Finance Update</description></item>
    ///   <item><description><c>SHIPPING_UPDATE</c> - Shipping Update</description></item>
    ///   <item><description><c>RESERVATION_UPDATE</c> - Reservation Update</description></item>
    ///   <item><description><c>ISSUE_RESOLUTION</c> - Issue Resolution</description></item>
    ///   <item><description><c>APPOINTMENT_UPDATE</c> - Appointment Update</description></item>
    ///   <item><description><c>TRANSPORTATION_UPDATE</c> - Transportation Update</description></item>
    ///   <item><description><c>TICKET_UPDATE</c> - Ticket Update</description></item>
    ///   <item><description><c>ALERT_UPDATE</c> - Alert Update</description></item>
    ///   <item><description><c>AUTO_REPLY</c> - Auto Reply</description></item>
    ///   <item><description><c>TRANSACTIONAL</c> - Transactional</description></item>
    ///   <item><description><c>MARKETING</c> - Marketing</description></item>
    ///   <item><description><c>OTP</c> - Otp</description></item>
    ///   <item><description><c>AUTHENTICATION</c> - Authentication</description></item>
    ///   <item><description><c>UTILITY</c> - Utility</description></item>
    /// </list>
    /// </summary>
    public CategoryActivecampaignTemplatesApi? Category { get; init; }

    /// <summary>
    /// Multiple values may be separated by commas.
    /// </summary>
    public IReadOnlyList<string>? CategoryIn { get; init; }

    public int? Channel { get; init; }

    /// <summary>
    /// Multiple values may be separated by commas.
    /// </summary>
    public IReadOnlyList<int>? ChannelIn { get; init; }

    /// <summary>
    /// Which field to use when ordering the results.
    /// </summary>
    public string? Ordering { get; init; }

    /// <summary>
    /// A page number within the paginated result set.
    /// </summary>
    public int? Page { get; init; }

    /// <summary>
    /// Number of results to return per page.
    /// </summary>
    public int? PageSize { get; init; }

    /// <summary>
    /// A search term.
    /// </summary>
    public string? Search { get; init; }

    /// <summary>
    /// <list type="bullet">
    ///   <item><description><c>draft</c> - Draft</description></item>
    ///   <item><description><c>approved</c> - Approved</description></item>
    ///   <item><description><c>in_appeal</c> - In Appeal</description></item>
    ///   <item><description><c>pending</c> - Pending</description></item>
    ///   <item><description><c>rejected</c> - Rejected</description></item>
    ///   <item><description><c>pending_deletion</c> - Pending Deletion</description></item>
    ///   <item><description><c>deleted</c> - Deleted</description></item>
    ///   <item><description><c>disabled</c> - Disabled</description></item>
    ///   <item><description><c>submitted</c> - Submitted</description></item>
    /// </list>
    /// </summary>
    public StatusActivecampaignTemplatesApi? Status { get; init; }

    /// <summary>
    /// Multiple values may be separated by commas.
    /// </summary>
    public IReadOnlyList<string>? StatusIn { get; init; }
}
