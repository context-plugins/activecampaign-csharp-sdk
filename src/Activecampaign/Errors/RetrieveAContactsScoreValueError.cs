using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveAContactsScoreValueError : ApiError
{
    private readonly Optional<ContactsScoreValues404ErrorRetrieveAContactsScoreValue> _contactsScoreValues404ErrorRetrieveAContactsScoreValueValue;

    private RetrieveAContactsScoreValueError(Optional<ContactsScoreValues404ErrorRetrieveAContactsScoreValue> contactsScoreValues404ErrorRetrieveAContactsScoreValueValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _contactsScoreValues404ErrorRetrieveAContactsScoreValueValue =
            contactsScoreValues404ErrorRetrieveAContactsScoreValueValue;
    }

    private static RetrieveAContactsScoreValueError AsContactsScoreValues404ErrorRetrieveAContactsScoreValue(ContactsScoreValues404ErrorRetrieveAContactsScoreValue value) =>
        new(Optional<ContactsScoreValues404ErrorRetrieveAContactsScoreValue>.Some(value), default);

    private static RetrieveAContactsScoreValueError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetContactsScoreValues404ErrorRetrieveAContactsScoreValue([NotNullWhen(true)] out ContactsScoreValues404ErrorRetrieveAContactsScoreValue? value) =>
        _contactsScoreValues404ErrorRetrieveAContactsScoreValueValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ContactsScoreValues404ErrorRetrieveAContactsScoreValue, TResult> onContactsScoreValues404ErrorRetrieveAContactsScoreValue,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContactsScoreValues404ErrorRetrieveAContactsScoreValue(
                out var contactsScoreValues404ErrorRetrieveAContactsScoreValueValue) => onContactsScoreValues404ErrorRetrieveAContactsScoreValue(
                contactsScoreValues404ErrorRetrieveAContactsScoreValueValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveAContactsScoreValueError)} holds no value.")
        };

    public void Match(Action<ContactsScoreValues404ErrorRetrieveAContactsScoreValue> onContactsScoreValues404ErrorRetrieveAContactsScoreValue,
        Action<RawError> otherwise)
    {
        if (TryGetContactsScoreValues404ErrorRetrieveAContactsScoreValue(
            out var contactsScoreValues404ErrorRetrieveAContactsScoreValueValue)) onContactsScoreValues404ErrorRetrieveAContactsScoreValue(
            contactsScoreValues404ErrorRetrieveAContactsScoreValueValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveAContactsScoreValueError)} holds no value.");
    }

    private static Task<RetrieveAContactsScoreValueError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<ContactsScoreValues404ErrorRetrieveAContactsScoreValue>().As(
                AsContactsScoreValues404ErrorRetrieveAContactsScoreValue),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveAContactsScoreValueError> Response { get; } = new(Create);
}
