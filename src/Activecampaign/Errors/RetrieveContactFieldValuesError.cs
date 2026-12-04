using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveContactFieldValuesError : ApiError
{
    private readonly Optional<ContactsFieldValues404ErrorRetrieveContactFieldValues> _contactsFieldValues404ErrorRetrieveContactFieldValuesValue;

    private RetrieveContactFieldValuesError(Optional<ContactsFieldValues404ErrorRetrieveContactFieldValues> contactsFieldValues404ErrorRetrieveContactFieldValuesValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _contactsFieldValues404ErrorRetrieveContactFieldValuesValue =
            contactsFieldValues404ErrorRetrieveContactFieldValuesValue;
    }

    private static RetrieveContactFieldValuesError AsContactsFieldValues404ErrorRetrieveContactFieldValues(ContactsFieldValues404ErrorRetrieveContactFieldValues value) =>
        new(Optional<ContactsFieldValues404ErrorRetrieveContactFieldValues>.Some(value), default);

    private static RetrieveContactFieldValuesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetContactsFieldValues404ErrorRetrieveContactFieldValues([NotNullWhen(true)] out ContactsFieldValues404ErrorRetrieveContactFieldValues? value) =>
        _contactsFieldValues404ErrorRetrieveContactFieldValuesValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ContactsFieldValues404ErrorRetrieveContactFieldValues, TResult> onContactsFieldValues404ErrorRetrieveContactFieldValues,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContactsFieldValues404ErrorRetrieveContactFieldValues(
                out var contactsFieldValues404ErrorRetrieveContactFieldValuesValue) => onContactsFieldValues404ErrorRetrieveContactFieldValues(
                contactsFieldValues404ErrorRetrieveContactFieldValuesValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveContactFieldValuesError)} holds no value.")
        };

    public void Match(Action<ContactsFieldValues404ErrorRetrieveContactFieldValues> onContactsFieldValues404ErrorRetrieveContactFieldValues,
        Action<RawError> otherwise)
    {
        if (TryGetContactsFieldValues404ErrorRetrieveContactFieldValues(
            out var contactsFieldValues404ErrorRetrieveContactFieldValuesValue)) onContactsFieldValues404ErrorRetrieveContactFieldValues(
            contactsFieldValues404ErrorRetrieveContactFieldValuesValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveContactFieldValuesError)} holds no value.");
    }

    private static Task<RetrieveContactFieldValuesError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<ContactsFieldValues404ErrorRetrieveContactFieldValues>().As(
                AsContactsFieldValues404ErrorRetrieveContactFieldValues),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveContactFieldValuesError> Response { get; } = new(Create);
}
