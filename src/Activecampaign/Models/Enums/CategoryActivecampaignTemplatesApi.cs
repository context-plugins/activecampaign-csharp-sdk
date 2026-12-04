using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CategoryActivecampaignTemplatesApi>))]
public sealed class CategoryActivecampaignTemplatesApi : OpenStringEnum<CategoryActivecampaignTemplatesApi>
{
    private CategoryActivecampaignTemplatesApi(string value) : base(value)
    {
    }

    public static readonly CategoryActivecampaignTemplatesApi AccountUpdate = new("ACCOUNT_UPDATE");

    public static readonly CategoryActivecampaignTemplatesApi AlertUpdate = new("ALERT_UPDATE");

    public static readonly CategoryActivecampaignTemplatesApi AppointmentUpdate = new("APPOINTMENT_UPDATE");

    public static readonly CategoryActivecampaignTemplatesApi Authentication = new("AUTHENTICATION");

    public static readonly CategoryActivecampaignTemplatesApi AutoReply = new("AUTO_REPLY");

    public static readonly CategoryActivecampaignTemplatesApi IssueResolution = new("ISSUE_RESOLUTION");

    public static readonly CategoryActivecampaignTemplatesApi Marketing = new("MARKETING");

    public static readonly CategoryActivecampaignTemplatesApi Otp = new("OTP");

    public static readonly CategoryActivecampaignTemplatesApi PaymentUpdate = new("PAYMENT_UPDATE");

    public static readonly CategoryActivecampaignTemplatesApi PersonalFinanceUpdate = new("PERSONAL_FINANCE_UPDATE");

    public static readonly CategoryActivecampaignTemplatesApi ReservationUpdate = new("RESERVATION_UPDATE");

    public static readonly CategoryActivecampaignTemplatesApi ShippingUpdate = new("SHIPPING_UPDATE");

    public static readonly CategoryActivecampaignTemplatesApi TicketUpdate = new("TICKET_UPDATE");

    public static readonly CategoryActivecampaignTemplatesApi Transactional = new("TRANSACTIONAL");

    public static readonly CategoryActivecampaignTemplatesApi TransportationUpdate = new("TRANSPORTATION_UPDATE");

    public static readonly CategoryActivecampaignTemplatesApi Utility = new("UTILITY");

    public TResult Match<TResult>(Func<TResult> onAccountUpdate,
        Func<TResult> onAlertUpdate,
        Func<TResult> onAppointmentUpdate,
        Func<TResult> onAuthentication,
        Func<TResult> onAutoReply,
        Func<TResult> onIssueResolution,
        Func<TResult> onMarketing,
        Func<TResult> onOtp,
        Func<TResult> onPaymentUpdate,
        Func<TResult> onPersonalFinanceUpdate,
        Func<TResult> onReservationUpdate,
        Func<TResult> onShippingUpdate,
        Func<TResult> onTicketUpdate,
        Func<TResult> onTransactional,
        Func<TResult> onTransportationUpdate,
        Func<TResult> onUtility,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AccountUpdate => onAccountUpdate(),
            _ when this == AlertUpdate => onAlertUpdate(),
            _ when this == AppointmentUpdate => onAppointmentUpdate(),
            _ when this == Authentication => onAuthentication(),
            _ when this == AutoReply => onAutoReply(),
            _ when this == IssueResolution => onIssueResolution(),
            _ when this == Marketing => onMarketing(),
            _ when this == Otp => onOtp(),
            _ when this == PaymentUpdate => onPaymentUpdate(),
            _ when this == PersonalFinanceUpdate => onPersonalFinanceUpdate(),
            _ when this == ReservationUpdate => onReservationUpdate(),
            _ when this == ShippingUpdate => onShippingUpdate(),
            _ when this == TicketUpdate => onTicketUpdate(),
            _ when this == Transactional => onTransactional(),
            _ when this == TransportationUpdate => onTransportationUpdate(),
            _ when this == Utility => onUtility(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccountUpdate,
        Action onAlertUpdate,
        Action onAppointmentUpdate,
        Action onAuthentication,
        Action onAutoReply,
        Action onIssueResolution,
        Action onMarketing,
        Action onOtp,
        Action onPaymentUpdate,
        Action onPersonalFinanceUpdate,
        Action onReservationUpdate,
        Action onShippingUpdate,
        Action onTicketUpdate,
        Action onTransactional,
        Action onTransportationUpdate,
        Action onUtility,
        Action<string> otherwise)
    {
        if (this == AccountUpdate) onAccountUpdate();
        else if (this == AlertUpdate) onAlertUpdate();
        else if (this == AppointmentUpdate) onAppointmentUpdate();
        else if (this == Authentication) onAuthentication();
        else if (this == AutoReply) onAutoReply();
        else if (this == IssueResolution) onIssueResolution();
        else if (this == Marketing) onMarketing();
        else if (this == Otp) onOtp();
        else if (this == PaymentUpdate) onPaymentUpdate();
        else if (this == PersonalFinanceUpdate) onPersonalFinanceUpdate();
        else if (this == ReservationUpdate) onReservationUpdate();
        else if (this == ShippingUpdate) onShippingUpdate();
        else if (this == TicketUpdate) onTicketUpdate();
        else if (this == Transactional) onTransactional();
        else if (this == TransportationUpdate) onTransportationUpdate();
        else if (this == Utility) onUtility();
        else otherwise(Value);
    }
}
