using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class CreateMatchAllRequestWithSegmentIdError : ApiError
{
    private readonly Optional<ErrorResponseRootDo> _errorResponseRootDoValue;

    private readonly Optional<RawError> _noContentValue;

    private CreateMatchAllRequestWithSegmentIdError(Optional<ErrorResponseRootDo> errorResponseRootDoValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorResponseRootDoValue = errorResponseRootDoValue;
        _noContentValue = noContentValue;
    }

    private static CreateMatchAllRequestWithSegmentIdError AsErrorResponseRootDo(ErrorResponseRootDo value) =>
        new(Optional<ErrorResponseRootDo>.Some(value), default, default);

    private static CreateMatchAllRequestWithSegmentIdError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default);

    private static CreateMatchAllRequestWithSegmentIdError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetErrorResponseRootDo([NotNullWhen(true)] out ErrorResponseRootDo? value) =>
        _errorResponseRootDoValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ErrorResponseRootDo, TResult> onErrorResponseRootDo,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetErrorResponseRootDo(out var errorResponseRootDoValue) => onErrorResponseRootDo(
                errorResponseRootDoValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(CreateMatchAllRequestWithSegmentIdError)} holds no value.")
        };

    public void Match(Action<ErrorResponseRootDo> onErrorResponseRootDo,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetErrorResponseRootDo(out var errorResponseRootDoValue)) onErrorResponseRootDo(
            errorResponseRootDoValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateMatchAllRequestWithSegmentIdError)} holds no value.");
    }

    private static Task<CreateMatchAllRequestWithSegmentIdError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 404 => response.Json<ErrorResponseRootDo>().As(AsErrorResponseRootDo),
            401 or 403 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateMatchAllRequestWithSegmentIdError> Response { get; } = new(Create);
}
