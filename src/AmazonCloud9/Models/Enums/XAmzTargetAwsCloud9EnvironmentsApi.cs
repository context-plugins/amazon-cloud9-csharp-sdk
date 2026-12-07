using System;
using System.Text.Json.Serialization;
using AmazonCloud9.Core.Enum;

namespace AmazonCloud9.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsCloud9EnvironmentsApi>))]
public sealed class XAmzTargetAwsCloud9EnvironmentsApi : OpenStringEnum<XAmzTargetAwsCloud9EnvironmentsApi>
{
    private XAmzTargetAwsCloud9EnvironmentsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsCloud9EnvironmentsApi AwsCloud9WorkspaceManagementServiceDeleteEnvironment = new(
        "AWSCloud9WorkspaceManagementService.DeleteEnvironment");

    public TResult Match<TResult>(Func<TResult> onAwsCloud9WorkspaceManagementServiceDeleteEnvironment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCloud9WorkspaceManagementServiceDeleteEnvironment => onAwsCloud9WorkspaceManagementServiceDeleteEnvironment(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCloud9WorkspaceManagementServiceDeleteEnvironment, Action<string> otherwise)
    {
        if (this ==
            AwsCloud9WorkspaceManagementServiceDeleteEnvironment) onAwsCloud9WorkspaceManagementServiceDeleteEnvironment();
        else otherwise(Value);
    }
}
