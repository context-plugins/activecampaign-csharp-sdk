using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class SegmentMatchCheckByExternalIdError : ApiError
{
    private readonly Optional<ErrorResponseRootDoSegmentsMatchOneApi> _errorResponseRootDoSegmentsMatchOneApiValue;

    private readonly Optional<RawError> _noContentValue;

    private SegmentMatchCheckByExternalIdError(Optional<ErrorResponseRootDoSegmentsMatchOneApi> errorResponseRootDoSegmentsMatchOneApiValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorResponseRootDoSegmentsMatchOneApiValue = errorResponseRootDoSegmentsMatchOneApiValue;
        _noContentValue = noContentValue;
    }

    private static SegmentMatchCheckByExternalIdError AsErrorResponseRootDoSegmentsMatchOneApi(ErrorResponseRootDoSegmentsMatchOneApi value) =>
        new(Optional<ErrorResponseRootDoSegmentsMatchOneApi>.Some(value), default, default);

    private static SegmentMatchCheckByExternalIdError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default);

    private static SegmentMatchCheckByExternalIdError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetErrorResponseRootDoSegmentsMatchOneApi([NotNullWhen(true)] out ErrorResponseRootDoSegmentsMatchOneApi? value) =>
        _errorResponseRootDoSegmentsMatchOneApiValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ErrorResponseRootDoSegmentsMatchOneApi, TResult> onErrorResponseRootDoSegmentsMatchOneApi,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetErrorResponseRootDoSegmentsMatchOneApi(
                out var errorResponseRootDoSegmentsMatchOneApiValue) => onErrorResponseRootDoSegmentsMatchOneApi(
                errorResponseRootDoSegmentsMatchOneApiValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SegmentMatchCheckByExternalIdError)} holds no value.")
        };

    public void Match(Action<ErrorResponseRootDoSegmentsMatchOneApi> onErrorResponseRootDoSegmentsMatchOneApi,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetErrorResponseRootDoSegmentsMatchOneApi(
            out var errorResponseRootDoSegmentsMatchOneApiValue)) onErrorResponseRootDoSegmentsMatchOneApi(
            errorResponseRootDoSegmentsMatchOneApiValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SegmentMatchCheckByExternalIdError)} holds no value.");
    }

    private static Task<SegmentMatchCheckByExternalIdError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 404 => response.Json<ErrorResponseRootDoSegmentsMatchOneApi>().As(
                AsErrorResponseRootDoSegmentsMatchOneApi),
            401 or 403 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SegmentMatchCheckByExternalIdError> Response { get; } = new(Create);
}
