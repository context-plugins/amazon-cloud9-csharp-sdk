using System.Net.Http;

namespace AmazonCloud9.Core.Request;

internal sealed class EmptyBody : IRequest
{
    public static EmptyBody Instance { get; } = new();

    private EmptyBody() { }

    public HttpContent? Get() => null;

    public bool CanRetry => true;
}
