using System.Text.Json.Serialization;

using SupercellProxy.Networking.Json;

namespace SupercellProxy.Networking.Protocol.Visitors.Friendship;

/// <summary>One visitor's entry in the friendship book; unrecognised keys such as <c>fr</c> and <c>seq</c> are retained.</summary>
public sealed record VisitorFriendSnapshot : ExtensibleDocument
{
    /// <summary>Gets or sets the visitor this entry is about.</summary>
    /// <value>The people.csv data id saved as <c>id</c>.</value>
    [JsonPropertyName("id")]
    public int VisitorGlobalId { get; init; }

    /// <summary>Gets or sets when the visitor last came to the farm.</summary>
    /// <value>The time saved as <c>lv</c>.</value>
    [JsonPropertyName("lv")]
    public int LastVisitTime { get; init; }

    /// <summary>Gets or sets the friendship points collected towards the next level.</summary>
    /// <value>The points saved as <c>fp</c>.</value>
    [JsonPropertyName("fp")]
    public int FriendshipPoints { get; init; }

    /// <summary>Gets or sets how far the friendship with the visitor has grown.</summary>
    /// <value>
    /// The level saved as <c>fl</c>, which rises each time the friendship points reach the next level's requirement in people_friendship.csv;
    /// native reads a missing or lower value as 1.
    /// </value>
    [JsonPropertyName("fl")]
    public int FriendshipLevel { get; init; }

    /// <summary>Gets or sets whether the player has seen the visitor's latest friendship level.</summary>
    /// <value>
    /// <see langword="true"/> if the save holds <c>lus</c> set, which native writes once the visitor's friend page was opened after the last level
    /// gained; otherwise, <see langword="false"/>.
    /// </value>
    [JsonPropertyName("lus")]
    public bool LevelUpSeen { get; init; }

    /// <summary>Gets or sets the visitor's People Quest V2 quest, when one is offered.</summary>
    /// <value>The quest saved as <c>quest</c>, or <see langword="null"/> when the visitor has none.</value>
    [JsonPropertyName("quest")]
    public VisitorQuestSnapshot? Quest { get; init; }

    /// <summary>Gets or sets the friend's sequence number.</summary>
    /// <value>The number saved as <c>seq</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("seq")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Sequence { get; init; }
}
