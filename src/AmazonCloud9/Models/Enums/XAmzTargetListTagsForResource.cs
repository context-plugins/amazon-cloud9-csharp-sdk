using System;
using System.Text.Json.Serialization;
using AmazonCloud9.Core.Enum;

namespace AmazonCloud9.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTagsForResource>))]
public sealed class XAmzTargetListTagsForResource : OpenStringEnum<XAmzTargetListTagsForResource>
{
    private XAmzTargetListTagsForResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTagsForResource AwsCloud9WorkspaceManagementServiceListTagsForResource = new(
        "AWSCloud9WorkspaceManagementService.ListTagsForResource");

    public TResult Match<TResult>(Func<TResult> onAwsCloud9WorkspaceManagementServiceListTagsForResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCloud9WorkspaceManagementServiceListTagsForResource => onAwsCloud9WorkspaceManagementServiceListTagsForResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCloud9WorkspaceManagementServiceListTagsForResource, Action<string> otherwise)
    {
        if (this ==
            AwsCloud9WorkspaceManagementServiceListTagsForResource) onAwsCloud9WorkspaceManagementServiceListTagsForResource();
        else otherwise(Value);
    }
}
