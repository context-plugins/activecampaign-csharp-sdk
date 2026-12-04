using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveContactDealsListError : ApiError
{
    private readonly Optional<ContactsContactDeals404ErrorRetrieveContactDealsList> _contactsContactDeals404ErrorRetrieveContactDealsListValue;

    private RetrieveContactDealsListError(Optional<ContactsContactDeals404ErrorRetrieveContactDealsList> contactsContactDeals404ErrorRetrieveContactDealsListValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _contactsContactDeals404ErrorRetrieveContactDealsListValue =
            contactsContactDeals404ErrorRetrieveContactDealsListValue;
    }

    private static RetrieveContactDealsListError AsContactsContactDeals404ErrorRetrieveContactDealsList(ContactsContactDeals404ErrorRetrieveContactDealsList value) =>
        new(Optional<ContactsContactDeals404ErrorRetrieveContactDealsList>.Some(value), default);

    private static RetrieveContactDealsListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetContactsContactDeals404ErrorRetrieveContactDealsList([NotNullWhen(true)] out ContactsContactDeals404ErrorRetrieveContactDealsList? value) =>
        _contactsContactDeals404ErrorRetrieveContactDealsListValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ContactsContactDeals404ErrorRetrieveContactDealsList, TResult> onContactsContactDeals404ErrorRetrieveContactDealsList,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContactsContactDeals404ErrorRetrieveContactDealsList(
                out var contactsContactDeals404ErrorRetrieveContactDealsListValue) => onContactsContactDeals404ErrorRetrieveContactDealsList(
                contactsContactDeals404ErrorRetrieveContactDealsListValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveContactDealsListError)} holds no value.")
        };

    public void Match(Action<ContactsContactDeals404ErrorRetrieveContactDealsList> onContactsContactDeals404ErrorRetrieveContactDealsList,
        Action<RawError> otherwise)
    {
        if (TryGetContactsContactDeals404ErrorRetrieveContactDealsList(
            out var contactsContactDeals404ErrorRetrieveContactDealsListValue)) onContactsContactDeals404ErrorRetrieveContactDealsList(
            contactsContactDeals404ErrorRetrieveContactDealsListValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveContactDealsListError)} holds no value.");
    }

    private static Task<RetrieveContactDealsListError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<ContactsContactDeals404ErrorRetrieveContactDealsList>().As(
                AsContactsContactDeals404ErrorRetrieveContactDealsList),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveContactDealsListError> Response { get; } = new(Create);
}
