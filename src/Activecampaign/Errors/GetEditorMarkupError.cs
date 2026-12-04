using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class GetEditorMarkupError : ApiError
{
    private readonly Optional<ContentEditorMarkup404ErrorGetEditorMarkup> _contentEditorMarkup404ErrorGetEditorMarkupValue;

    private GetEditorMarkupError(Optional<ContentEditorMarkup404ErrorGetEditorMarkup> contentEditorMarkup404ErrorGetEditorMarkupValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _contentEditorMarkup404ErrorGetEditorMarkupValue = contentEditorMarkup404ErrorGetEditorMarkupValue;
    }

    private static GetEditorMarkupError AsContentEditorMarkup404ErrorGetEditorMarkup(ContentEditorMarkup404ErrorGetEditorMarkup value) =>
        new(Optional<ContentEditorMarkup404ErrorGetEditorMarkup>.Some(value), default);

    private static GetEditorMarkupError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetContentEditorMarkup404ErrorGetEditorMarkup([NotNullWhen(true)] out ContentEditorMarkup404ErrorGetEditorMarkup? value) =>
        _contentEditorMarkup404ErrorGetEditorMarkupValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ContentEditorMarkup404ErrorGetEditorMarkup, TResult> onContentEditorMarkup404ErrorGetEditorMarkup,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContentEditorMarkup404ErrorGetEditorMarkup(
                out var contentEditorMarkup404ErrorGetEditorMarkupValue) => onContentEditorMarkup404ErrorGetEditorMarkup(
                contentEditorMarkup404ErrorGetEditorMarkupValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetEditorMarkupError)} holds no value.")
        };

    public void Match(Action<ContentEditorMarkup404ErrorGetEditorMarkup> onContentEditorMarkup404ErrorGetEditorMarkup,
        Action<RawError> otherwise)
    {
        if (TryGetContentEditorMarkup404ErrorGetEditorMarkup(
            out var contentEditorMarkup404ErrorGetEditorMarkupValue)) onContentEditorMarkup404ErrorGetEditorMarkup(
            contentEditorMarkup404ErrorGetEditorMarkupValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetEditorMarkupError)} holds no value.");
    }

    private static Task<GetEditorMarkupError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<ContentEditorMarkup404ErrorGetEditorMarkup>().As(
                AsContentEditorMarkup404ErrorGetEditorMarkup),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetEditorMarkupError> Response { get; } = new(Create);
}
