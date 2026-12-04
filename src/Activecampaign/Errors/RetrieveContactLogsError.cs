using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveContactLogsError : ApiError
{
    private readonly Optional<ContactsContactLogs404ErrorRetrieveContactLogs> _contactsContactLogs404ErrorRetrieveContactLogsValue;

    private RetrieveContactLogsError(Optional<ContactsContactLogs404ErrorRetrieveContactLogs> contactsContactLogs404ErrorRetrieveContactLogsValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _contactsContactLogs404ErrorRetrieveContactLogsValue = contactsContactLogs404ErrorRetrieveContactLogsValue;
    }

    private static RetrieveContactLogsError AsContactsContactLogs404ErrorRetrieveContactLogs(ContactsContactLogs404ErrorRetrieveContactLogs value) =>
        new(Optional<ContactsContactLogs404ErrorRetrieveContactLogs>.Some(value), default);

    private static RetrieveContactLogsError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetContactsContactLogs404ErrorRetrieveContactLogs([NotNullWhen(true)] out ContactsContactLogs404ErrorRetrieveContactLogs? value) =>
        _contactsContactLogs404ErrorRetrieveContactLogsValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ContactsContactLogs404ErrorRetrieveContactLogs, TResult> onContactsContactLogs404ErrorRetrieveContactLogs,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContactsContactLogs404ErrorRetrieveContactLogs(
                out var contactsContactLogs404ErrorRetrieveContactLogsValue) => onContactsContactLogs404ErrorRetrieveContactLogs(
                contactsContactLogs404ErrorRetrieveContactLogsValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveContactLogsError)} holds no value.")
        };

    public void Match(Action<ContactsContactLogs404ErrorRetrieveContactLogs> onContactsContactLogs404ErrorRetrieveContactLogs,
        Action<RawError> otherwise)
    {
        if (TryGetContactsContactLogs404ErrorRetrieveContactLogs(
            out var contactsContactLogs404ErrorRetrieveContactLogsValue)) onContactsContactLogs404ErrorRetrieveContactLogs(
            contactsContactLogs404ErrorRetrieveContactLogsValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveContactLogsError)} holds no value.");
    }

    private static Task<RetrieveContactLogsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<ContactsContactLogs404ErrorRetrieveContactLogs>().As(
                AsContactsContactLogs404ErrorRetrieveContactLogs),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveContactLogsError> Response { get; } = new(Create);
}
