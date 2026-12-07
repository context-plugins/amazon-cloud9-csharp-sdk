using System.Threading;
using System.Threading.Tasks;
using AmazonCloud9.Core.Models;

namespace AmazonCloud9.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
