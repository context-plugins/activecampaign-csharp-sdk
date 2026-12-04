using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveContactTrackingLogsError : ApiError
{
    private readonly Optional<ContactsTrackingLogs404ErrorRetrieveContactTrackingLogs> _contactsTrackingLogs404ErrorRetrieveContactTrackingLogsValue;

    private RetrieveContactTrackingLogsError(Optional<ContactsTrackingLogs404ErrorRetrieveContactTrackingLogs> contactsTrackingLogs404ErrorRetrieveContactTrackingLogsValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _contactsTrackingLogs404ErrorRetrieveContactTrackingLogsValue =
            contactsTrackingLogs404ErrorRetrieveContactTrackingLogsValue;
    }

    private static RetrieveContactTrackingLogsError AsContactsTrackingLogs404ErrorRetrieveContactTrackingLogs(ContactsTrackingLogs404ErrorRetrieveContactTrackingLogs value) =>
        new(Optional<ContactsTrackingLogs404ErrorRetrieveContactTrackingLogs>.Some(value), default);

    private static RetrieveContactTrackingLogsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetContactsTrackingLogs404ErrorRetrieveContactTrackingLogs([NotNullWhen(true)] out ContactsTrackingLogs404ErrorRetrieveContactTrackingLogs? value) =>
        _contactsTrackingLogs404ErrorRetrieveContactTrackingLogsValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ContactsTrackingLogs404ErrorRetrieveContactTrackingLogs, TResult> onContactsTrackingLogs404ErrorRetrieveContactTrackingLogs,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContactsTrackingLogs404ErrorRetrieveContactTrackingLogs(
                out var contactsTrackingLogs404ErrorRetrieveContactTrackingLogsValue) => onContactsTrackingLogs404ErrorRetrieveContactTrackingLogs(
                contactsTrackingLogs404ErrorRetrieveContactTrackingLogsValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveContactTrackingLogsError)} holds no value.")
        };

    public void Match(Action<ContactsTrackingLogs404ErrorRetrieveContactTrackingLogs> onContactsTrackingLogs404ErrorRetrieveContactTrackingLogs,
        Action<RawError> otherwise)
    {
        if (TryGetContactsTrackingLogs404ErrorRetrieveContactTrackingLogs(
            out var contactsTrackingLogs404ErrorRetrieveContactTrackingLogsValue)) onContactsTrackingLogs404ErrorRetrieveContactTrackingLogs(
            contactsTrackingLogs404ErrorRetrieveContactTrackingLogsValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveContactTrackingLogsError)} holds no value.");
    }

    private static Task<RetrieveContactTrackingLogsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<ContactsTrackingLogs404ErrorRetrieveContactTrackingLogs>().As(
                AsContactsTrackingLogs404ErrorRetrieveContactTrackingLogs),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveContactTrackingLogsError> Response { get; } = new(Create);
}
