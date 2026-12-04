using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Activecampaign.Core;
using Activecampaign.Core.Authentication;
using Activecampaign.Core.Exceptions;
using Activecampaign.Core.Models;
using Activecampaign.Core.Request;
using Activecampaign.Core.Response;
using Activecampaign.Errors;
using Activecampaign.Models;
using Activecampaign.Requests.ChildAccounts;

namespace Activecampaign.Api;

/// <summary>
/// Manage reseller child accounts.
/// </summary>
public sealed class ChildAccounts
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ChildAccounts(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get a list of accounts that can be used to create snapshots
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAccountForSnapshotResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetChildAccountsGetForSnapshotsError"/> when the server returns an error response.</exception>
    public Task<ListAccountForSnapshotResponse> GetChildAccountsGetForSnapshots(GetChildAccountsGetForSnapshotsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi("/api/child-accounts/v1/snapshots"),
            [],
            [
                new Param("sort_by", request.SortBy),
                new Param("sort_direction", request.SortDirection),
                new Param("search", request.Search),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAccountForSnapshotResponse>(),
            GetChildAccountsGetForSnapshotsError.Response,
            AuthScheme.Any(_auth.PartnerApiKey, _auth.PartnerJwtBearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a list of child accounts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ChildAccountListResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetChildAccountsGetListError"/> when the server returns an error response.</exception>
    public Task<ChildAccountListResponse> GetChildAccountsGetList(GetChildAccountsGetListRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi("/api/child-accounts/v1/"),
            [],
            [
                new Param("search", request.Search),
                new Param("id", request.Id),
                new Param("page", request.Page),
                new Param("limit", request.Limit),
                new Param("is_archived", request.IsArchived),
                new Param("sort_by", request.SortBy),
                new Param("sort_direction", request.SortDirection),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ChildAccountListResponse>(),
            GetChildAccountsGetListError.Response,
            AuthScheme.Any(_auth.PartnerApiKey, _auth.PartnerJwtBearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostChildAccountsCreateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// For getting list of products use documentation here: https://www.activecampaign.com/partner/api/v2/example.php?call=/api/v1/products.
    /// More detailed instructions can be found in Step 1 of this document: https://www.activecampaign.com/partner/api/v2/account_add_flow.php
    /// </remarks>
    public Task PostChildAccountsCreate(PostChildAccountsCreateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi("/api/child-accounts/v1/"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            VoidResponse.Instance,
            PostChildAccountsCreateError.Response,
            AuthScheme.Any(_auth.PartnerApiKey, _auth.PartnerJwtBearerAuth),
            requestOptions,
            cancellationToken);
}
