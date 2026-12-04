using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveContactDealsError : ApiError
{
    private readonly Optional<ContactsDeals404ErrorRetrieveContactDeals> _contactsDeals404ErrorRetrieveContactDealsValue;

    private RetrieveContactDealsError(Optional<ContactsDeals404ErrorRetrieveContactDeals> contactsDeals404ErrorRetrieveContactDealsValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _contactsDeals404ErrorRetrieveContactDealsValue = contactsDeals404ErrorRetrieveContactDealsValue;
    }

    private static RetrieveContactDealsError AsContactsDeals404ErrorRetrieveContactDeals(ContactsDeals404ErrorRetrieveContactDeals value) =>
        new(Optional<ContactsDeals404ErrorRetrieveContactDeals>.Some(value), default);

    private static RetrieveContactDealsError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetContactsDeals404ErrorRetrieveContactDeals([NotNullWhen(true)] out ContactsDeals404ErrorRetrieveContactDeals? value) =>
        _contactsDeals404ErrorRetrieveContactDealsValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ContactsDeals404ErrorRetrieveContactDeals, TResult> onContactsDeals404ErrorRetrieveContactDeals,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContactsDeals404ErrorRetrieveContactDeals(
                out var contactsDeals404ErrorRetrieveContactDealsValue) => onContactsDeals404ErrorRetrieveContactDeals(
                contactsDeals404ErrorRetrieveContactDealsValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveContactDealsError)} holds no value.")
        };

    public void Match(Action<ContactsDeals404ErrorRetrieveContactDeals> onContactsDeals404ErrorRetrieveContactDeals,
        Action<RawError> otherwise)
    {
        if (TryGetContactsDeals404ErrorRetrieveContactDeals(
            out var contactsDeals404ErrorRetrieveContactDealsValue)) onContactsDeals404ErrorRetrieveContactDeals(
            contactsDeals404ErrorRetrieveContactDealsValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveContactDealsError)} holds no value.");
    }

    private static Task<RetrieveContactDealsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<ContactsDeals404ErrorRetrieveContactDeals>().As(
                AsContactsDeals404ErrorRetrieveContactDeals),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveContactDealsError> Response { get; } = new(Create);
}
