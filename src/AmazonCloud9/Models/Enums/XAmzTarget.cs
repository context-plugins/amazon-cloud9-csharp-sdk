using System;
using System.Text.Json.Serialization;
using AmazonCloud9.Core.Enum;

namespace AmazonCloud9.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget AwsCloud9WorkspaceManagementServiceCreateEnvironmentMembership = new(
        "AWSCloud9WorkspaceManagementService.CreateEnvironmentMembership");

    public TResult Match<TResult>(Func<TResult> onAwsCloud9WorkspaceManagementServiceCreateEnvironmentMembership,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCloud9WorkspaceManagementServiceCreateEnvironmentMembership => onAwsCloud9WorkspaceManagementServiceCreateEnvironmentMembership(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCloud9WorkspaceManagementServiceCreateEnvironmentMembership, Action<string> otherwise)
    {
        if (this ==
            AwsCloud9WorkspaceManagementServiceCreateEnvironmentMembership) onAwsCloud9WorkspaceManagementServiceCreateEnvironmentMembership();
        else otherwise(Value);
    }
}
