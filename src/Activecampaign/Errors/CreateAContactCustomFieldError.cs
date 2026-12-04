using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;
using Activecampaign.Models.AnyOf;

namespace Activecampaign.Errors;

public sealed class CreateAContactCustomFieldError : ApiError
{
    private readonly Optional<Fields403ErrorModel> _fields403ErrorModelValue;

    private readonly Optional<FieldsResponseCreateAContactCustomFieldOneOf> _fieldsResponseCreateAContactCustomFieldOneOfValue;

    private CreateAContactCustomFieldError(Optional<Fields403ErrorModel> fields403ErrorModelValue,
        Optional<FieldsResponseCreateAContactCustomFieldOneOf> fieldsResponseCreateAContactCustomFieldOneOfValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _fields403ErrorModelValue = fields403ErrorModelValue;
        _fieldsResponseCreateAContactCustomFieldOneOfValue = fieldsResponseCreateAContactCustomFieldOneOfValue;
    }

    private static CreateAContactCustomFieldError AsFields403ErrorModel(Fields403ErrorModel value) =>
        new(Optional<Fields403ErrorModel>.Some(value), default, default);

    private static CreateAContactCustomFieldError AsFieldsResponseCreateAContactCustomFieldOneOf(FieldsResponseCreateAContactCustomFieldOneOf value) =>
        new(default, Optional<FieldsResponseCreateAContactCustomFieldOneOf>.Some(value), default);

    private static CreateAContactCustomFieldError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetFields403ErrorModel([NotNullWhen(true)] out Fields403ErrorModel? value) =>
        _fields403ErrorModelValue.TryGetValue(out value);

    public bool TryGetFieldsResponseCreateAContactCustomFieldOneOf([NotNullWhen(true)] out FieldsResponseCreateAContactCustomFieldOneOf? value) =>
        _fieldsResponseCreateAContactCustomFieldOneOfValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Fields403ErrorModel, TResult> onFields403ErrorModel,
        Func<FieldsResponseCreateAContactCustomFieldOneOf, TResult> onFieldsResponseCreateAContactCustomFieldOneOf,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetFields403ErrorModel(out var fields403ErrorModelValue) => onFields403ErrorModel(
                fields403ErrorModelValue),
            _ when TryGetFieldsResponseCreateAContactCustomFieldOneOf(
                out var fieldsResponseCreateAContactCustomFieldOneOfValue) => onFieldsResponseCreateAContactCustomFieldOneOf(
                fieldsResponseCreateAContactCustomFieldOneOfValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateAContactCustomFieldError)} holds no value.")
        };

    public void Match(Action<Fields403ErrorModel> onFields403ErrorModel,
        Action<FieldsResponseCreateAContactCustomFieldOneOf> onFieldsResponseCreateAContactCustomFieldOneOf,
        Action<RawError> otherwise)
    {
        if (TryGetFields403ErrorModel(out var fields403ErrorModelValue)) onFields403ErrorModel(
            fields403ErrorModelValue);
        else if (TryGetFieldsResponseCreateAContactCustomFieldOneOf(
            out var fieldsResponseCreateAContactCustomFieldOneOfValue)) onFieldsResponseCreateAContactCustomFieldOneOf(
            fieldsResponseCreateAContactCustomFieldOneOfValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateAContactCustomFieldError)} holds no value.");
    }

    private static Task<CreateAContactCustomFieldError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            403 => response.Json<Fields403ErrorModel>().As(AsFields403ErrorModel),
            422 => response.Json<FieldsResponseCreateAContactCustomFieldOneOf>().As(
                AsFieldsResponseCreateAContactCustomFieldOneOf),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateAContactCustomFieldError> Response { get; } = new(Create);
}
