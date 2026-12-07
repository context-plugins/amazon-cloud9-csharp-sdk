using System.Net.Http;

namespace AmazonCloud9.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
