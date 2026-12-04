using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models.AnyOf;

[JsonConverter(typeof(HostedAccountsConverter))]
public record HostedAccounts
{
    private readonly Optional<IReadOnlyList<ChildAccountResponse>> _listOfChildAccountResponseValue;

    private readonly Optional<IReadOnlyDictionary<string, ChildAccountResponse>> _mapOfChildAccountResponseValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private HostedAccounts(Optional<IReadOnlyList<ChildAccountResponse>> listOfChildAccountResponseValue,
        Optional<IReadOnlyDictionary<string, ChildAccountResponse>> mapOfChildAccountResponseValue,
        Optional<UnknownArm> unknownValue)
    {
        _listOfChildAccountResponseValue = listOfChildAccountResponseValue;
        _mapOfChildAccountResponseValue = mapOfChildAccountResponseValue;
        _unknownValue = unknownValue;
    }

    public static HostedAccounts ListOfChildAccountResponse(IReadOnlyList<ChildAccountResponse> value) =>
        new(Optional<IReadOnlyList<ChildAccountResponse>>.Some(value), default, default);

    public static HostedAccounts MapOfChildAccountResponse(IReadOnlyDictionary<string, ChildAccountResponse> value) =>
        new(
            default,
            Optional<IReadOnlyDictionary<string, ChildAccountResponse>>.Some(value.ToOrdinalDictionary()),
            default);

    internal static HostedAccounts Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetListOfChildAccountResponse([NotNullWhen(true)] out IReadOnlyList<ChildAccountResponse>? value) =>
        _listOfChildAccountResponseValue.TryGetValue(out value);

    public bool TryGetMapOfChildAccountResponse([NotNullWhen(true)] out IReadOnlyDictionary<string, ChildAccountResponse>? value) =>
        _mapOfChildAccountResponseValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<IReadOnlyList<ChildAccountResponse>, TResult> onListOfChildAccountResponse,
        Func<IReadOnlyDictionary<string, ChildAccountResponse>, TResult> onMapOfChildAccountResponse,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListOfChildAccountResponse(
                out var listOfChildAccountResponseValue) => onListOfChildAccountResponse(
                listOfChildAccountResponseValue),
            _ when TryGetMapOfChildAccountResponse(
                out var mapOfChildAccountResponseValue) => onMapOfChildAccountResponse(mapOfChildAccountResponseValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(HostedAccounts)} holds no value.")
        };

    public void Match(Action<IReadOnlyList<ChildAccountResponse>> onListOfChildAccountResponse,
        Action<IReadOnlyDictionary<string, ChildAccountResponse>> onMapOfChildAccountResponse,
        Action<JsonElement> otherwise)
    {
        if (TryGetListOfChildAccountResponse(out var listOfChildAccountResponseValue)) onListOfChildAccountResponse(
            listOfChildAccountResponseValue);
        else if (TryGetMapOfChildAccountResponse(out var mapOfChildAccountResponseValue)) onMapOfChildAccountResponse(
            mapOfChildAccountResponseValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(HostedAccounts)} holds no value.");
    }

    public virtual bool Equals(HostedAccounts? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetListOfChildAccountResponse(out var value) => other.TryGetListOfChildAccountResponse(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetMapOfChildAccountResponse(out var value) => other.TryGetMapOfChildAccountResponse(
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

        if (TryGetListOfChildAccountResponse(out var listOfChildAccountResponseValue))
        {
            hash.Add(0);
            hash.AddValue(listOfChildAccountResponseValue);
        }
        else if (TryGetMapOfChildAccountResponse(out var mapOfChildAccountResponseValue))
        {
            hash.Add(1);
            hash.AddValue(mapOfChildAccountResponseValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class HostedAccountsConverter : JsonConverter<HostedAccounts>
{
    public override HostedAccounts Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<IReadOnlyList<ChildAccountResponse>>(
            root,
            options,
            out var listOfChildAccountResponseValue))
        {
            return HostedAccounts.ListOfChildAccountResponse(listOfChildAccountResponseValue);
        }
        if (JsonSerializer.TryDeserialize<IReadOnlyDictionary<string, ChildAccountResponse>>(
            root,
            options,
            out var mapOfChildAccountResponseValue))
        {
            return HostedAccounts.MapOfChildAccountResponse(mapOfChildAccountResponseValue);
        }
        return HostedAccounts.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, HostedAccounts value, JsonSerializerOptions options)
    {
        if (value.TryGetListOfChildAccountResponse(out var listOfChildAccountResponseValue))
        {
            JsonSerializer.Serialize(writer, listOfChildAccountResponseValue, options);
        }
        else if (value.TryGetMapOfChildAccountResponse(out var mapOfChildAccountResponseValue))
        {
            JsonSerializer.Serialize(writer, mapOfChildAccountResponseValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(HostedAccounts)} contains no valid value to serialize.");
        }
    }
}
