using System;
using System.Text.Json.Serialization;
using AmazonCloud9.Core.Enum;

namespace AmazonCloud9.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteEnvironmentMembership>))]
public sealed class XAmzTargetDeleteEnvironmentMembership : OpenStringEnum<XAmzTargetDeleteEnvironmentMembership>
{
    private XAmzTargetDeleteEnvironmentMembership(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteEnvironmentMembership AwsCloud9WorkspaceManagementServiceDeleteEnvironmentMembership = new(
        "AWSCloud9WorkspaceManagementService.DeleteEnvironmentMembership");

    public TResult Match<TResult>(Func<TResult> onAwsCloud9WorkspaceManagementServiceDeleteEnvironmentMembership,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCloud9WorkspaceManagementServiceDeleteEnvironmentMembership => onAwsCloud9WorkspaceManagementServiceDeleteEnvironmentMembership(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCloud9WorkspaceManagementServiceDeleteEnvironmentMembership, Action<string> otherwise)
    {
        if (this ==
            AwsCloud9WorkspaceManagementServiceDeleteEnvironmentMembership) onAwsCloud9WorkspaceManagementServiceDeleteEnvironmentMembership();
        else otherwise(Value);
    }
}
