using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Activecampaign.Core;
using Activecampaign.Core.Exceptions;
using Activecampaign.Core.Request;
using Activecampaign.Core.Response;
using Activecampaign.Errors;
using Activecampaign.Models;

namespace Activecampaign.Api;

/// <summary>
/// Storage quota information for the partner.
/// </summary>
public sealed class Files
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Files(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get storage quota status
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="QuotaStatusResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetFilesQuotaStatusError"/> when the server returns an error response.</exception>
    public Task<QuotaStatusResponse> GetFilesQuotaStatus(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi("/api/files/v1/quota"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<QuotaStatusResponse>(),
            GetFilesQuotaStatusError.Response,
            _auth.PartnerJwtBearerAuth,
            requestOptions,
            cancellationToken);
}
