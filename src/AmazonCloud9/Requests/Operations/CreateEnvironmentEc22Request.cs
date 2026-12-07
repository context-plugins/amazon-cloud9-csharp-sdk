using AmazonCloud9.Models.Enums;

namespace AmazonCloud9.Requests.Operations;

/// <summary>
/// The inputs of the CreateEnvironmentEc22 operation.
/// </summary>
public sealed record CreateEnvironmentEc22Request
{
    public required XAmzTargetCreateEnvironmentEc2 XAmzTarget { get; init; }
}
