using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.GameObjects;

public sealed partial record GameObjectSnapshot
{
    /// <summary>Gets or sets a value indicating whether the object stands on land the player has not expanded into yet.</summary>
    /// <value>
    /// <see langword="true"/> if the object lies in a locked expansion area, saved as <c>ExpansionLocked</c> on the object's avatar-side entry;
    /// otherwise, <see langword="false"/>.
    /// </value>
    [JsonPropertyName("ExpansionLocked")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool ExpansionLocked { get; init; }
}
