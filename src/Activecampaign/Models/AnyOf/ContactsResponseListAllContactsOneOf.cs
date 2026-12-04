using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models.AnyOf;

[JsonConverter(typeof(ContactsResponseListAllContactsOneOfConverter))]
public record ContactsResponseListAllContactsOneOf
{
    private readonly Optional<ContactsResponseListAllContacts> _contactsResponseListAllContactsValue;

    private readonly Optional<ContactsResponseListAllContactsWithScoreValues> _contactsResponseListAllContactsWithScoreValuesValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private ContactsResponseListAllContactsOneOf(Optional<ContactsResponseListAllContacts> contactsResponseListAllContactsValue,
        Optional<ContactsResponseListAllContactsWithScoreValues> contactsResponseListAllContactsWithScoreValuesValue,
        Optional<UnknownArm> unknownValue)
    {
        _contactsResponseListAllContactsValue = contactsResponseListAllContactsValue;
        _contactsResponseListAllContactsWithScoreValuesValue = contactsResponseListAllContactsWithScoreValuesValue;
        _unknownValue = unknownValue;
    }

    public static ContactsResponseListAllContactsOneOf ContactsResponseListAllContacts(ContactsResponseListAllContacts value) =>
        new(Optional<ContactsResponseListAllContacts>.Some(value), default, default);

    public static ContactsResponseListAllContactsOneOf ContactsResponseListAllContactsWithScoreValues(ContactsResponseListAllContactsWithScoreValues value) =>
        new(default, Optional<ContactsResponseListAllContactsWithScoreValues>.Some(value), default);

    internal static ContactsResponseListAllContactsOneOf Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetContactsResponseListAllContacts([NotNullWhen(true)] out ContactsResponseListAllContacts? value) =>
        _contactsResponseListAllContactsValue.TryGetValue(out value);

    public bool TryGetContactsResponseListAllContactsWithScoreValues([NotNullWhen(true)] out ContactsResponseListAllContactsWithScoreValues? value) =>
        _contactsResponseListAllContactsWithScoreValuesValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator ContactsResponseListAllContactsOneOf(ContactsResponseListAllContacts value) =>
        ContactsResponseListAllContacts(value);

    public static implicit operator ContactsResponseListAllContactsOneOf(ContactsResponseListAllContactsWithScoreValues value) =>
        ContactsResponseListAllContactsWithScoreValues(value);

    public TResult Match<TResult>(Func<ContactsResponseListAllContacts, TResult> onContactsResponseListAllContacts,
        Func<ContactsResponseListAllContactsWithScoreValues, TResult> onContactsResponseListAllContactsWithScoreValues,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContactsResponseListAllContacts(
                out var contactsResponseListAllContactsValue) => onContactsResponseListAllContacts(
                contactsResponseListAllContactsValue),
            _ when TryGetContactsResponseListAllContactsWithScoreValues(
                out var contactsResponseListAllContactsWithScoreValuesValue) => onContactsResponseListAllContactsWithScoreValues(
                contactsResponseListAllContactsWithScoreValuesValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(ContactsResponseListAllContactsOneOf)} holds no value.")
        };

    public void Match(Action<ContactsResponseListAllContacts> onContactsResponseListAllContacts,
        Action<ContactsResponseListAllContactsWithScoreValues> onContactsResponseListAllContactsWithScoreValues,
        Action<JsonElement> otherwise)
    {
        if (TryGetContactsResponseListAllContacts(
            out var contactsResponseListAllContactsValue)) onContactsResponseListAllContacts(
            contactsResponseListAllContactsValue);
        else if (TryGetContactsResponseListAllContactsWithScoreValues(
            out var contactsResponseListAllContactsWithScoreValuesValue)) onContactsResponseListAllContactsWithScoreValues(
            contactsResponseListAllContactsWithScoreValuesValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(ContactsResponseListAllContactsOneOf)} holds no value.");
    }

    public virtual bool Equals(ContactsResponseListAllContactsOneOf? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetContactsResponseListAllContacts(out var value) => other.TryGetContactsResponseListAllContacts(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetContactsResponseListAllContactsWithScoreValues(
                out var value) => other.TryGetContactsResponseListAllContactsWithScoreValues(out var otherValue)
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

        if (TryGetContactsResponseListAllContacts(out var contactsResponseListAllContactsValue))
        {
            hash.Add(0);
            hash.AddValue(contactsResponseListAllContactsValue);
        }
        else if (TryGetContactsResponseListAllContactsWithScoreValues(
            out var contactsResponseListAllContactsWithScoreValuesValue))
        {
            hash.Add(1);
            hash.AddValue(contactsResponseListAllContactsWithScoreValuesValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class ContactsResponseListAllContactsOneOfConverter : JsonConverter<ContactsResponseListAllContactsOneOf>
{
    public override ContactsResponseListAllContactsOneOf Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<ContactsResponseListAllContacts>(
            root,
            options,
            out var contactsResponseListAllContactsValue))
        {
            return ContactsResponseListAllContactsOneOf.ContactsResponseListAllContacts(
                contactsResponseListAllContactsValue);
        }
        if (JsonSerializer.TryDeserialize<ContactsResponseListAllContactsWithScoreValues>(
            root,
            options,
            out var contactsResponseListAllContactsWithScoreValuesValue))
        {
            return ContactsResponseListAllContactsOneOf.ContactsResponseListAllContactsWithScoreValues(
                contactsResponseListAllContactsWithScoreValuesValue);
        }
        return ContactsResponseListAllContactsOneOf.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        ContactsResponseListAllContactsOneOf value,
        JsonSerializerOptions options)
    {
        if (value.TryGetContactsResponseListAllContacts(out var contactsResponseListAllContactsValue))
        {
            JsonSerializer.Serialize(writer, contactsResponseListAllContactsValue, options);
        }
        else if (value.TryGetContactsResponseListAllContactsWithScoreValues(
            out var contactsResponseListAllContactsWithScoreValuesValue))
        {
            JsonSerializer.Serialize(writer, contactsResponseListAllContactsWithScoreValuesValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(ContactsResponseListAllContactsOneOf)} contains no valid value to serialize.");
        }
    }
}
