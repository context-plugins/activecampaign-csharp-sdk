using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models.AnyOf;

[JsonConverter(typeof(EntitlementsConverter))]
public record Entitlements
{
    private readonly Optional<IReadOnlyList<ProductEntitlementDto>> _listOfProductEntitlementDtoValue;

    private readonly Optional<IReadOnlyDictionary<string, ProductEntitlementDto>> _mapOfProductEntitlementDtoValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Entitlements(Optional<IReadOnlyList<ProductEntitlementDto>> listOfProductEntitlementDtoValue,
        Optional<IReadOnlyDictionary<string, ProductEntitlementDto>> mapOfProductEntitlementDtoValue,
        Optional<UnknownArm> unknownValue)
    {
        _listOfProductEntitlementDtoValue = listOfProductEntitlementDtoValue;
        _mapOfProductEntitlementDtoValue = mapOfProductEntitlementDtoValue;
        _unknownValue = unknownValue;
    }

    public static Entitlements ListOfProductEntitlementDto(IReadOnlyList<ProductEntitlementDto> value) =>
        new(Optional<IReadOnlyList<ProductEntitlementDto>>.Some(value), default, default);

    public static Entitlements MapOfProductEntitlementDto(IReadOnlyDictionary<string, ProductEntitlementDto> value) =>
        new(
            default,
            Optional<IReadOnlyDictionary<string, ProductEntitlementDto>>.Some(value.ToOrdinalDictionary()),
            default);

    internal static Entitlements Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetListOfProductEntitlementDto([NotNullWhen(true)] out IReadOnlyList<ProductEntitlementDto>? value) =>
        _listOfProductEntitlementDtoValue.TryGetValue(out value);

    public bool TryGetMapOfProductEntitlementDto([NotNullWhen(true)] out IReadOnlyDictionary<string, ProductEntitlementDto>? value) =>
        _mapOfProductEntitlementDtoValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<IReadOnlyList<ProductEntitlementDto>, TResult> onListOfProductEntitlementDto,
        Func<IReadOnlyDictionary<string, ProductEntitlementDto>, TResult> onMapOfProductEntitlementDto,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListOfProductEntitlementDto(
                out var listOfProductEntitlementDtoValue) => onListOfProductEntitlementDto(
                listOfProductEntitlementDtoValue),
            _ when TryGetMapOfProductEntitlementDto(
                out var mapOfProductEntitlementDtoValue) => onMapOfProductEntitlementDto(
                mapOfProductEntitlementDtoValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Entitlements)} holds no value.")
        };

    public void Match(Action<IReadOnlyList<ProductEntitlementDto>> onListOfProductEntitlementDto,
        Action<IReadOnlyDictionary<string, ProductEntitlementDto>> onMapOfProductEntitlementDto,
        Action<JsonElement> otherwise)
    {
        if (TryGetListOfProductEntitlementDto(out var listOfProductEntitlementDtoValue)) onListOfProductEntitlementDto(
            listOfProductEntitlementDtoValue);
        else if (TryGetMapOfProductEntitlementDto(
            out var mapOfProductEntitlementDtoValue)) onMapOfProductEntitlementDto(mapOfProductEntitlementDtoValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Entitlements)} holds no value.");
    }

    public virtual bool Equals(Entitlements? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetListOfProductEntitlementDto(out var value) => other.TryGetListOfProductEntitlementDto(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetMapOfProductEntitlementDto(out var value) => other.TryGetMapOfProductEntitlementDto(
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

        if (TryGetListOfProductEntitlementDto(out var listOfProductEntitlementDtoValue))
        {
            hash.Add(0);
            hash.AddValue(listOfProductEntitlementDtoValue);
        }
        else if (TryGetMapOfProductEntitlementDto(out var mapOfProductEntitlementDtoValue))
        {
            hash.Add(1);
            hash.AddValue(mapOfProductEntitlementDtoValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class EntitlementsConverter : JsonConverter<Entitlements>
{
    public override Entitlements Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<IReadOnlyList<ProductEntitlementDto>>(
            root,
            options,
            out var listOfProductEntitlementDtoValue))
        {
            return Entitlements.ListOfProductEntitlementDto(listOfProductEntitlementDtoValue);
        }
        if (JsonSerializer.TryDeserialize<IReadOnlyDictionary<string, ProductEntitlementDto>>(
            root,
            options,
            out var mapOfProductEntitlementDtoValue))
        {
            return Entitlements.MapOfProductEntitlementDto(mapOfProductEntitlementDtoValue);
        }
        return Entitlements.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Entitlements value, JsonSerializerOptions options)
    {
        if (value.TryGetListOfProductEntitlementDto(out var listOfProductEntitlementDtoValue))
        {
            JsonSerializer.Serialize(writer, listOfProductEntitlementDtoValue, options);
        }
        else if (value.TryGetMapOfProductEntitlementDto(out var mapOfProductEntitlementDtoValue))
        {
            JsonSerializer.Serialize(writer, mapOfProductEntitlementDtoValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Entitlements)} contains no valid value to serialize.");
        }
    }
}
