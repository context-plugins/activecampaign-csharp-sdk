using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models.AnyOf;

[JsonConverter(typeof(DataActiveCampaignApiV3AccountsApiConverter))]
public record DataActiveCampaignApiV3AccountsApi
{
    private readonly Optional<IReadOnlyList<CustomInstructionResponse>> _listOfCustomInstructionResponseValue;

    private readonly Optional<IReadOnlyDictionary<string, CustomInstructionResponse>> _mapOfCustomInstructionResponseValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private DataActiveCampaignApiV3AccountsApi(Optional<IReadOnlyList<CustomInstructionResponse>> listOfCustomInstructionResponseValue,
        Optional<IReadOnlyDictionary<string, CustomInstructionResponse>> mapOfCustomInstructionResponseValue,
        Optional<UnknownArm> unknownValue)
    {
        _listOfCustomInstructionResponseValue = listOfCustomInstructionResponseValue;
        _mapOfCustomInstructionResponseValue = mapOfCustomInstructionResponseValue;
        _unknownValue = unknownValue;
    }

    public static DataActiveCampaignApiV3AccountsApi ListOfCustomInstructionResponse(IReadOnlyList<CustomInstructionResponse> value) =>
        new(Optional<IReadOnlyList<CustomInstructionResponse>>.Some(value), default, default);

    public static DataActiveCampaignApiV3AccountsApi MapOfCustomInstructionResponse(IReadOnlyDictionary<string, CustomInstructionResponse> value) =>
        new(
            default,
            Optional<IReadOnlyDictionary<string, CustomInstructionResponse>>.Some(value.ToOrdinalDictionary()),
            default);

    internal static DataActiveCampaignApiV3AccountsApi Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetListOfCustomInstructionResponse([NotNullWhen(true)] out IReadOnlyList<CustomInstructionResponse>? value) =>
        _listOfCustomInstructionResponseValue.TryGetValue(out value);

    public bool TryGetMapOfCustomInstructionResponse([NotNullWhen(true)] out IReadOnlyDictionary<string, CustomInstructionResponse>? value) =>
        _mapOfCustomInstructionResponseValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<IReadOnlyList<CustomInstructionResponse>, TResult> onListOfCustomInstructionResponse,
        Func<IReadOnlyDictionary<string, CustomInstructionResponse>, TResult> onMapOfCustomInstructionResponse,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListOfCustomInstructionResponse(
                out var listOfCustomInstructionResponseValue) => onListOfCustomInstructionResponse(
                listOfCustomInstructionResponseValue),
            _ when TryGetMapOfCustomInstructionResponse(
                out var mapOfCustomInstructionResponseValue) => onMapOfCustomInstructionResponse(
                mapOfCustomInstructionResponseValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(DataActiveCampaignApiV3AccountsApi)} holds no value.")
        };

    public void Match(Action<IReadOnlyList<CustomInstructionResponse>> onListOfCustomInstructionResponse,
        Action<IReadOnlyDictionary<string, CustomInstructionResponse>> onMapOfCustomInstructionResponse,
        Action<JsonElement> otherwise)
    {
        if (TryGetListOfCustomInstructionResponse(
            out var listOfCustomInstructionResponseValue)) onListOfCustomInstructionResponse(
            listOfCustomInstructionResponseValue);
        else if (TryGetMapOfCustomInstructionResponse(
            out var mapOfCustomInstructionResponseValue)) onMapOfCustomInstructionResponse(
            mapOfCustomInstructionResponseValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(DataActiveCampaignApiV3AccountsApi)} holds no value.");
    }

    public virtual bool Equals(DataActiveCampaignApiV3AccountsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetListOfCustomInstructionResponse(out var value) => other.TryGetListOfCustomInstructionResponse(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetMapOfCustomInstructionResponse(out var value) => other.TryGetMapOfCustomInstructionResponse(
                    out var otherValue)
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

        if (TryGetListOfCustomInstructionResponse(out var listOfCustomInstructionResponseValue))
        {
            hash.Add(0);
            hash.AddValue(listOfCustomInstructionResponseValue);
        }
        else if (TryGetMapOfCustomInstructionResponse(out var mapOfCustomInstructionResponseValue))
        {
            hash.Add(1);
            hash.AddValue(mapOfCustomInstructionResponseValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class DataActiveCampaignApiV3AccountsApiConverter : JsonConverter<DataActiveCampaignApiV3AccountsApi>
{
    public override DataActiveCampaignApiV3AccountsApi Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<IReadOnlyList<CustomInstructionResponse>>(
            root,
            options,
            out var listOfCustomInstructionResponseValue))
        {
            return DataActiveCampaignApiV3AccountsApi.ListOfCustomInstructionResponse(
                listOfCustomInstructionResponseValue);
        }
        if (JsonSerializer.TryDeserialize<IReadOnlyDictionary<string, CustomInstructionResponse>>(
            root,
            options,
            out var mapOfCustomInstructionResponseValue))
        {
            return DataActiveCampaignApiV3AccountsApi.MapOfCustomInstructionResponse(
                mapOfCustomInstructionResponseValue);
        }
        return DataActiveCampaignApiV3AccountsApi.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        DataActiveCampaignApiV3AccountsApi value,
        JsonSerializerOptions options)
    {
        if (value.TryGetListOfCustomInstructionResponse(out var listOfCustomInstructionResponseValue))
        {
            JsonSerializer.Serialize(writer, listOfCustomInstructionResponseValue, options);
        }
        else if (value.TryGetMapOfCustomInstructionResponse(out var mapOfCustomInstructionResponseValue))
        {
            JsonSerializer.Serialize(writer, mapOfCustomInstructionResponseValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(DataActiveCampaignApiV3AccountsApi)} contains no valid value to serialize.");
        }
    }
}
