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
using Activecampaign.Requests.CrmSync;

namespace Activecampaign.Api;

/// <summary>
/// Configure CRM synchronization for HQ pipelines.
/// </summary>
public sealed class CrmSync
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CrmSync(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get pipeline CRM sync configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PipelineSyncConfigResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCrmSyncGetPipelineSyncConfigError"/> when the server returns an error response.</exception>
    public Task<PipelineSyncConfigResponse> GetCrmSyncGetPipelineSyncConfig(GetCrmSyncGetPipelineSyncConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi("/api/crm-sync/v1/pipelines/{pipeline_id}/sync"),
            [new TemplateParam("pipeline_id", request.PipelineId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PipelineSyncConfigResponse>(),
            GetCrmSyncGetPipelineSyncConfigError.Response,
            AuthScheme.Any(_auth.PartnerApiKey, _auth.PartnerJwtBearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a list of HQ pipelines with CRM sync status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PipelineListResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCrmSyncListPipelinesError"/> when the server returns an error response.</exception>
    public Task<PipelineListResponse> GetCrmSyncListPipelines(GetCrmSyncListPipelinesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi("/api/crm-sync/v1/pipelines"),
            [],
            [
                new Param("search", request.Search),
                new Param("page", request.Page),
                new Param("limit", request.Limit),
                new Param("sort_by", request.SortBy),
                new Param("sort_direction", request.SortDirection),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PipelineListResponse>(),
            GetCrmSyncListPipelinesError.Response,
            AuthScheme.Any(_auth.PartnerApiKey, _auth.PartnerJwtBearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Upsert pipeline CRM sync configuration (enable/disable and targets)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutCrmSyncPutPipelineSyncConfigError"/> when the server returns an error response.</exception>
    public Task PutCrmSyncPutPipelineSyncConfig(PutCrmSyncPutPipelineSyncConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi("/api/crm-sync/v1/pipelines/{pipeline_id}/sync"),
            [new TemplateParam("pipeline_id", request.PipelineId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            VoidResponse.Instance,
            PutCrmSyncPutPipelineSyncConfigError.Response,
            AuthScheme.Any(_auth.PartnerApiKey, _auth.PartnerJwtBearerAuth),
            requestOptions,
            cancellationToken);
}
