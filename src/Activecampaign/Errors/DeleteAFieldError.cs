using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class DeleteAFieldError : ApiError
{
    private readonly Optional<Fields404ErrorDeleteAField> _fields404ErrorDeleteAFieldValue;

    private DeleteAFieldError(Optional<Fields404ErrorDeleteAField> fields404ErrorDeleteAFieldValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _fields404ErrorDeleteAFieldValue = fields404ErrorDeleteAFieldValue;
    }

    private static DeleteAFieldError AsFields404ErrorDeleteAField(Fields404ErrorDeleteAField value) =>
        new(Optional<Fields404ErrorDeleteAField>.Some(value), default);

    private static DeleteAFieldError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetFields404ErrorDeleteAField([NotNullWhen(true)] out Fields404ErrorDeleteAField? value) =>
        _fields404ErrorDeleteAFieldValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Fields404ErrorDeleteAField, TResult> onFields404ErrorDeleteAField,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetFields404ErrorDeleteAField(
                out var fields404ErrorDeleteAFieldValue) => onFields404ErrorDeleteAField(
                fields404ErrorDeleteAFieldValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeleteAFieldError)} holds no value.")
        };

    public void Match(Action<Fields404ErrorDeleteAField> onFields404ErrorDeleteAField, Action<RawError> otherwise)
    {
        if (TryGetFields404ErrorDeleteAField(out var fields404ErrorDeleteAFieldValue)) onFields404ErrorDeleteAField(
            fields404ErrorDeleteAFieldValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteAFieldError)} holds no value.");
    }

    private static Task<DeleteAFieldError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<Fields404ErrorDeleteAField>().As(AsFields404ErrorDeleteAField),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteAFieldError> Response { get; } = new(Create);
}
