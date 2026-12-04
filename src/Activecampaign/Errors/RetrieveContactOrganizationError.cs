using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveContactOrganizationError : ApiError
{
    private readonly Optional<ContactsOrganization404ErrorRetrieveContactOrganization> _contactsOrganization404ErrorRetrieveContactOrganizationValue;

    private RetrieveContactOrganizationError(Optional<ContactsOrganization404ErrorRetrieveContactOrganization> contactsOrganization404ErrorRetrieveContactOrganizationValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _contactsOrganization404ErrorRetrieveContactOrganizationValue =
            contactsOrganization404ErrorRetrieveContactOrganizationValue;
    }

    private static RetrieveContactOrganizationError AsContactsOrganization404ErrorRetrieveContactOrganization(ContactsOrganization404ErrorRetrieveContactOrganization value) =>
        new(Optional<ContactsOrganization404ErrorRetrieveContactOrganization>.Some(value), default);

    private static RetrieveContactOrganizationError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetContactsOrganization404ErrorRetrieveContactOrganization([NotNullWhen(true)] out ContactsOrganization404ErrorRetrieveContactOrganization? value) =>
        _contactsOrganization404ErrorRetrieveContactOrganizationValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ContactsOrganization404ErrorRetrieveContactOrganization, TResult> onContactsOrganization404ErrorRetrieveContactOrganization,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContactsOrganization404ErrorRetrieveContactOrganization(
                out var contactsOrganization404ErrorRetrieveContactOrganizationValue) => onContactsOrganization404ErrorRetrieveContactOrganization(
                contactsOrganization404ErrorRetrieveContactOrganizationValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveContactOrganizationError)} holds no value.")
        };

    public void Match(Action<ContactsOrganization404ErrorRetrieveContactOrganization> onContactsOrganization404ErrorRetrieveContactOrganization,
        Action<RawError> otherwise)
    {
        if (TryGetContactsOrganization404ErrorRetrieveContactOrganization(
            out var contactsOrganization404ErrorRetrieveContactOrganizationValue)) onContactsOrganization404ErrorRetrieveContactOrganization(
            contactsOrganization404ErrorRetrieveContactOrganizationValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveContactOrganizationError)} holds no value.");
    }

    private static Task<RetrieveContactOrganizationError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<ContactsOrganization404ErrorRetrieveContactOrganization>().As(
                AsContactsOrganization404ErrorRetrieveContactOrganization),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveContactOrganizationError> Response { get; } = new(Create);
}
