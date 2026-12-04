using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class UpdateCustomFieldFieldGroupError : ApiError
{
    private readonly Optional<GroupMembers403ErrorModel> _groupMembers403ErrorModelValue;

    private readonly Optional<GroupMembers404ErrorModel> _groupMembers404ErrorModelValue;

    private readonly Optional<GroupMembers422ErrorModel> _groupMembers422ErrorModelValue;

    private UpdateCustomFieldFieldGroupError(Optional<GroupMembers403ErrorModel> groupMembers403ErrorModelValue,
        Optional<GroupMembers404ErrorModel> groupMembers404ErrorModelValue,
        Optional<GroupMembers422ErrorModel> groupMembers422ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _groupMembers403ErrorModelValue = groupMembers403ErrorModelValue;
        _groupMembers404ErrorModelValue = groupMembers404ErrorModelValue;
        _groupMembers422ErrorModelValue = groupMembers422ErrorModelValue;
    }

    private static UpdateCustomFieldFieldGroupError AsGroupMembers403ErrorModel(GroupMembers403ErrorModel value) =>
        new(Optional<GroupMembers403ErrorModel>.Some(value), default, default, default);

    private static UpdateCustomFieldFieldGroupError AsGroupMembers404ErrorModel(GroupMembers404ErrorModel value) =>
        new(default, Optional<GroupMembers404ErrorModel>.Some(value), default, default);

    private static UpdateCustomFieldFieldGroupError AsGroupMembers422ErrorModel(GroupMembers422ErrorModel value) =>
        new(default, default, Optional<GroupMembers422ErrorModel>.Some(value), default);

    private static UpdateCustomFieldFieldGroupError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetGroupMembers403ErrorModel([NotNullWhen(true)] out GroupMembers403ErrorModel? value) =>
        _groupMembers403ErrorModelValue.TryGetValue(out value);

    public bool TryGetGroupMembers404ErrorModel([NotNullWhen(true)] out GroupMembers404ErrorModel? value) =>
        _groupMembers404ErrorModelValue.TryGetValue(out value);

    public bool TryGetGroupMembers422ErrorModel([NotNullWhen(true)] out GroupMembers422ErrorModel? value) =>
        _groupMembers422ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<GroupMembers403ErrorModel, TResult> onGroupMembers403ErrorModel,
        Func<GroupMembers404ErrorModel, TResult> onGroupMembers404ErrorModel,
        Func<GroupMembers422ErrorModel, TResult> onGroupMembers422ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGroupMembers403ErrorModel(
                out var groupMembers403ErrorModelValue) => onGroupMembers403ErrorModel(groupMembers403ErrorModelValue),
            _ when TryGetGroupMembers404ErrorModel(
                out var groupMembers404ErrorModelValue) => onGroupMembers404ErrorModel(groupMembers404ErrorModelValue),
            _ when TryGetGroupMembers422ErrorModel(
                out var groupMembers422ErrorModelValue) => onGroupMembers422ErrorModel(groupMembers422ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateCustomFieldFieldGroupError)} holds no value.")
        };

    public void Match(Action<GroupMembers403ErrorModel> onGroupMembers403ErrorModel,
        Action<GroupMembers404ErrorModel> onGroupMembers404ErrorModel,
        Action<GroupMembers422ErrorModel> onGroupMembers422ErrorModel,
        Action<RawError> otherwise)
    {
        if (TryGetGroupMembers403ErrorModel(out var groupMembers403ErrorModelValue)) onGroupMembers403ErrorModel(
            groupMembers403ErrorModelValue);
        else if (TryGetGroupMembers404ErrorModel(out var groupMembers404ErrorModelValue)) onGroupMembers404ErrorModel(
            groupMembers404ErrorModelValue);
        else if (TryGetGroupMembers422ErrorModel(out var groupMembers422ErrorModelValue)) onGroupMembers422ErrorModel(
            groupMembers422ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateCustomFieldFieldGroupError)} holds no value.");
    }

    private static Task<UpdateCustomFieldFieldGroupError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            403 => response.Json<GroupMembers403ErrorModel>().As(AsGroupMembers403ErrorModel),
            404 => response.Json<GroupMembers404ErrorModel>().As(AsGroupMembers404ErrorModel),
            422 => response.Json<GroupMembers422ErrorModel>().As(AsGroupMembers422ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateCustomFieldFieldGroupError> Response { get; } = new(Create);
}
