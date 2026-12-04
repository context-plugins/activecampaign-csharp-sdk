using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class CreateMatchOneRequestError : ApiError
{
    private readonly Optional<ErrorResponse400RootDo> _errorResponse400RootDoValue;

    private readonly Optional<ErrorResponse404RootDo> _errorResponse404RootDoValue;

    private readonly Optional<RawError> _noContentValue;

    private CreateMatchOneRequestError(Optional<ErrorResponse400RootDo> errorResponse400RootDoValue,
        Optional<ErrorResponse404RootDo> errorResponse404RootDoValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorResponse400RootDoValue = errorResponse400RootDoValue;
        _errorResponse404RootDoValue = errorResponse404RootDoValue;
        _noContentValue = noContentValue;
    }

    private static CreateMatchOneRequestError AsErrorResponse400RootDo(ErrorResponse400RootDo value) =>
        new(Optional<ErrorResponse400RootDo>.Some(value), default, default, default);

    private static CreateMatchOneRequestError AsErrorResponse404RootDo(ErrorResponse404RootDo value) =>
        new(default, Optional<ErrorResponse404RootDo>.Some(value), default, default);

    private static CreateMatchOneRequestError AsNoContent(RawError value) =>
        new(default, default, Optional<RawError>.Some(value), default);

    private static CreateMatchOneRequestError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetErrorResponse400RootDo([NotNullWhen(true)] out ErrorResponse400RootDo? value) =>
        _errorResponse400RootDoValue.TryGetValue(out value);

    public bool TryGetErrorResponse404RootDo([NotNullWhen(true)] out ErrorResponse404RootDo? value) =>
        _errorResponse404RootDoValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ErrorResponse400RootDo, TResult> onErrorResponse400RootDo,
        Func<ErrorResponse404RootDo, TResult> onErrorResponse404RootDo,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetErrorResponse400RootDo(out var errorResponse400RootDoValue) => onErrorResponse400RootDo(
                errorResponse400RootDoValue),
            _ when TryGetErrorResponse404RootDo(out var errorResponse404RootDoValue) => onErrorResponse404RootDo(
                errorResponse404RootDoValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateMatchOneRequestError)} holds no value.")
        };

    public void Match(Action<ErrorResponse400RootDo> onErrorResponse400RootDo,
        Action<ErrorResponse404RootDo> onErrorResponse404RootDo,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetErrorResponse400RootDo(out var errorResponse400RootDoValue)) onErrorResponse400RootDo(
            errorResponse400RootDoValue);
        else if (TryGetErrorResponse404RootDo(out var errorResponse404RootDoValue)) onErrorResponse404RootDo(
            errorResponse404RootDoValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateMatchOneRequestError)} holds no value.");
    }

    private static Task<CreateMatchOneRequestError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ErrorResponse400RootDo>().As(AsErrorResponse400RootDo),
            401 or 403 => response.RawBody().As(AsNoContent),
            404 => response.Json<ErrorResponse404RootDo>().As(AsErrorResponse404RootDo),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateMatchOneRequestError> Response { get; } = new(Create);
}
