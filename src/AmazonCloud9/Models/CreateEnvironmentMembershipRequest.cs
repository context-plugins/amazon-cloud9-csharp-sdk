using System;
using System.Text.Json.Serialization;
using AmazonCloud9.Core.Models;
using AmazonCloud9.Models.Enums;

namespace AmazonCloud9.Models;

public record CreateEnvironmentMembershipRequest
{
    /// <summary>
    /// The ID of the environment that contains the environment member you want to add.
    /// </summary>
    [JsonPropertyName("environmentId")]
    public required string EnvironmentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the environment member you want to add.
    /// </summary>
    [JsonPropertyName("userArn")]
    public required string UserArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of environment member permissions you want to associate with this environment member. Available values include: read-only: Has read-only access to the environment. read-write: Has read-write access to the environment.
    /// </summary>
    [JsonPropertyName("permissions")]
    public required Permissions Permissions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
