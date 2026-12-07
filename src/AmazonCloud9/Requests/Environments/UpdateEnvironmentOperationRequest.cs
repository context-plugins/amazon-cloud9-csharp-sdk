using AmazonCloud9.Models.Enums;

namespace AmazonCloud9.Requests.Environments;

/// <summary>
/// The inputs of the UpdateEnvironment operation.
/// </summary>
public sealed record UpdateEnvironmentOperationRequest
{
    public required XAmzTargetUpdateEnvironment XAmzTarget { get; init; }
}
