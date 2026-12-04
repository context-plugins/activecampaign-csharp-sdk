using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models.AnyOf;

namespace Activecampaign.Errors;

public sealed class CreateCustomDealFieldValueError : ApiError
{
    private readonly Optional<DealCustomFieldDataResponseCreateCustomDealFieldValueOneOf> _dealCustomFieldDataResponseCreateCustomDealFieldValueOneOfValue;

    private CreateCustomDealFieldValueError(Optional<DealCustomFieldDataResponseCreateCustomDealFieldValueOneOf> dealCustomFieldDataResponseCreateCustomDealFieldValueOneOfValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _dealCustomFieldDataResponseCreateCustomDealFieldValueOneOfValue =
            dealCustomFieldDataResponseCreateCustomDealFieldValueOneOfValue;
    }

    private static CreateCustomDealFieldValueError AsDealCustomFieldDataResponseCreateCustomDealFieldValueOneOf(DealCustomFieldDataResponseCreateCustomDealFieldValueOneOf value) =>
        new(Optional<DealCustomFieldDataResponseCreateCustomDealFieldValueOneOf>.Some(value), default);

    private static CreateCustomDealFieldValueError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetDealCustomFieldDataResponseCreateCustomDealFieldValueOneOf([NotNullWhen(true)] out DealCustomFieldDataResponseCreateCustomDealFieldValueOneOf? value) =>
        _dealCustomFieldDataResponseCreateCustomDealFieldValueOneOfValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<DealCustomFieldDataResponseCreateCustomDealFieldValueOneOf, TResult> onDealCustomFieldDataResponseCreateCustomDealFieldValueOneOf,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetDealCustomFieldDataResponseCreateCustomDealFieldValueOneOf(
                out var dealCustomFieldDataResponseCreateCustomDealFieldValueOneOfValue) => onDealCustomFieldDataResponseCreateCustomDealFieldValueOneOf(
                dealCustomFieldDataResponseCreateCustomDealFieldValueOneOfValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateCustomDealFieldValueError)} holds no value.")
        };

    public void Match(Action<DealCustomFieldDataResponseCreateCustomDealFieldValueOneOf> onDealCustomFieldDataResponseCreateCustomDealFieldValueOneOf,
        Action<RawError> otherwise)
    {
        if (TryGetDealCustomFieldDataResponseCreateCustomDealFieldValueOneOf(
            out var dealCustomFieldDataResponseCreateCustomDealFieldValueOneOfValue)) onDealCustomFieldDataResponseCreateCustomDealFieldValueOneOf(
            dealCustomFieldDataResponseCreateCustomDealFieldValueOneOfValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateCustomDealFieldValueError)} holds no value.");
    }

    private static Task<CreateCustomDealFieldValueError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            422 => response.Json<DealCustomFieldDataResponseCreateCustomDealFieldValueOneOf>().As(
                AsDealCustomFieldDataResponseCreateCustomDealFieldValueOneOf),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateCustomDealFieldValueError> Response { get; } = new(Create);
}
