using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveContactBounceLogsError : ApiError
{
    private readonly Optional<ContactsBounceLogs404ErrorRetrieveContactBounceLogs> _contactsBounceLogs404ErrorRetrieveContactBounceLogsValue;

    private RetrieveContactBounceLogsError(Optional<ContactsBounceLogs404ErrorRetrieveContactBounceLogs> contactsBounceLogs404ErrorRetrieveContactBounceLogsValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _contactsBounceLogs404ErrorRetrieveContactBounceLogsValue =
            contactsBounceLogs404ErrorRetrieveContactBounceLogsValue;
    }

    private static RetrieveContactBounceLogsError AsContactsBounceLogs404ErrorRetrieveContactBounceLogs(ContactsBounceLogs404ErrorRetrieveContactBounceLogs value) =>
        new(Optional<ContactsBounceLogs404ErrorRetrieveContactBounceLogs>.Some(value), default);

    private static RetrieveContactBounceLogsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetContactsBounceLogs404ErrorRetrieveContactBounceLogs([NotNullWhen(true)] out ContactsBounceLogs404ErrorRetrieveContactBounceLogs? value) =>
        _contactsBounceLogs404ErrorRetrieveContactBounceLogsValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ContactsBounceLogs404ErrorRetrieveContactBounceLogs, TResult> onContactsBounceLogs404ErrorRetrieveContactBounceLogs,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContactsBounceLogs404ErrorRetrieveContactBounceLogs(
                out var contactsBounceLogs404ErrorRetrieveContactBounceLogsValue) => onContactsBounceLogs404ErrorRetrieveContactBounceLogs(
                contactsBounceLogs404ErrorRetrieveContactBounceLogsValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveContactBounceLogsError)} holds no value.")
        };

    public void Match(Action<ContactsBounceLogs404ErrorRetrieveContactBounceLogs> onContactsBounceLogs404ErrorRetrieveContactBounceLogs,
        Action<RawError> otherwise)
    {
        if (TryGetContactsBounceLogs404ErrorRetrieveContactBounceLogs(
            out var contactsBounceLogs404ErrorRetrieveContactBounceLogsValue)) onContactsBounceLogs404ErrorRetrieveContactBounceLogs(
            contactsBounceLogs404ErrorRetrieveContactBounceLogsValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveContactBounceLogsError)} holds no value.");
    }

    private static Task<RetrieveContactBounceLogsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<ContactsBounceLogs404ErrorRetrieveContactBounceLogs>().As(
                AsContactsBounceLogs404ErrorRetrieveContactBounceLogs),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveContactBounceLogsError> Response { get; } = new(Create);
}
