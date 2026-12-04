using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveATemplateError : ApiError
{
    private readonly Optional<Templates404ErrorRetrieveATemplate> _templates404ErrorRetrieveATemplateValue;

    private RetrieveATemplateError(Optional<Templates404ErrorRetrieveATemplate> templates404ErrorRetrieveATemplateValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _templates404ErrorRetrieveATemplateValue = templates404ErrorRetrieveATemplateValue;
    }

    private static RetrieveATemplateError AsTemplates404ErrorRetrieveATemplate(Templates404ErrorRetrieveATemplate value) =>
        new(Optional<Templates404ErrorRetrieveATemplate>.Some(value), default);

    private static RetrieveATemplateError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetTemplates404ErrorRetrieveATemplate([NotNullWhen(true)] out Templates404ErrorRetrieveATemplate? value) =>
        _templates404ErrorRetrieveATemplateValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Templates404ErrorRetrieveATemplate, TResult> onTemplates404ErrorRetrieveATemplate,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetTemplates404ErrorRetrieveATemplate(
                out var templates404ErrorRetrieveATemplateValue) => onTemplates404ErrorRetrieveATemplate(
                templates404ErrorRetrieveATemplateValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveATemplateError)} holds no value.")
        };

    public void Match(Action<Templates404ErrorRetrieveATemplate> onTemplates404ErrorRetrieveATemplate,
        Action<RawError> otherwise)
    {
        if (TryGetTemplates404ErrorRetrieveATemplate(
            out var templates404ErrorRetrieveATemplateValue)) onTemplates404ErrorRetrieveATemplate(
            templates404ErrorRetrieveATemplateValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveATemplateError)} holds no value.");
    }

    private static Task<RetrieveATemplateError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<Templates404ErrorRetrieveATemplate>().As(AsTemplates404ErrorRetrieveATemplate),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveATemplateError> Response { get; } = new(Create);
}
