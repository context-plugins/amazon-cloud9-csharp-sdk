using System;
using System.Text.Json.Serialization;
using AmazonCloud9.Core.Models;

namespace AmazonCloud9.Models;

public record ListTagsForResourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Cloud9 development environment to get the tags for.
    /// </summary>
    [JsonPropertyName("ResourceARN")]
    public required string ResourceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
