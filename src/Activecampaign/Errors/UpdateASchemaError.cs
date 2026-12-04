using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class UpdateASchemaError : ApiError
{
    private readonly Optional<CustomObjectsSchemas422ErrorUpdateASchema> _customObjectsSchemas422ErrorUpdateASchemaValue;

    private readonly Optional<JsonElement> _jsonElementValue;

    private UpdateASchemaError(Optional<CustomObjectsSchemas422ErrorUpdateASchema> customObjectsSchemas422ErrorUpdateASchemaValue,
        Optional<JsonElement> jsonElementValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _customObjectsSchemas422ErrorUpdateASchemaValue = customObjectsSchemas422ErrorUpdateASchemaValue;
        _jsonElementValue = jsonElementValue;
    }

    private static UpdateASchemaError AsCustomObjectsSchemas422ErrorUpdateASchema(CustomObjectsSchemas422ErrorUpdateASchema value) =>
        new(Optional<CustomObjectsSchemas422ErrorUpdateASchema>.Some(value), default, default);

    private static UpdateASchemaError AsJsonElement(JsonElement value) =>
        new(default, Optional<JsonElement>.Some(value), default);

    private static UpdateASchemaError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetCustomObjectsSchemas422ErrorUpdateASchema([NotNullWhen(true)] out CustomObjectsSchemas422ErrorUpdateASchema? value) =>
        _customObjectsSchemas422ErrorUpdateASchemaValue.TryGetValue(out value);

    public bool TryGetJsonElement(out JsonElement value) => _jsonElementValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<CustomObjectsSchemas422ErrorUpdateASchema, TResult> onCustomObjectsSchemas422ErrorUpdateASchema,
        Func<JsonElement, TResult> onJsonElement,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCustomObjectsSchemas422ErrorUpdateASchema(
                out var customObjectsSchemas422ErrorUpdateASchemaValue) => onCustomObjectsSchemas422ErrorUpdateASchema(
                customObjectsSchemas422ErrorUpdateASchemaValue),
            _ when TryGetJsonElement(out var jsonElementValue) => onJsonElement(jsonElementValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateASchemaError)} holds no value.")
        };

    public void Match(Action<CustomObjectsSchemas422ErrorUpdateASchema> onCustomObjectsSchemas422ErrorUpdateASchema,
        Action<JsonElement> onJsonElement,
        Action<RawError> otherwise)
    {
        if (TryGetCustomObjectsSchemas422ErrorUpdateASchema(
            out var customObjectsSchemas422ErrorUpdateASchemaValue)) onCustomObjectsSchemas422ErrorUpdateASchema(
            customObjectsSchemas422ErrorUpdateASchemaValue);
        else if (TryGetJsonElement(out var jsonElementValue)) onJsonElement(jsonElementValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateASchemaError)} holds no value.");
    }

    private static Task<UpdateASchemaError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<JsonElement>().As(AsJsonElement),
            422 => response.Json<CustomObjectsSchemas422ErrorUpdateASchema>().As(
                AsCustomObjectsSchemas422ErrorUpdateASchema),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateASchemaError> Response { get; } = new(Create);
}
