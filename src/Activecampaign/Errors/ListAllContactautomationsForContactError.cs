using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class ListAllContactautomationsForContactError : ApiError
{
    private readonly Optional<ContactsContactAutomations404ErrorListAllContactautomationsForContact> _contactsContactAutomations404ErrorListAllContactautomationsForContactValue;

    private ListAllContactautomationsForContactError(Optional<ContactsContactAutomations404ErrorListAllContactautomationsForContact> contactsContactAutomations404ErrorListAllContactautomationsForContactValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _contactsContactAutomations404ErrorListAllContactautomationsForContactValue =
            contactsContactAutomations404ErrorListAllContactautomationsForContactValue;
    }

    private static ListAllContactautomationsForContactError AsContactsContactAutomations404ErrorListAllContactautomationsForContact(ContactsContactAutomations404ErrorListAllContactautomationsForContact value) =>
        new(Optional<ContactsContactAutomations404ErrorListAllContactautomationsForContact>.Some(value), default);

    private static ListAllContactautomationsForContactError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetContactsContactAutomations404ErrorListAllContactautomationsForContact([NotNullWhen(true)] out ContactsContactAutomations404ErrorListAllContactautomationsForContact? value) =>
        _contactsContactAutomations404ErrorListAllContactautomationsForContactValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ContactsContactAutomations404ErrorListAllContactautomationsForContact, TResult> onContactsContactAutomations404ErrorListAllContactautomationsForContact,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContactsContactAutomations404ErrorListAllContactautomationsForContact(
                out var contactsContactAutomations404ErrorListAllContactautomationsForContactValue) => onContactsContactAutomations404ErrorListAllContactautomationsForContact(
                contactsContactAutomations404ErrorListAllContactautomationsForContactValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(ListAllContactautomationsForContactError)} holds no value.")
        };

    public void Match(Action<ContactsContactAutomations404ErrorListAllContactautomationsForContact> onContactsContactAutomations404ErrorListAllContactautomationsForContact,
        Action<RawError> otherwise)
    {
        if (TryGetContactsContactAutomations404ErrorListAllContactautomationsForContact(
            out var contactsContactAutomations404ErrorListAllContactautomationsForContactValue)) onContactsContactAutomations404ErrorListAllContactautomationsForContact(
            contactsContactAutomations404ErrorListAllContactautomationsForContactValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListAllContactautomationsForContactError)} holds no value.");
    }

    private static Task<ListAllContactautomationsForContactError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<ContactsContactAutomations404ErrorListAllContactautomationsForContact>().As(
                AsContactsContactAutomations404ErrorListAllContactautomationsForContact),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListAllContactautomationsForContactError> Response { get; } = new(Create);
}
