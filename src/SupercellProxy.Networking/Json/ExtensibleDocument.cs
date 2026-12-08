using System.Text.Json;
using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Json;

/// <summary>Preserves unrecognized JSON members inside the codec when a schema is only partially decoded.</summary>
public abstract record ExtensibleDocument
{
    /// <summary>Gets the names of retained members whose schemas are not decoded yet.</summary>
    /// <value>A snapshot of the JSON property names that had no matching member when the document was read; empty when every member is known. These members are written back unchanged on serialization.</value>
    [JsonIgnore]
    public IReadOnlyCollection<string> UnknownFields => [.. ExtensionData.Keys];

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement> ExtensionData { get; init; } = new Dictionary<string, JsonElement>(StringComparer.Ordinal);

    /// <summary>Reads a retained member as a boolean, for flags native saves only when they are set.</summary>
    /// <param name="name">The member's JSON property name.</param>
    /// <returns><see langword="true"/> if the member is retained and holds <see langword="true"/>; otherwise, <see langword="false"/>.</returns>
    public bool IsRetainedFlagSet(string name)
    {
        return ExtensionData.TryGetValue(name, out JsonElement element) && element.ValueKind == JsonValueKind.True;
    }

    /// <summary>
    /// Reads a retained member as a 32-bit integer, for save keys native builds from data names, such as the fishing hut's
    /// <c>Fish_1Trophies</c>, which no fixed schema can list.
    /// </summary>
    /// <param name="name">The member's JSON property name.</param>
    /// <param name="value">The member's value when it is retained and holds a 32-bit integer; otherwise 0.</param>
    /// <returns><see langword="true"/> if the member is retained and holds a 32-bit integer; otherwise, <see langword="false"/>.</returns>
    public bool TryGetRetainedInt32(string name, out int value)
    {
        value = 0;

        return ExtensionData.TryGetValue(name, out JsonElement element)
            && element.ValueKind == JsonValueKind.Number
            && element.TryGetInt32(out value);
    }
}
