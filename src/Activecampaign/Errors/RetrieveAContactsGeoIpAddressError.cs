using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveAContactsGeoIpAddressError : ApiError
{
    private readonly Optional<GeoIpsGeoAddress404ErrorRetrieveAContactsGeoIpAddress> _geoIpsGeoAddress404ErrorRetrieveAContactsGeoIpAddressValue;

    private RetrieveAContactsGeoIpAddressError(Optional<GeoIpsGeoAddress404ErrorRetrieveAContactsGeoIpAddress> geoIpsGeoAddress404ErrorRetrieveAContactsGeoIpAddressValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _geoIpsGeoAddress404ErrorRetrieveAContactsGeoIpAddressValue =
            geoIpsGeoAddress404ErrorRetrieveAContactsGeoIpAddressValue;
    }

    private static RetrieveAContactsGeoIpAddressError AsGeoIpsGeoAddress404ErrorRetrieveAContactsGeoIpAddress(GeoIpsGeoAddress404ErrorRetrieveAContactsGeoIpAddress value) =>
        new(Optional<GeoIpsGeoAddress404ErrorRetrieveAContactsGeoIpAddress>.Some(value), default);

    private static RetrieveAContactsGeoIpAddressError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetGeoIpsGeoAddress404ErrorRetrieveAContactsGeoIpAddress([NotNullWhen(true)] out GeoIpsGeoAddress404ErrorRetrieveAContactsGeoIpAddress? value) =>
        _geoIpsGeoAddress404ErrorRetrieveAContactsGeoIpAddressValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<GeoIpsGeoAddress404ErrorRetrieveAContactsGeoIpAddress, TResult> onGeoIpsGeoAddress404ErrorRetrieveAContactsGeoIpAddress,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGeoIpsGeoAddress404ErrorRetrieveAContactsGeoIpAddress(
                out var geoIpsGeoAddress404ErrorRetrieveAContactsGeoIpAddressValue) => onGeoIpsGeoAddress404ErrorRetrieveAContactsGeoIpAddress(
                geoIpsGeoAddress404ErrorRetrieveAContactsGeoIpAddressValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveAContactsGeoIpAddressError)} holds no value.")
        };

    public void Match(Action<GeoIpsGeoAddress404ErrorRetrieveAContactsGeoIpAddress> onGeoIpsGeoAddress404ErrorRetrieveAContactsGeoIpAddress,
        Action<RawError> otherwise)
    {
        if (TryGetGeoIpsGeoAddress404ErrorRetrieveAContactsGeoIpAddress(
            out var geoIpsGeoAddress404ErrorRetrieveAContactsGeoIpAddressValue)) onGeoIpsGeoAddress404ErrorRetrieveAContactsGeoIpAddress(
            geoIpsGeoAddress404ErrorRetrieveAContactsGeoIpAddressValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveAContactsGeoIpAddressError)} holds no value.");
    }

    private static Task<RetrieveAContactsGeoIpAddressError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<GeoIpsGeoAddress404ErrorRetrieveAContactsGeoIpAddress>().As(
                AsGeoIpsGeoAddress404ErrorRetrieveAContactsGeoIpAddress),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveAContactsGeoIpAddressError> Response { get; } = new(Create);
}
