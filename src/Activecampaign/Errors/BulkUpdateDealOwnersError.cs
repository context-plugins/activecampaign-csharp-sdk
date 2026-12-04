using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Models;
using Activecampaign.Models;

namespace Activecampaign.Errors;

public sealed class BulkUpdateDealOwnersError : ApiError
{
    private readonly Optional<DealsBulkUpdate422ErrorBulkUpdateDealOwners> _dealsBulkUpdate422ErrorBulkUpdateDealOwnersValue;

    private BulkUpdateDealOwnersError(Optional<DealsBulkUpdate422ErrorBulkUpdateDealOwners> dealsBulkUpdate422ErrorBulkUpdateDealOwnersValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _dealsBulkUpdate422ErrorBulkUpdateDealOwnersValue = dealsBulkUpdate422ErrorBulkUpdateDealOwnersValue;
    }

    private static BulkUpdateDealOwnersError AsDealsBulkUpdate422ErrorBulkUpdateDealOwners(DealsBulkUpdate422ErrorBulkUpdateDealOwners value) =>
        new(Optional<DealsBulkUpdate422ErrorBulkUpdateDealOwners>.Some(value), default);

    private static BulkUpdateDealOwnersError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetDealsBulkUpdate422ErrorBulkUpdateDealOwners([NotNullWhen(true)] out DealsBulkUpdate422ErrorBulkUpdateDealOwners? value) =>
        _dealsBulkUpdate422ErrorBulkUpdateDealOwnersValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<DealsBulkUpdate422ErrorBulkUpdateDealOwners, TResult> onDealsBulkUpdate422ErrorBulkUpdateDealOwners,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetDealsBulkUpdate422ErrorBulkUpdateDealOwners(
                out var dealsBulkUpdate422ErrorBulkUpdateDealOwnersValue) => onDealsBulkUpdate422ErrorBulkUpdateDealOwners(
                dealsBulkUpdate422ErrorBulkUpdateDealOwnersValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(BulkUpdateDealOwnersError)} holds no value.")
        };

    public void Match(Action<DealsBulkUpdate422ErrorBulkUpdateDealOwners> onDealsBulkUpdate422ErrorBulkUpdateDealOwners,
        Action<RawError> otherwise)
    {
        if (TryGetDealsBulkUpdate422ErrorBulkUpdateDealOwners(
            out var dealsBulkUpdate422ErrorBulkUpdateDealOwnersValue)) onDealsBulkUpdate422ErrorBulkUpdateDealOwners(
            dealsBulkUpdate422ErrorBulkUpdateDealOwnersValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(BulkUpdateDealOwnersError)} holds no value.");
    }

    private static Task<BulkUpdateDealOwnersError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            422 => response.Json<DealsBulkUpdate422ErrorBulkUpdateDealOwners>().As(
                AsDealsBulkUpdate422ErrorBulkUpdateDealOwners),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<BulkUpdateDealOwnersError> Response { get; } = new(Create);
}
