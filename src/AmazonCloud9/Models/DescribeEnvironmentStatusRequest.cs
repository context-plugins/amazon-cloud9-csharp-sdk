using System;
using System.Text.Json.Serialization;
using AmazonCloud9.Core.Models;

namespace AmazonCloud9.Models;

public record DescribeEnvironmentStatusRequest
{
    /// <summary>
    /// The ID of the environment to get status information about.
    /// </summary>
    [JsonPropertyName("environmentId")]
    public required string EnvironmentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
