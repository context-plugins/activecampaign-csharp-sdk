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
using Activecampaign.Requests.ChildAccountSnapshots;

namespace Activecampaign.Api;

/// <summary>
/// Create and manage snapshots of reseller child accounts.
/// </summary>
public sealed class ChildAccountSnapshots
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ChildAccountSnapshots(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete snapshot by id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteChildAccountSnapshotsDeleteSnapshotError"/> when the server returns an error response.</exception>
    public Task DeleteChildAccountSnapshotsDeleteSnapshot(DeleteChildAccountSnapshotsDeleteSnapshotRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi("/api/child-account-snapshots/v1/{snapshotId}"),
            [new TemplateParam("snapshotId", request.SnapshotId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteChildAccountSnapshotsDeleteSnapshotError.Response,
            AuthScheme.Any(_auth.PartnerApiKey, _auth.PartnerJwtBearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a list of account cloning statuses
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AccountCloningStatusListResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetChildAccountSnapshotsGetListError"/> when the server returns an error response.</exception>
    public Task<AccountCloningStatusListResponse> GetChildAccountSnapshotsGetList(GetChildAccountSnapshotsGetListRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi("/api/child-account-snapshots/v1/status"),
            [],
            [
                new Param("status", request.Status),
                new Param("page", request.Page),
                new Param("per_page", request.PerPage),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AccountCloningStatusListResponse>(),
            GetChildAccountSnapshotsGetListError.Response,
            AuthScheme.Any(_auth.PartnerApiKey, _auth.PartnerJwtBearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a list of snapshots
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Am2GetSnapshotsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetChildAccountSnapshotsListSnapshotByResellerError"/> when the server returns an error response.</exception>
    public Task<Am2GetSnapshotsResponse> GetChildAccountSnapshotsListSnapshotByReseller(GetChildAccountSnapshotsListSnapshotByResellerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi("/api/child-account-snapshots/v1/"),
            [],
            [
                new Param("next_cursor", request.NextCursor),
                new Param("limit", request.Limit),
                new Param("name", request.Name),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Am2GetSnapshotsResponse>(),
            GetChildAccountSnapshotsListSnapshotByResellerError.Response,
            AuthScheme.Any(_auth.PartnerApiKey, _auth.PartnerJwtBearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new snapshot
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostChildAccountSnapshotsCreateSnapshotError"/> when the server returns an error response.</exception>
    public Task PostChildAccountSnapshotsCreateSnapshot(PostChildAccountSnapshotsCreateSnapshotRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi("/api/child-account-snapshots/v1/"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            VoidResponse.Instance,
            PostChildAccountSnapshotsCreateSnapshotError.Response,
            AuthScheme.Any(_auth.PartnerApiKey, _auth.PartnerJwtBearerAuth),
            requestOptions,
            cancellationToken);
}
