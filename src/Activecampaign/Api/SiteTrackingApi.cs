using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Activecampaign.Core;
using Activecampaign.Core.Exceptions;
using Activecampaign.Core.Models;
using Activecampaign.Core.Request;
using Activecampaign.Core.Response;
using Activecampaign.Errors;
using Activecampaign.Models;
using Activecampaign.Requests.SiteTrackingApi;

namespace Activecampaign.Api;

public sealed class SiteTrackingApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal SiteTrackingApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// ActiveCampaign Enable/disable
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SiteTrackingResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="EnableDisableSiteTrackingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Enable or disable site tracking
    /// </remarks>
    public Task<SiteTrackingResponse> EnableDisableSiteTracking(EnableDisableSiteTrackingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/siteTracking"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SiteTrackingResponse>(),
            EnableDisableSiteTrackingError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Retrieve Site Tracking Code
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RetrieveSiteTrackingCodeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get site tracking code
    /// </remarks>
    public Task<JsonElement> RetrieveSiteTrackingCode(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/siteTracking/code"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            RetrieveSiteTrackingCodeError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Retrieve Status
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SiteTrackingResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RetrieveSiteTrackingStatusError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get site tracking status (enabled or disabled)
    /// </remarks>
    public Task<SiteTrackingResponse> RetrieveSiteTrackingStatus(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/siteTracking"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SiteTrackingResponse>(),
            RetrieveSiteTrackingStatusError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);
}
