using System.Threading;
using System.Threading.Tasks;
using Activecampaign.Core.Models;

namespace Activecampaign.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
