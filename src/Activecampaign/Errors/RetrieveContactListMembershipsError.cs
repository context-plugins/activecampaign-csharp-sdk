using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveContactListMembershipsError : ApiError
{
    private readonly Optional<ContactsContactLists404ErrorRetrieveContactListMemberships> _contactsContactLists404ErrorRetrieveContactListMembershipsValue;

    private RetrieveContactListMembershipsError(Optional<ContactsContactLists404ErrorRetrieveContactListMemberships> contactsContactLists404ErrorRetrieveContactListMembershipsValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _contactsContactLists404ErrorRetrieveContactListMembershipsValue =
            contactsContactLists404ErrorRetrieveContactListMembershipsValue;
    }

    private static RetrieveContactListMembershipsError AsContactsContactLists404ErrorRetrieveContactListMemberships(ContactsContactLists404ErrorRetrieveContactListMemberships value) =>
        new(Optional<ContactsContactLists404ErrorRetrieveContactListMemberships>.Some(value), default);

    private static RetrieveContactListMembershipsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetContactsContactLists404ErrorRetrieveContactListMemberships([NotNullWhen(true)] out ContactsContactLists404ErrorRetrieveContactListMemberships? value) =>
        _contactsContactLists404ErrorRetrieveContactListMembershipsValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ContactsContactLists404ErrorRetrieveContactListMemberships, TResult> onContactsContactLists404ErrorRetrieveContactListMemberships,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContactsContactLists404ErrorRetrieveContactListMemberships(
                out var contactsContactLists404ErrorRetrieveContactListMembershipsValue) => onContactsContactLists404ErrorRetrieveContactListMemberships(
                contactsContactLists404ErrorRetrieveContactListMembershipsValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveContactListMembershipsError)} holds no value.")
        };

    public void Match(Action<ContactsContactLists404ErrorRetrieveContactListMemberships> onContactsContactLists404ErrorRetrieveContactListMemberships,
        Action<RawError> otherwise)
    {
        if (TryGetContactsContactLists404ErrorRetrieveContactListMemberships(
            out var contactsContactLists404ErrorRetrieveContactListMembershipsValue)) onContactsContactLists404ErrorRetrieveContactListMemberships(
            contactsContactLists404ErrorRetrieveContactListMembershipsValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveContactListMembershipsError)} holds no value.");
    }

    private static Task<RetrieveContactListMembershipsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<ContactsContactLists404ErrorRetrieveContactListMemberships>().As(
                AsContactsContactLists404ErrorRetrieveContactListMemberships),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveContactListMembershipsError> Response { get; } = new(Create);
}
