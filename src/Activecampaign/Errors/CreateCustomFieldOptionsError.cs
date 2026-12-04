using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class CreateCustomFieldOptionsError : ApiError
{
    private readonly Optional<FieldOptionBulk422ErrorCreateCustomFieldOptions> _fieldOptionBulk422ErrorCreateCustomFieldOptionsValue;

    private CreateCustomFieldOptionsError(Optional<FieldOptionBulk422ErrorCreateCustomFieldOptions> fieldOptionBulk422ErrorCreateCustomFieldOptionsValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _fieldOptionBulk422ErrorCreateCustomFieldOptionsValue = fieldOptionBulk422ErrorCreateCustomFieldOptionsValue;
    }

    private static CreateCustomFieldOptionsError AsFieldOptionBulk422ErrorCreateCustomFieldOptions(FieldOptionBulk422ErrorCreateCustomFieldOptions value) =>
        new(Optional<FieldOptionBulk422ErrorCreateCustomFieldOptions>.Some(value), default);

    private static CreateCustomFieldOptionsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetFieldOptionBulk422ErrorCreateCustomFieldOptions([NotNullWhen(true)] out FieldOptionBulk422ErrorCreateCustomFieldOptions? value) =>
        _fieldOptionBulk422ErrorCreateCustomFieldOptionsValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<FieldOptionBulk422ErrorCreateCustomFieldOptions, TResult> onFieldOptionBulk422ErrorCreateCustomFieldOptions,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetFieldOptionBulk422ErrorCreateCustomFieldOptions(
                out var fieldOptionBulk422ErrorCreateCustomFieldOptionsValue) => onFieldOptionBulk422ErrorCreateCustomFieldOptions(
                fieldOptionBulk422ErrorCreateCustomFieldOptionsValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateCustomFieldOptionsError)} holds no value.")
        };

    public void Match(Action<FieldOptionBulk422ErrorCreateCustomFieldOptions> onFieldOptionBulk422ErrorCreateCustomFieldOptions,
        Action<RawError> otherwise)
    {
        if (TryGetFieldOptionBulk422ErrorCreateCustomFieldOptions(
            out var fieldOptionBulk422ErrorCreateCustomFieldOptionsValue)) onFieldOptionBulk422ErrorCreateCustomFieldOptions(
            fieldOptionBulk422ErrorCreateCustomFieldOptionsValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateCustomFieldOptionsError)} holds no value.");
    }

    private static Task<CreateCustomFieldOptionsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            422 => response.Json<FieldOptionBulk422ErrorCreateCustomFieldOptions>().As(
                AsFieldOptionBulk422ErrorCreateCustomFieldOptions),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateCustomFieldOptionsError> Response { get; } = new(Create);
}
