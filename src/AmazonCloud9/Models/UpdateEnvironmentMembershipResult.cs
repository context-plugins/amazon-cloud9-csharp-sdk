using System.Text.Json.Serialization;
using AmazonCloud9.Core.Models;

namespace AmazonCloud9.Models;

public record UpdateEnvironmentMembershipResult
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("membership")]
    public EnvironmentMember? Membership { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
