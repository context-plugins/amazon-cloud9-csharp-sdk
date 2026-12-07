using AmazonCloud9.Models.Enums;

namespace AmazonCloud9.Requests.Environments;

/// <summary>
/// The inputs of the CreateEnvironmentEc2 operation.
/// </summary>
public sealed record CreateEnvironmentEc2OperationRequest
{
    public required XAmzTargetCreateEnvironmentEc2 XAmzTarget { get; init; }
}
