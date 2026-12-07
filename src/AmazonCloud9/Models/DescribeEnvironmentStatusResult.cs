using System;
using System.Text.Json.Serialization;
using AmazonCloud9.Core.Models;
using AmazonCloud9.Models.Enums;

namespace AmazonCloud9.Models;

public record DescribeEnvironmentStatusResult
{
    /// <summary>
    /// The status of the environment. Available values include: connecting: The environment is connecting. creating: The environment is being created. deleting: The environment is being deleted. error: The environment is in an error state. ready: The environment is ready. stopped: The environment is stopped. stopping: The environment is stopping.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAwsCloud9OperationsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Any informational message about the status of the environment.
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
