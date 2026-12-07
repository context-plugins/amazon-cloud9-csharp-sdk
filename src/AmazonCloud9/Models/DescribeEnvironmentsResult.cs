using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloud9.Core.Extensions;
using AmazonCloud9.Core.Models;

namespace AmazonCloud9.Models;

public record DescribeEnvironmentsResult
{
    /// <summary>
    /// Information about the environments that are returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environments")]
    public IReadOnlyList<EnvironmentModel>? Environments { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeEnvironmentsResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Environments.ValueEquals(other.Environments)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Environments);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
