using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Visitors.Quests;

/// <summary>How often one reward has been handed out by visitors' quests, and how much of it.</summary>
public sealed record PeopleQuestRewardUseSnapshot
{
    /// <summary>Gets or sets which reward this entry counts.</summary>
    /// <value>The data id of the reward's row, saved as <c>ID</c>.</value>
    [JsonPropertyName("ID")]
    public int RewardGlobalId { get; init; }

    /// <summary>Gets or sets how many quests have paid the reward.</summary>
    /// <value>The count saved as <c>Count</c>.</value>
    [JsonPropertyName("Count")]
    public int Count { get; init; }

    /// <summary>Gets or sets how much of the reward the quests have paid in total.</summary>
    /// <value>The amount saved as <c>Amount</c>.</value>
    [JsonPropertyName("Amount")]
    public int Amount { get; init; }
}
