using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class GetSavedSegmentSummariesByIdError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private readonly Optional<SegmentSummaryRootDo> _segmentSummaryRootDoValue;

    private GetSavedSegmentSummariesByIdError(Optional<RawError> noContentValue,
        Optional<SegmentSummaryRootDo> segmentSummaryRootDoValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
        _segmentSummaryRootDoValue = segmentSummaryRootDoValue;
    }

    private static GetSavedSegmentSummariesByIdError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default, default);

    private static GetSavedSegmentSummariesByIdError AsSegmentSummaryRootDo(SegmentSummaryRootDo value) =>
        new(default, Optional<SegmentSummaryRootDo>.Some(value), default);

    private static GetSavedSegmentSummariesByIdError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public bool TryGetSegmentSummaryRootDo([NotNullWhen(true)] out SegmentSummaryRootDo? value) =>
        _segmentSummaryRootDoValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<RawError, TResult> onNoContent,
        Func<SegmentSummaryRootDo, TResult> onSegmentSummaryRootDo,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetSegmentSummaryRootDo(out var segmentSummaryRootDoValue) => onSegmentSummaryRootDo(
                segmentSummaryRootDoValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetSavedSegmentSummariesByIdError)} holds no value.")
        };

    public void Match(Action<RawError> onNoContent,
        Action<SegmentSummaryRootDo> onSegmentSummaryRootDo,
        Action<RawError> otherwise)
    {
        if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetSegmentSummaryRootDo(out var segmentSummaryRootDoValue)) onSegmentSummaryRootDo(
            segmentSummaryRootDoValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetSavedSegmentSummariesByIdError)} holds no value.");
    }

    private static Task<GetSavedSegmentSummariesByIdError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<SegmentSummaryRootDo>().As(AsSegmentSummaryRootDo),
            401 or 403 or 404 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetSavedSegmentSummariesByIdError> Response { get; } = new(Create);
}
