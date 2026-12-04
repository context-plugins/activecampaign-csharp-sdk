using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveContactAccountContactsError : ApiError
{
    private readonly Optional<ContactsAccountContacts404ErrorRetrieveContactAccountContacts> _contactsAccountContacts404ErrorRetrieveContactAccountContactsValue;

    private RetrieveContactAccountContactsError(Optional<ContactsAccountContacts404ErrorRetrieveContactAccountContacts> contactsAccountContacts404ErrorRetrieveContactAccountContactsValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _contactsAccountContacts404ErrorRetrieveContactAccountContactsValue =
            contactsAccountContacts404ErrorRetrieveContactAccountContactsValue;
    }

    private static RetrieveContactAccountContactsError AsContactsAccountContacts404ErrorRetrieveContactAccountContacts(ContactsAccountContacts404ErrorRetrieveContactAccountContacts value) =>
        new(Optional<ContactsAccountContacts404ErrorRetrieveContactAccountContacts>.Some(value), default);

    private static RetrieveContactAccountContactsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetContactsAccountContacts404ErrorRetrieveContactAccountContacts([NotNullWhen(true)] out ContactsAccountContacts404ErrorRetrieveContactAccountContacts? value) =>
        _contactsAccountContacts404ErrorRetrieveContactAccountContactsValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ContactsAccountContacts404ErrorRetrieveContactAccountContacts, TResult> onContactsAccountContacts404ErrorRetrieveContactAccountContacts,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContactsAccountContacts404ErrorRetrieveContactAccountContacts(
                out var contactsAccountContacts404ErrorRetrieveContactAccountContactsValue) => onContactsAccountContacts404ErrorRetrieveContactAccountContacts(
                contactsAccountContacts404ErrorRetrieveContactAccountContactsValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveContactAccountContactsError)} holds no value.")
        };

    public void Match(Action<ContactsAccountContacts404ErrorRetrieveContactAccountContacts> onContactsAccountContacts404ErrorRetrieveContactAccountContacts,
        Action<RawError> otherwise)
    {
        if (TryGetContactsAccountContacts404ErrorRetrieveContactAccountContacts(
            out var contactsAccountContacts404ErrorRetrieveContactAccountContactsValue)) onContactsAccountContacts404ErrorRetrieveContactAccountContacts(
            contactsAccountContacts404ErrorRetrieveContactAccountContactsValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveContactAccountContactsError)} holds no value.");
    }

    private static Task<RetrieveContactAccountContactsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<ContactsAccountContacts404ErrorRetrieveContactAccountContacts>().As(
                AsContactsAccountContacts404ErrorRetrieveContactAccountContacts),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveContactAccountContactsError> Response { get; } = new(Create);
}
