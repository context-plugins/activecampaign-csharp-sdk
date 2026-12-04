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
/// Supported language and timezone catalogs.
/// </summary>
public sealed class Locales
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Locales(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get supported language and timezone catalogs
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="LocaleCatalogsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLocalesGetCatalogsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the same catalogs ARC uses to validate the language and timezone fields on the child-account PUT endpoint, so dropdowns and write-side validation stay in sync.
    /// </remarks>
    public Task<LocaleCatalogsResponse> GetLocalesGetCatalogs(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi("/api/locales/v1/catalogs"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<LocaleCatalogsResponse>(),
            GetLocalesGetCatalogsError.Response,
            _auth.PartnerJwtBearerAuth,
            requestOptions,
            cancellationToken);
}
