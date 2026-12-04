using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Activecampaign.Core;
using Activecampaign.Core.Authentication;
using Activecampaign.Core.Exceptions;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;
using Activecampaign.Core.Request;
using Activecampaign.Core.Response;
using Activecampaign.Errors;
using Activecampaign.Models;
using Activecampaign.Requests.CrmReporting;

namespace Activecampaign.Api;

/// <summary>
/// Read-only CRM pipeline reporting and metrics.
/// </summary>
public sealed class CrmReporting
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CrmReporting(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List sync-enabled pipelines with deal counts, conversion %, revenue, and top…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PipelinesListResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCrmReportingListPipelinesError"/> when the server returns an error response.</exception>
    public Task<PipelinesListResponse> GetCrmReportingListPipelines(GetCrmReportingListPipelinesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi("/api/crm-reporting/v1/pipelines"),
            [],
            [
                new Param("start_date", request.StartDate.ToDate()),
                new Param("end_date", request.EndDate.ToDate()),
                new Param("timezone", request.Timezone),
                new Param("search", request.Search),
                new Param("page", request.Page),
                new Param("limit", request.Limit),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PipelinesListResponse>(),
            GetCrmReportingListPipelinesError.Response,
            AuthScheme.Any(_auth.PartnerApiKey, _auth.PartnerJwtBearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Aggregate summary metric cards: deal counts, revenue, conversion %, average…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PipelinesSummaryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCrmReportingPipelinesSummaryError"/> when the server returns an error response.</exception>
    public Task<PipelinesSummaryResponse> GetCrmReportingPipelinesSummary(GetCrmReportingPipelinesSummaryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi("/api/crm-reporting/v1/pipelines/summary"),
            [],
            [
                new Param("start_date", request.StartDate.ToDate()),
                new Param("end_date", request.EndDate.ToDate()),
                new Param("timezone", request.Timezone),
                new Param("search", request.Search),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PipelinesSummaryResponse>(),
            GetCrmReportingPipelinesSummaryError.Response,
            AuthScheme.Any(_auth.PartnerApiKey, _auth.PartnerJwtBearerAuth),
            requestOptions,
            cancellationToken);
}
