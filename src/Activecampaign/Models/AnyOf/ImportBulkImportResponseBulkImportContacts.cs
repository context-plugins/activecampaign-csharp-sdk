using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models.AnyOf;

[JsonConverter(typeof(ImportBulkImportResponseBulkImportContactsConverter))]
public record ImportBulkImportResponseBulkImportContacts
{
    private readonly Optional<ContactCreateFail> _contactCreateFailValue;

    private readonly Optional<OtherError> _otherErrorValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private ImportBulkImportResponseBulkImportContacts(Optional<ContactCreateFail> contactCreateFailValue,
        Optional<OtherError> otherErrorValue,
        Optional<UnknownArm> unknownValue)
    {
        _contactCreateFailValue = contactCreateFailValue;
        _otherErrorValue = otherErrorValue;
        _unknownValue = unknownValue;
    }

    public static ImportBulkImportResponseBulkImportContacts ContactCreateFail(ContactCreateFail value) =>
        new(Optional<ContactCreateFail>.Some(value), default, default);

    public static ImportBulkImportResponseBulkImportContacts OtherError(OtherError value) =>
        new(default, Optional<OtherError>.Some(value), default);

    internal static ImportBulkImportResponseBulkImportContacts Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetContactCreateFail([NotNullWhen(true)] out ContactCreateFail? value) =>
        _contactCreateFailValue.TryGetValue(out value);

    public bool TryGetOtherError([NotNullWhen(true)] out OtherError? value) => _otherErrorValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator ImportBulkImportResponseBulkImportContacts(ContactCreateFail value) =>
        ContactCreateFail(value);

    public static implicit operator ImportBulkImportResponseBulkImportContacts(OtherError value) => OtherError(value);

    public TResult Match<TResult>(Func<ContactCreateFail, TResult> onContactCreateFail,
        Func<OtherError, TResult> onOtherError,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetContactCreateFail(out var contactCreateFailValue) => onContactCreateFail(
                contactCreateFailValue),
            _ when TryGetOtherError(out var otherErrorValue) => onOtherError(otherErrorValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(ImportBulkImportResponseBulkImportContacts)} holds no value.")
        };

    public void Match(Action<ContactCreateFail> onContactCreateFail,
        Action<OtherError> onOtherError,
        Action<JsonElement> otherwise)
    {
        if (TryGetContactCreateFail(out var contactCreateFailValue)) onContactCreateFail(contactCreateFailValue);
        else if (TryGetOtherError(out var otherErrorValue)) onOtherError(otherErrorValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException(
            $"{nameof(ImportBulkImportResponseBulkImportContacts)} holds no value.");
    }

    public virtual bool Equals(ImportBulkImportResponseBulkImportContacts? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetContactCreateFail(out var value) => other.TryGetContactCreateFail(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetOtherError(out var value) => other.TryGetOtherError(out var otherValue)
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

        if (TryGetContactCreateFail(out var contactCreateFailValue))
        {
            hash.Add(0);
            hash.AddValue(contactCreateFailValue);
        }
        else if (TryGetOtherError(out var otherErrorValue))
        {
            hash.Add(1);
            hash.AddValue(otherErrorValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class ImportBulkImportResponseBulkImportContactsConverter : JsonConverter<ImportBulkImportResponseBulkImportContacts>
{
    public override ImportBulkImportResponseBulkImportContacts Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<ContactCreateFail>(root, options, out var contactCreateFailValue))
        {
            return ImportBulkImportResponseBulkImportContacts.ContactCreateFail(contactCreateFailValue);
        }
        if (JsonSerializer.TryDeserialize<OtherError>(root, options, out var otherErrorValue))
        {
            return ImportBulkImportResponseBulkImportContacts.OtherError(otherErrorValue);
        }
        return ImportBulkImportResponseBulkImportContacts.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        ImportBulkImportResponseBulkImportContacts value,
        JsonSerializerOptions options)
    {
        if (value.TryGetContactCreateFail(out var contactCreateFailValue))
        {
            JsonSerializer.Serialize(writer, contactCreateFailValue, options);
        }
        else if (value.TryGetOtherError(out var otherErrorValue))
        {
            JsonSerializer.Serialize(writer, otherErrorValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(ImportBulkImportResponseBulkImportContacts)} contains no valid value to serialize.");
        }
    }
}
