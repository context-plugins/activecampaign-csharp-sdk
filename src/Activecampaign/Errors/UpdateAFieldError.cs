using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class UpdateAFieldError : ApiError
{
    private readonly Optional<Fields403ErrorModel> _fields403ErrorModelValue;

    private UpdateAFieldError(Optional<Fields403ErrorModel> fields403ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _fields403ErrorModelValue = fields403ErrorModelValue;
    }

    private static UpdateAFieldError AsFields403ErrorModel(Fields403ErrorModel value) =>
        new(Optional<Fields403ErrorModel>.Some(value), default);

    private static UpdateAFieldError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetFields403ErrorModel([NotNullWhen(true)] out Fields403ErrorModel? value) =>
        _fields403ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Fields403ErrorModel, TResult> onFields403ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetFields403ErrorModel(out var fields403ErrorModelValue) => onFields403ErrorModel(
                fields403ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateAFieldError)} holds no value.")
        };

    public void Match(Action<Fields403ErrorModel> onFields403ErrorModel, Action<RawError> otherwise)
    {
        if (TryGetFields403ErrorModel(out var fields403ErrorModelValue)) onFields403ErrorModel(
            fields403ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateAFieldError)} holds no value.");
    }

    private static Task<UpdateAFieldError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            403 => response.Json<Fields403ErrorModel>().As(AsFields403ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateAFieldError> Response { get; } = new(Create);
}
