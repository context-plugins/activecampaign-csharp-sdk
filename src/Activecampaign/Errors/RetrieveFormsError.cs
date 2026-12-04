using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class RetrieveFormsError : ApiError
{
    private readonly Optional<Forms403ErrorRetrieveForms> _forms403ErrorRetrieveFormsValue;

    private RetrieveFormsError(Optional<Forms403ErrorRetrieveForms> forms403ErrorRetrieveFormsValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _forms403ErrorRetrieveFormsValue = forms403ErrorRetrieveFormsValue;
    }

    private static RetrieveFormsError AsForms403ErrorRetrieveForms(Forms403ErrorRetrieveForms value) =>
        new(Optional<Forms403ErrorRetrieveForms>.Some(value), default);

    private static RetrieveFormsError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetForms403ErrorRetrieveForms([NotNullWhen(true)] out Forms403ErrorRetrieveForms? value) =>
        _forms403ErrorRetrieveFormsValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Forms403ErrorRetrieveForms, TResult> onForms403ErrorRetrieveForms,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetForms403ErrorRetrieveForms(
                out var forms403ErrorRetrieveFormsValue) => onForms403ErrorRetrieveForms(
                forms403ErrorRetrieveFormsValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveFormsError)} holds no value.")
        };

    public void Match(Action<Forms403ErrorRetrieveForms> onForms403ErrorRetrieveForms, Action<RawError> otherwise)
    {
        if (TryGetForms403ErrorRetrieveForms(out var forms403ErrorRetrieveFormsValue)) onForms403ErrorRetrieveForms(
            forms403ErrorRetrieveFormsValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveFormsError)} holds no value.");
    }

    private static Task<RetrieveFormsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            403 => response.Json<Forms403ErrorRetrieveForms>().As(AsForms403ErrorRetrieveForms),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveFormsError> Response { get; } = new(Create);
}
