using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class DeleteACustomFieldRelationshipToListsError : ApiError
{
    private readonly Optional<FieldRels403ErrorModel> _fieldRels403ErrorModelValue;

    private DeleteACustomFieldRelationshipToListsError(Optional<FieldRels403ErrorModel> fieldRels403ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _fieldRels403ErrorModelValue = fieldRels403ErrorModelValue;
    }

    private static DeleteACustomFieldRelationshipToListsError AsFieldRels403ErrorModel(FieldRels403ErrorModel value) =>
        new(Optional<FieldRels403ErrorModel>.Some(value), default);

    private static DeleteACustomFieldRelationshipToListsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetFieldRels403ErrorModel([NotNullWhen(true)] out FieldRels403ErrorModel? value) =>
        _fieldRels403ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<FieldRels403ErrorModel, TResult> onFieldRels403ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetFieldRels403ErrorModel(out var fieldRels403ErrorModelValue) => onFieldRels403ErrorModel(
                fieldRels403ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(DeleteACustomFieldRelationshipToListsError)} holds no value.")
        };

    public void Match(Action<FieldRels403ErrorModel> onFieldRels403ErrorModel, Action<RawError> otherwise)
    {
        if (TryGetFieldRels403ErrorModel(out var fieldRels403ErrorModelValue)) onFieldRels403ErrorModel(
            fieldRels403ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(DeleteACustomFieldRelationshipToListsError)} holds no value.");
    }

    private static Task<DeleteACustomFieldRelationshipToListsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            403 => response.Json<FieldRels403ErrorModel>().As(AsFieldRels403ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteACustomFieldRelationshipToListsError> Response { get; } = new(Create);
}
