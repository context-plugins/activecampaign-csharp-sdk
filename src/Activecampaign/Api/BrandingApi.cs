using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Activecampaign.Core;
using Activecampaign.Core.Exceptions;
using Activecampaign.Core.Models;
using Activecampaign.Core.Request;
using Activecampaign.Core.Response;
using Activecampaign.Errors;
using Activecampaign.Models;
using Activecampaign.Requests.BrandingApi;

namespace Activecampaign.Api;

public sealed class BrandingApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal BrandingApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// ActiveCampaign List All Brandings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BrandingsResponseBrandings"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BrandingsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List all existing branding resources
    /// </remarks>
    public Task<BrandingsResponseBrandings> Brandings(BrandingsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/brandings"),
            [],
            [new Param("api_key", request.ApiKey)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BrandingsResponseBrandings>(),
            BrandingsError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Retrieve a Branding
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BrandingsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetBrandingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve an existing branding resource
    /// </remarks>
    public Task<BrandingsResponse> GetBranding(GetBrandingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/brandings/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BrandingsResponse>(),
            GetBrandingError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Update a Branding
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BrandingsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateBrandingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an existing branding resource
    /// </remarks>
    public Task<BrandingsResponse> UpdateBranding(UpdateBrandingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/brandings/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BrandingsResponse>(),
            UpdateBrandingError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);
}
