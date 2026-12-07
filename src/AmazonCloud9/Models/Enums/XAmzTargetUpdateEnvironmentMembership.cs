using System;
using System.Text.Json.Serialization;
using AmazonCloud9.Core.Enum;

namespace AmazonCloud9.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateEnvironmentMembership>))]
public sealed class XAmzTargetUpdateEnvironmentMembership : OpenStringEnum<XAmzTargetUpdateEnvironmentMembership>
{
    private XAmzTargetUpdateEnvironmentMembership(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateEnvironmentMembership AwsCloud9WorkspaceManagementServiceUpdateEnvironmentMembership = new(
        "AWSCloud9WorkspaceManagementService.UpdateEnvironmentMembership");

    public TResult Match<TResult>(Func<TResult> onAwsCloud9WorkspaceManagementServiceUpdateEnvironmentMembership,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCloud9WorkspaceManagementServiceUpdateEnvironmentMembership => onAwsCloud9WorkspaceManagementServiceUpdateEnvironmentMembership(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCloud9WorkspaceManagementServiceUpdateEnvironmentMembership, Action<string> otherwise)
    {
        if (this ==
            AwsCloud9WorkspaceManagementServiceUpdateEnvironmentMembership) onAwsCloud9WorkspaceManagementServiceUpdateEnvironmentMembership();
        else otherwise(Value);
    }
}
