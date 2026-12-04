using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveContactGeoIpsError : ApiError
{
    private readonly Optional<ContactsGeoIps404ErrorRetrieveContactGeoIps> _contactsGeoIps404ErrorRetrieveContactGeoIpsValue;

    private RetrieveContactGeoIpsError(Optional<ContactsGeoIps404ErrorRetrieveContactGeoIps> contactsGeoIps404ErrorRetrieveContactGeoIpsValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _contactsGeoIps404ErrorRetrieveContactGeoIpsValue = contactsGeoIps404ErrorRetrieveContactGeoIpsValue;
    }

    private static RetrieveContactGeoIpsError AsContactsGeoIps404ErrorRetrieveContactGeoIps(ContactsGeoIps404ErrorRetrieveContactGeoIps value) =>
        new(Optional<ContactsGeoIps404ErrorRetrieveContactGeoIps>.Some(value), default);

    private static RetrieveContactGeoIpsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetContactsGeoIps404ErrorRetrieveContactGeoIps([NotNullWhen(true)] out ContactsGeoIps404ErrorRetrieveContactGeoIps? value) =>
        _contactsGeoIps404ErrorRetrieveContactGeoIpsValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ContactsGeoIps404ErrorRetrieveContactGeoIps, TResult> onContactsGeoIps404ErrorRetrieveContactGeoIps,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContactsGeoIps404ErrorRetrieveContactGeoIps(
                out var contactsGeoIps404ErrorRetrieveContactGeoIpsValue) => onContactsGeoIps404ErrorRetrieveContactGeoIps(
                contactsGeoIps404ErrorRetrieveContactGeoIpsValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveContactGeoIpsError)} holds no value.")
        };

    public void Match(Action<ContactsGeoIps404ErrorRetrieveContactGeoIps> onContactsGeoIps404ErrorRetrieveContactGeoIps,
        Action<RawError> otherwise)
    {
        if (TryGetContactsGeoIps404ErrorRetrieveContactGeoIps(
            out var contactsGeoIps404ErrorRetrieveContactGeoIpsValue)) onContactsGeoIps404ErrorRetrieveContactGeoIps(
            contactsGeoIps404ErrorRetrieveContactGeoIpsValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveContactGeoIpsError)} holds no value.");
    }

    private static Task<RetrieveContactGeoIpsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<ContactsGeoIps404ErrorRetrieveContactGeoIps>().As(
                AsContactsGeoIps404ErrorRetrieveContactGeoIps),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveContactGeoIpsError> Response { get; } = new(Create);
}
