using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models.AnyOf;

[JsonConverter(typeof(PipelinesConverter))]
public record Pipelines
{
    private readonly Optional<IReadOnlyList<PipelineResponse>> _listOfPipelineResponseValue;

    private readonly Optional<IReadOnlyDictionary<string, PipelineResponse>> _mapOfPipelineResponseValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Pipelines(Optional<IReadOnlyList<PipelineResponse>> listOfPipelineResponseValue,
        Optional<IReadOnlyDictionary<string, PipelineResponse>> mapOfPipelineResponseValue,
        Optional<UnknownArm> unknownValue)
    {
        _listOfPipelineResponseValue = listOfPipelineResponseValue;
        _mapOfPipelineResponseValue = mapOfPipelineResponseValue;
        _unknownValue = unknownValue;
    }

    public static Pipelines ListOfPipelineResponse(IReadOnlyList<PipelineResponse> value) =>
        new(Optional<IReadOnlyList<PipelineResponse>>.Some(value), default, default);

    public static Pipelines MapOfPipelineResponse(IReadOnlyDictionary<string, PipelineResponse> value) =>
        new(
            default,
            Optional<IReadOnlyDictionary<string, PipelineResponse>>.Some(value.ToOrdinalDictionary()),
            default);

    internal static Pipelines Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetListOfPipelineResponse([NotNullWhen(true)] out IReadOnlyList<PipelineResponse>? value) =>
        _listOfPipelineResponseValue.TryGetValue(out value);

    public bool TryGetMapOfPipelineResponse([NotNullWhen(true)] out IReadOnlyDictionary<string, PipelineResponse>? value) =>
        _mapOfPipelineResponseValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<IReadOnlyList<PipelineResponse>, TResult> onListOfPipelineResponse,
        Func<IReadOnlyDictionary<string, PipelineResponse>, TResult> onMapOfPipelineResponse,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListOfPipelineResponse(out var listOfPipelineResponseValue) => onListOfPipelineResponse(
                listOfPipelineResponseValue),
            _ when TryGetMapOfPipelineResponse(out var mapOfPipelineResponseValue) => onMapOfPipelineResponse(
                mapOfPipelineResponseValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Pipelines)} holds no value.")
        };

    public void Match(Action<IReadOnlyList<PipelineResponse>> onListOfPipelineResponse,
        Action<IReadOnlyDictionary<string, PipelineResponse>> onMapOfPipelineResponse,
        Action<JsonElement> otherwise)
    {
        if (TryGetListOfPipelineResponse(out var listOfPipelineResponseValue)) onListOfPipelineResponse(
            listOfPipelineResponseValue);
        else if (TryGetMapOfPipelineResponse(out var mapOfPipelineResponseValue)) onMapOfPipelineResponse(
            mapOfPipelineResponseValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Pipelines)} holds no value.");
    }

    public virtual bool Equals(Pipelines? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetListOfPipelineResponse(out var value) => other.TryGetListOfPipelineResponse(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetMapOfPipelineResponse(out var value) => other.TryGetMapOfPipelineResponse(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUnknown(out var value) => other.TryGetUnknown(out var otherValue)
                && value.ValueEquals(otherValue),
            _ => false
        };
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);

        if (TryGetListOfPipelineResponse(out var listOfPipelineResponseValue))
        {
            hash.Add(0);
            hash.AddValue(listOfPipelineResponseValue);
        }
        else if (TryGetMapOfPipelineResponse(out var mapOfPipelineResponseValue))
        {
            hash.Add(1);
            hash.AddValue(mapOfPipelineResponseValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class PipelinesConverter : JsonConverter<Pipelines>
{
    public override Pipelines Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<IReadOnlyList<PipelineResponse>>(
            root,
            options,
            out var listOfPipelineResponseValue))
        {
            return Pipelines.ListOfPipelineResponse(listOfPipelineResponseValue);
        }
        if (JsonSerializer.TryDeserialize<IReadOnlyDictionary<string, PipelineResponse>>(
            root,
            options,
            out var mapOfPipelineResponseValue))
        {
            return Pipelines.MapOfPipelineResponse(mapOfPipelineResponseValue);
        }
        return Pipelines.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Pipelines value, JsonSerializerOptions options)
    {
        if (value.TryGetListOfPipelineResponse(out var listOfPipelineResponseValue))
        {
            JsonSerializer.Serialize(writer, listOfPipelineResponseValue, options);
        }
        else if (value.TryGetMapOfPipelineResponse(out var mapOfPipelineResponseValue))
        {
            JsonSerializer.Serialize(writer, mapOfPipelineResponseValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Pipelines)} contains no valid value to serialize.");
        }
    }
}
