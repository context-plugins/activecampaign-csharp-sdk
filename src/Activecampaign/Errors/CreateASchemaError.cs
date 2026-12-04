using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models.AnyOf;

namespace Activecampaign.Errors;

public sealed class CreateASchemaError : ApiError
{
    private readonly Optional<CustomObjectsSchemasResponseCreateASchema> _customObjectsSchemasResponseCreateASchemaValue;

    private CreateASchemaError(Optional<CustomObjectsSchemasResponseCreateASchema> customObjectsSchemasResponseCreateASchemaValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _customObjectsSchemasResponseCreateASchemaValue = customObjectsSchemasResponseCreateASchemaValue;
    }

    private static CreateASchemaError AsCustomObjectsSchemasResponseCreateASchema(CustomObjectsSchemasResponseCreateASchema value) =>
        new(Optional<CustomObjectsSchemasResponseCreateASchema>.Some(value), default);

    private static CreateASchemaError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetCustomObjectsSchemasResponseCreateASchema([NotNullWhen(true)] out CustomObjectsSchemasResponseCreateASchema? value) =>
        _customObjectsSchemasResponseCreateASchemaValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<CustomObjectsSchemasResponseCreateASchema, TResult> onCustomObjectsSchemasResponseCreateASchema,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCustomObjectsSchemasResponseCreateASchema(
                out var customObjectsSchemasResponseCreateASchemaValue) => onCustomObjectsSchemasResponseCreateASchema(
                customObjectsSchemasResponseCreateASchemaValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateASchemaError)} holds no value.")
        };

    public void Match(Action<CustomObjectsSchemasResponseCreateASchema> onCustomObjectsSchemasResponseCreateASchema,
        Action<RawError> otherwise)
    {
        if (TryGetCustomObjectsSchemasResponseCreateASchema(
            out var customObjectsSchemasResponseCreateASchemaValue)) onCustomObjectsSchemasResponseCreateASchema(
            customObjectsSchemasResponseCreateASchemaValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateASchemaError)} holds no value.");
    }

    private static Task<CreateASchemaError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            422 => response.Json<CustomObjectsSchemasResponseCreateASchema>().As(
                AsCustomObjectsSchemasResponseCreateASchema),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateASchemaError> Response { get; } = new(Create);
}
