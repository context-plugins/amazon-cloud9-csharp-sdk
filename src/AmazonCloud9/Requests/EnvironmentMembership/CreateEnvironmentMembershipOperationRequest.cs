using AmazonCloud9.Models.Enums;

namespace AmazonCloud9.Requests.EnvironmentMembership;

/// <summary>
/// The inputs of the CreateEnvironmentMembership operation.
/// </summary>
public sealed record CreateEnvironmentMembershipOperationRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
