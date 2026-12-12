using System.Collections.Immutable;
using System.Text.Json.Serialization;
namespace SupercellProxy.Networking.Protocol.Events.Chronos;

/// <summary>
/// Represents decoded <c language="csharp">ChronosEventBoardSnapshot</c> home data.
/// </summary>
public sealed record ChronosEventBoardSnapshot
{
    /// <summary>
    /// Gets or sets the events currently on the player's event board, each with its schedule and the player's progress in it.
    /// </summary>
    /// <value>One snapshot per board event in saved order; empty when the board holds no events.</value>
    public ImmutableArray<ChronosEventSnapshot> Events { get; init; } = [];

    /// <summary>Gets or sets the native integer flags indexed by event type; nonzero means liked.</summary>
    /// <value>Element <c>n</c> is 1 when the player liked event type <c>n</c> and 0 otherwise; empty by default.</value>
    [JsonPropertyName("likedEventTypes")]
    public ImmutableArray<int> LikedEventTypes { get; init; } = [];

    /// <summary>Gets or sets the state of the board's random generator, which draws one seed for every event the board starts.</summary>
    /// <value>The generator state saved as <c>RandomSeed</c> (native board +0x78).</value>
    [JsonPropertyName("RandomSeed")]
    public int RandomSeed { get; init; }

    /// <summary>Gets or sets whether the saved generator state is in use.</summary>
    /// <value>The saved <c>RandomSeedFix</c>: above 0 when <see cref="RandomSeed"/> holds the generator; every real save has 1.</value>
    [JsonPropertyName("RandomSeedFix")]
    public int RandomSeedFix { get; init; }

    /// <summary>Gets or sets the notification state of each event board notification.</summary>
    /// <value>One state per notification, saved as <c>notificationStates</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("notificationStates")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<int>? NotificationStates { get; init; }

    /// <summary>Gets or sets the finished events that still wait for their end to be handled.</summary>
    /// <value>Events in the same form as <see cref="Events"/>, saved as <c>PendingFinishedEvents</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("PendingFinishedEvents")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<ChronosEventSnapshot>? PendingFinishedEvents { get; init; }
}
