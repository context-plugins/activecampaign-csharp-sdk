using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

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
[JsonConverter(typeof(StringEnumConverter<CategoryEnum>))]
public sealed class CategoryEnum : OpenStringEnum<CategoryEnum>
{
    private CategoryEnum(string value) : base(value)
    {
    }

    public static readonly CategoryEnum AccountUpdate = new("ACCOUNT_UPDATE");

    public static readonly CategoryEnum PaymentUpdate = new("PAYMENT_UPDATE");

    public static readonly CategoryEnum PersonalFinanceUpdate = new("PERSONAL_FINANCE_UPDATE");

    public static readonly CategoryEnum ShippingUpdate = new("SHIPPING_UPDATE");

    public static readonly CategoryEnum ReservationUpdate = new("RESERVATION_UPDATE");

    public static readonly CategoryEnum IssueResolution = new("ISSUE_RESOLUTION");

    public static readonly CategoryEnum AppointmentUpdate = new("APPOINTMENT_UPDATE");

    public static readonly CategoryEnum TransportationUpdate = new("TRANSPORTATION_UPDATE");

    public static readonly CategoryEnum TicketUpdate = new("TICKET_UPDATE");

    public static readonly CategoryEnum AlertUpdate = new("ALERT_UPDATE");

    public static readonly CategoryEnum AutoReply = new("AUTO_REPLY");

    public static readonly CategoryEnum Transactional = new("TRANSACTIONAL");

    public static readonly CategoryEnum Marketing = new("MARKETING");

    public static readonly CategoryEnum Otp = new("OTP");

    public static readonly CategoryEnum Authentication = new("AUTHENTICATION");

    public static readonly CategoryEnum Utility = new("UTILITY");

    public TResult Match<TResult>(Func<TResult> onAccountUpdate,
        Func<TResult> onPaymentUpdate,
        Func<TResult> onPersonalFinanceUpdate,
        Func<TResult> onShippingUpdate,
        Func<TResult> onReservationUpdate,
        Func<TResult> onIssueResolution,
        Func<TResult> onAppointmentUpdate,
        Func<TResult> onTransportationUpdate,
        Func<TResult> onTicketUpdate,
        Func<TResult> onAlertUpdate,
        Func<TResult> onAutoReply,
        Func<TResult> onTransactional,
        Func<TResult> onMarketing,
        Func<TResult> onOtp,
        Func<TResult> onAuthentication,
        Func<TResult> onUtility,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AccountUpdate => onAccountUpdate(),
            _ when this == PaymentUpdate => onPaymentUpdate(),
            _ when this == PersonalFinanceUpdate => onPersonalFinanceUpdate(),
            _ when this == ShippingUpdate => onShippingUpdate(),
            _ when this == ReservationUpdate => onReservationUpdate(),
            _ when this == IssueResolution => onIssueResolution(),
            _ when this == AppointmentUpdate => onAppointmentUpdate(),
            _ when this == TransportationUpdate => onTransportationUpdate(),
            _ when this == TicketUpdate => onTicketUpdate(),
            _ when this == AlertUpdate => onAlertUpdate(),
            _ when this == AutoReply => onAutoReply(),
            _ when this == Transactional => onTransactional(),
            _ when this == Marketing => onMarketing(),
            _ when this == Otp => onOtp(),
            _ when this == Authentication => onAuthentication(),
            _ when this == Utility => onUtility(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccountUpdate,
        Action onPaymentUpdate,
        Action onPersonalFinanceUpdate,
        Action onShippingUpdate,
        Action onReservationUpdate,
        Action onIssueResolution,
        Action onAppointmentUpdate,
        Action onTransportationUpdate,
        Action onTicketUpdate,
        Action onAlertUpdate,
        Action onAutoReply,
        Action onTransactional,
        Action onMarketing,
        Action onOtp,
        Action onAuthentication,
        Action onUtility,
        Action<string> otherwise)
    {
        if (this == AccountUpdate) onAccountUpdate();
        else if (this == PaymentUpdate) onPaymentUpdate();
        else if (this == PersonalFinanceUpdate) onPersonalFinanceUpdate();
        else if (this == ShippingUpdate) onShippingUpdate();
        else if (this == ReservationUpdate) onReservationUpdate();
        else if (this == IssueResolution) onIssueResolution();
        else if (this == AppointmentUpdate) onAppointmentUpdate();
        else if (this == TransportationUpdate) onTransportationUpdate();
        else if (this == TicketUpdate) onTicketUpdate();
        else if (this == AlertUpdate) onAlertUpdate();
        else if (this == AutoReply) onAutoReply();
        else if (this == Transactional) onTransactional();
        else if (this == Marketing) onMarketing();
        else if (this == Otp) onOtp();
        else if (this == Authentication) onAuthentication();
        else if (this == Utility) onUtility();
        else otherwise(Value);
    }
}
