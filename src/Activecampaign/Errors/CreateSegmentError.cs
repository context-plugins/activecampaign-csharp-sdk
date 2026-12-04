using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class CreateSegmentError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private readonly Optional<RootErrorDo> _rootErrorDoValue;

    private CreateSegmentError(Optional<RawError> noContentValue,
        Optional<RootErrorDo> rootErrorDoValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
        _rootErrorDoValue = rootErrorDoValue;
    }

    private static CreateSegmentError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default, default);

    private static CreateSegmentError AsRootErrorDo(RootErrorDo value) =>
        new(default, Optional<RootErrorDo>.Some(value), default);

    private static CreateSegmentError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public bool TryGetRootErrorDo([NotNullWhen(true)] out RootErrorDo? value) =>
        _rootErrorDoValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<RawError, TResult> onNoContent,
        Func<RootErrorDo, TResult> onRootErrorDo,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRootErrorDo(out var rootErrorDoValue) => onRootErrorDo(rootErrorDoValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateSegmentError)} holds no value.")
        };

    public void Match(Action<RawError> onNoContent, Action<RootErrorDo> onRootErrorDo, Action<RawError> otherwise)
    {
        if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRootErrorDo(out var rootErrorDoValue)) onRootErrorDo(rootErrorDoValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateSegmentError)} holds no value.");
    }

    private static Task<CreateSegmentError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<RootErrorDo>().As(AsRootErrorDo),
            401 or 403 or 404 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateSegmentError> Response { get; } = new(Create);
}
