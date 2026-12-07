using System;
using System.Text.Json.Serialization;
using AmazonCloud9.Core.Enum;

namespace AmazonCloud9.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateEnvironment>))]
public sealed class XAmzTargetUpdateEnvironment : OpenStringEnum<XAmzTargetUpdateEnvironment>
{
    private XAmzTargetUpdateEnvironment(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateEnvironment AwsCloud9WorkspaceManagementServiceUpdateEnvironment = new(
        "AWSCloud9WorkspaceManagementService.UpdateEnvironment");

    public TResult Match<TResult>(Func<TResult> onAwsCloud9WorkspaceManagementServiceUpdateEnvironment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCloud9WorkspaceManagementServiceUpdateEnvironment => onAwsCloud9WorkspaceManagementServiceUpdateEnvironment(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCloud9WorkspaceManagementServiceUpdateEnvironment, Action<string> otherwise)
    {
        if (this ==
            AwsCloud9WorkspaceManagementServiceUpdateEnvironment) onAwsCloud9WorkspaceManagementServiceUpdateEnvironment();
        else otherwise(Value);
    }
}
