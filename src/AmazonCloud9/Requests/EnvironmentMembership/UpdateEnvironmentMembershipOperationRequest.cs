using AmazonCloud9.Models.Enums;

namespace AmazonCloud9.Requests.EnvironmentMembership;

/// <summary>
/// The inputs of the UpdateEnvironmentMembership operation.
/// </summary>
public sealed record UpdateEnvironmentMembershipOperationRequest
{
    public required XAmzTargetUpdateEnvironmentMembership XAmzTarget { get; init; }
}
