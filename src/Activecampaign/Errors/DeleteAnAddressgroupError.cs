using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class DeleteAnAddressgroupError : ApiError
{
    private readonly Optional<AddressGroups404ErrorDeleteAnAddressgroup> _addressGroups404ErrorDeleteAnAddressgroupValue;

    private DeleteAnAddressgroupError(Optional<AddressGroups404ErrorDeleteAnAddressgroup> addressGroups404ErrorDeleteAnAddressgroupValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _addressGroups404ErrorDeleteAnAddressgroupValue = addressGroups404ErrorDeleteAnAddressgroupValue;
    }

    private static DeleteAnAddressgroupError AsAddressGroups404ErrorDeleteAnAddressgroup(AddressGroups404ErrorDeleteAnAddressgroup value) =>
        new(Optional<AddressGroups404ErrorDeleteAnAddressgroup>.Some(value), default);

    private static DeleteAnAddressgroupError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetAddressGroups404ErrorDeleteAnAddressgroup([NotNullWhen(true)] out AddressGroups404ErrorDeleteAnAddressgroup? value) =>
        _addressGroups404ErrorDeleteAnAddressgroupValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AddressGroups404ErrorDeleteAnAddressgroup, TResult> onAddressGroups404ErrorDeleteAnAddressgroup,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAddressGroups404ErrorDeleteAnAddressgroup(
                out var addressGroups404ErrorDeleteAnAddressgroupValue) => onAddressGroups404ErrorDeleteAnAddressgroup(
                addressGroups404ErrorDeleteAnAddressgroupValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeleteAnAddressgroupError)} holds no value.")
        };

    public void Match(Action<AddressGroups404ErrorDeleteAnAddressgroup> onAddressGroups404ErrorDeleteAnAddressgroup,
        Action<RawError> otherwise)
    {
        if (TryGetAddressGroups404ErrorDeleteAnAddressgroup(
            out var addressGroups404ErrorDeleteAnAddressgroupValue)) onAddressGroups404ErrorDeleteAnAddressgroup(
            addressGroups404ErrorDeleteAnAddressgroupValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteAnAddressgroupError)} holds no value.");
    }

    private static Task<DeleteAnAddressgroupError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<AddressGroups404ErrorDeleteAnAddressgroup>().As(
                AsAddressGroups404ErrorDeleteAnAddressgroup),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteAnAddressgroupError> Response { get; } = new(Create);
}
