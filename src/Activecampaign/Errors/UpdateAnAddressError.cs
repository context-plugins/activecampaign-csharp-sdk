using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class UpdateAnAddressError : ApiError
{
    private readonly Optional<Addresses404ErrorModel> _addresses404ErrorModelValue;

    private UpdateAnAddressError(Optional<Addresses404ErrorModel> addresses404ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _addresses404ErrorModelValue = addresses404ErrorModelValue;
    }

    private static UpdateAnAddressError AsAddresses404ErrorModel(Addresses404ErrorModel value) =>
        new(Optional<Addresses404ErrorModel>.Some(value), default);

    private static UpdateAnAddressError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetAddresses404ErrorModel([NotNullWhen(true)] out Addresses404ErrorModel? value) =>
        _addresses404ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Addresses404ErrorModel, TResult> onAddresses404ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAddresses404ErrorModel(out var addresses404ErrorModelValue) => onAddresses404ErrorModel(
                addresses404ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateAnAddressError)} holds no value.")
        };

    public void Match(Action<Addresses404ErrorModel> onAddresses404ErrorModel, Action<RawError> otherwise)
    {
        if (TryGetAddresses404ErrorModel(out var addresses404ErrorModelValue)) onAddresses404ErrorModel(
            addresses404ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateAnAddressError)} holds no value.");
    }

    private static Task<UpdateAnAddressError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<Addresses404ErrorModel>().As(AsAddresses404ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateAnAddressError> Response { get; } = new(Create);
}
