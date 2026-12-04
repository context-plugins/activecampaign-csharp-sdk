using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class CreateAListGroupPermissionError : ApiError
{
    private readonly Optional<ListGroups403ErrorCreateAListGroupPermission> _listGroups403ErrorCreateAListGroupPermissionValue;

    private CreateAListGroupPermissionError(Optional<ListGroups403ErrorCreateAListGroupPermission> listGroups403ErrorCreateAListGroupPermissionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _listGroups403ErrorCreateAListGroupPermissionValue = listGroups403ErrorCreateAListGroupPermissionValue;
    }

    private static CreateAListGroupPermissionError AsListGroups403ErrorCreateAListGroupPermission(ListGroups403ErrorCreateAListGroupPermission value) =>
        new(Optional<ListGroups403ErrorCreateAListGroupPermission>.Some(value), default);

    private static CreateAListGroupPermissionError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetListGroups403ErrorCreateAListGroupPermission([NotNullWhen(true)] out ListGroups403ErrorCreateAListGroupPermission? value) =>
        _listGroups403ErrorCreateAListGroupPermissionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ListGroups403ErrorCreateAListGroupPermission, TResult> onListGroups403ErrorCreateAListGroupPermission,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListGroups403ErrorCreateAListGroupPermission(
                out var listGroups403ErrorCreateAListGroupPermissionValue) => onListGroups403ErrorCreateAListGroupPermission(
                listGroups403ErrorCreateAListGroupPermissionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateAListGroupPermissionError)} holds no value.")
        };

    public void Match(Action<ListGroups403ErrorCreateAListGroupPermission> onListGroups403ErrorCreateAListGroupPermission,
        Action<RawError> otherwise)
    {
        if (TryGetListGroups403ErrorCreateAListGroupPermission(
            out var listGroups403ErrorCreateAListGroupPermissionValue)) onListGroups403ErrorCreateAListGroupPermission(
            listGroups403ErrorCreateAListGroupPermissionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateAListGroupPermissionError)} holds no value.");
    }

    private static Task<CreateAListGroupPermissionError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            403 => response.Json<ListGroups403ErrorCreateAListGroupPermission>().As(
                AsListGroups403ErrorCreateAListGroupPermission),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateAListGroupPermissionError> Response { get; } = new(Create);
}
