using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class DeleteAnAddresslistError : ApiError
{
    private readonly Optional<AddressLists404ErrorDeleteAnAddresslist> _addressLists404ErrorDeleteAnAddresslistValue;

    private DeleteAnAddresslistError(Optional<AddressLists404ErrorDeleteAnAddresslist> addressLists404ErrorDeleteAnAddresslistValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _addressLists404ErrorDeleteAnAddresslistValue = addressLists404ErrorDeleteAnAddresslistValue;
    }

    private static DeleteAnAddresslistError AsAddressLists404ErrorDeleteAnAddresslist(AddressLists404ErrorDeleteAnAddresslist value) =>
        new(Optional<AddressLists404ErrorDeleteAnAddresslist>.Some(value), default);

    private static DeleteAnAddresslistError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetAddressLists404ErrorDeleteAnAddresslist([NotNullWhen(true)] out AddressLists404ErrorDeleteAnAddresslist? value) =>
        _addressLists404ErrorDeleteAnAddresslistValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AddressLists404ErrorDeleteAnAddresslist, TResult> onAddressLists404ErrorDeleteAnAddresslist,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAddressLists404ErrorDeleteAnAddresslist(
                out var addressLists404ErrorDeleteAnAddresslistValue) => onAddressLists404ErrorDeleteAnAddresslist(
                addressLists404ErrorDeleteAnAddresslistValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeleteAnAddresslistError)} holds no value.")
        };

    public void Match(Action<AddressLists404ErrorDeleteAnAddresslist> onAddressLists404ErrorDeleteAnAddresslist,
        Action<RawError> otherwise)
    {
        if (TryGetAddressLists404ErrorDeleteAnAddresslist(
            out var addressLists404ErrorDeleteAnAddresslistValue)) onAddressLists404ErrorDeleteAnAddresslist(
            addressLists404ErrorDeleteAnAddresslistValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteAnAddresslistError)} holds no value.");
    }

    private static Task<DeleteAnAddresslistError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<AddressLists404ErrorDeleteAnAddresslist>().As(
                AsAddressLists404ErrorDeleteAnAddresslist),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteAnAddresslistError> Response { get; } = new(Create);
}
