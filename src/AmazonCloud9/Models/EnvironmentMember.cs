using System;
using System.Text.Json.Serialization;
using AmazonCloud9.Core.Models;
using AmazonCloud9.Models.Enums;

namespace AmazonCloud9.Models;

public record EnvironmentMember
{
    /// <summary>
    /// The type of environment member permissions associated with this environment member. Available values include: owner: Owns the environment. read-only: Has read-only access to the environment. read-write: Has read-write access to the environment.
    /// </summary>
    [JsonPropertyName("permissions")]
    public required PermissionsEnvironmentMember Permissions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The user ID in Identity and Access Management (IAM) of the environment member.
    /// </summary>
    [JsonPropertyName("userId")]
    public required string UserId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the environment member.
    /// </summary>
    [JsonPropertyName("userArn")]
    public required string UserArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the environment for the environment member.
    /// </summary>
    [JsonPropertyName("environmentId")]
    public required string EnvironmentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time, expressed in epoch time format, when the environment member last opened the environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastAccess")]
    public DateTimeOffset? LastAccess { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
