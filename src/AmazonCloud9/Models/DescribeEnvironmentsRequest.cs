using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloud9.Core.Extensions;
using AmazonCloud9.Core.Models;

namespace AmazonCloud9.Models;

public record DescribeEnvironmentsRequest
{
    /// <summary>
    /// The IDs of individual environments to get information about.
    /// </summary>
    [JsonPropertyName("environmentIds")]
    public required IReadOnlyList<string> EnvironmentIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeEnvironmentsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EnvironmentIds.ValueEquals(other.EnvironmentIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EnvironmentIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
