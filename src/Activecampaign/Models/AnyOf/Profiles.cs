using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models.AnyOf;

[JsonConverter(typeof(ProfilesConverter))]
public record Profiles
{
    private readonly Optional<IReadOnlyList<ProfileResponse>> _listOfProfileResponseValue;

    private readonly Optional<IReadOnlyDictionary<string, ProfileResponse>> _mapOfProfileResponseValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Profiles(Optional<IReadOnlyList<ProfileResponse>> listOfProfileResponseValue,
        Optional<IReadOnlyDictionary<string, ProfileResponse>> mapOfProfileResponseValue,
        Optional<UnknownArm> unknownValue)
    {
        _listOfProfileResponseValue = listOfProfileResponseValue;
        _mapOfProfileResponseValue = mapOfProfileResponseValue;
        _unknownValue = unknownValue;
    }

    public static Profiles ListOfProfileResponse(IReadOnlyList<ProfileResponse> value) =>
        new(Optional<IReadOnlyList<ProfileResponse>>.Some(value), default, default);

    public static Profiles MapOfProfileResponse(IReadOnlyDictionary<string, ProfileResponse> value) =>
        new(default, Optional<IReadOnlyDictionary<string, ProfileResponse>>.Some(value.ToOrdinalDictionary()), default);

    internal static Profiles Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetListOfProfileResponse([NotNullWhen(true)] out IReadOnlyList<ProfileResponse>? value) =>
        _listOfProfileResponseValue.TryGetValue(out value);

    public bool TryGetMapOfProfileResponse([NotNullWhen(true)] out IReadOnlyDictionary<string, ProfileResponse>? value) =>
        _mapOfProfileResponseValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<IReadOnlyList<ProfileResponse>, TResult> onListOfProfileResponse,
        Func<IReadOnlyDictionary<string, ProfileResponse>, TResult> onMapOfProfileResponse,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListOfProfileResponse(out var listOfProfileResponseValue) => onListOfProfileResponse(
                listOfProfileResponseValue),
            _ when TryGetMapOfProfileResponse(out var mapOfProfileResponseValue) => onMapOfProfileResponse(
                mapOfProfileResponseValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Profiles)} holds no value.")
        };

    public void Match(Action<IReadOnlyList<ProfileResponse>> onListOfProfileResponse,
        Action<IReadOnlyDictionary<string, ProfileResponse>> onMapOfProfileResponse,
        Action<JsonElement> otherwise)
    {
        if (TryGetListOfProfileResponse(out var listOfProfileResponseValue)) onListOfProfileResponse(
            listOfProfileResponseValue);
        else if (TryGetMapOfProfileResponse(out var mapOfProfileResponseValue)) onMapOfProfileResponse(
            mapOfProfileResponseValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Profiles)} holds no value.");
    }

    public virtual bool Equals(Profiles? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetListOfProfileResponse(out var value) => other.TryGetListOfProfileResponse(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetMapOfProfileResponse(out var value) => other.TryGetMapOfProfileResponse(out var otherValue)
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

        if (TryGetListOfProfileResponse(out var listOfProfileResponseValue))
        {
            hash.Add(0);
            hash.AddValue(listOfProfileResponseValue);
        }
        else if (TryGetMapOfProfileResponse(out var mapOfProfileResponseValue))
        {
            hash.Add(1);
            hash.AddValue(mapOfProfileResponseValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class ProfilesConverter : JsonConverter<Profiles>
{
    public override Profiles Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<IReadOnlyList<ProfileResponse>>(
            root,
            options,
            out var listOfProfileResponseValue))
        {
            return Profiles.ListOfProfileResponse(listOfProfileResponseValue);
        }
        if (JsonSerializer.TryDeserialize<IReadOnlyDictionary<string, ProfileResponse>>(
            root,
            options,
            out var mapOfProfileResponseValue))
        {
            return Profiles.MapOfProfileResponse(mapOfProfileResponseValue);
        }
        return Profiles.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Profiles value, JsonSerializerOptions options)
    {
        if (value.TryGetListOfProfileResponse(out var listOfProfileResponseValue))
        {
            JsonSerializer.Serialize(writer, listOfProfileResponseValue, options);
        }
        else if (value.TryGetMapOfProfileResponse(out var mapOfProfileResponseValue))
        {
            JsonSerializer.Serialize(writer, mapOfProfileResponseValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Profiles)} contains no valid value to serialize.");
        }
    }
}
