using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveContactAutomationEntryCountsError : ApiError
{
    private readonly Optional<ContactsAutomationEntryCounts404ErrorRetrieveContactAutomationEntryCounts> _contactsAutomationEntryCounts404ErrorRetrieveContactAutomationEntryCountsValue;

    private RetrieveContactAutomationEntryCountsError(Optional<ContactsAutomationEntryCounts404ErrorRetrieveContactAutomationEntryCounts> contactsAutomationEntryCounts404ErrorRetrieveContactAutomationEntryCountsValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _contactsAutomationEntryCounts404ErrorRetrieveContactAutomationEntryCountsValue =
            contactsAutomationEntryCounts404ErrorRetrieveContactAutomationEntryCountsValue;
    }

    private static RetrieveContactAutomationEntryCountsError AsContactsAutomationEntryCounts404ErrorRetrieveContactAutomationEntryCounts(ContactsAutomationEntryCounts404ErrorRetrieveContactAutomationEntryCounts value) =>
        new(Optional<ContactsAutomationEntryCounts404ErrorRetrieveContactAutomationEntryCounts>.Some(value), default);

    private static RetrieveContactAutomationEntryCountsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetContactsAutomationEntryCounts404ErrorRetrieveContactAutomationEntryCounts([NotNullWhen(true)] out ContactsAutomationEntryCounts404ErrorRetrieveContactAutomationEntryCounts? value) =>
        _contactsAutomationEntryCounts404ErrorRetrieveContactAutomationEntryCountsValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ContactsAutomationEntryCounts404ErrorRetrieveContactAutomationEntryCounts, TResult> onContactsAutomationEntryCounts404ErrorRetrieveContactAutomationEntryCounts,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContactsAutomationEntryCounts404ErrorRetrieveContactAutomationEntryCounts(
                out var contactsAutomationEntryCounts404ErrorRetrieveContactAutomationEntryCountsValue) => onContactsAutomationEntryCounts404ErrorRetrieveContactAutomationEntryCounts(
                contactsAutomationEntryCounts404ErrorRetrieveContactAutomationEntryCountsValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(RetrieveContactAutomationEntryCountsError)} holds no value.")
        };

    public void Match(Action<ContactsAutomationEntryCounts404ErrorRetrieveContactAutomationEntryCounts> onContactsAutomationEntryCounts404ErrorRetrieveContactAutomationEntryCounts,
        Action<RawError> otherwise)
    {
        if (TryGetContactsAutomationEntryCounts404ErrorRetrieveContactAutomationEntryCounts(
            out var contactsAutomationEntryCounts404ErrorRetrieveContactAutomationEntryCountsValue)) onContactsAutomationEntryCounts404ErrorRetrieveContactAutomationEntryCounts(
            contactsAutomationEntryCounts404ErrorRetrieveContactAutomationEntryCountsValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(RetrieveContactAutomationEntryCountsError)} holds no value.");
    }

    private static Task<RetrieveContactAutomationEntryCountsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<ContactsAutomationEntryCounts404ErrorRetrieveContactAutomationEntryCounts>().As(
                AsContactsAutomationEntryCounts404ErrorRetrieveContactAutomationEntryCounts),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveContactAutomationEntryCountsError> Response { get; } = new(Create);
}
