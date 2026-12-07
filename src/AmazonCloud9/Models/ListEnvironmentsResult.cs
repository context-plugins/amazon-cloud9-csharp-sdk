using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloud9.Core.Extensions;
using AmazonCloud9.Core.Models;

namespace AmazonCloud9.Models;

public record ListEnvironmentsResult
{
    /// <summary>
    /// If there are more than 25 items in the list, only the first 25 items are returned, along with a unique string called a next token. To get the next batch of items in the list, call this operation again, adding the next token to the call.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The list of environment identifiers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentIds")]
    public IReadOnlyList<string>? EnvironmentIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListEnvironmentsResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NextToken.ValueEquals(other.NextToken)
            && EnvironmentIds.ValueEquals(other.EnvironmentIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NextToken);
        hash.AddValue(EnvironmentIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
