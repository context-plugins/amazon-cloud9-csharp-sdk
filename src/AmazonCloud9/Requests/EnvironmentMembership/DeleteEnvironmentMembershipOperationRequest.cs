using AmazonCloud9.Models.Enums;

namespace AmazonCloud9.Requests.EnvironmentMembership;

/// <summary>
/// The inputs of the DeleteEnvironmentMembership operation.
/// </summary>
public sealed record DeleteEnvironmentMembershipOperationRequest
{
    public required XAmzTargetDeleteEnvironmentMembership XAmzTarget { get; init; }
}
