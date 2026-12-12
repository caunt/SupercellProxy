using System.Collections.Immutable;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.FarmPass.Rewards;

namespace SupercellProxy.Networking.Protocol.FarmPass;

/// <summary>Saved state of the season the player joined: its levels, the points earned, and the passes bought.</summary>
public sealed record FarmPassSeasonSnapshot
{
    /// <summary>Gets or sets the global id of the season's baby pet table entry.</summary>
    /// <value>A row of the baby pets table, the one the event's <c>farmPassBabyPet</c> name refers to.</value>
    [JsonPropertyName("babyPetData")]
    public int BabyPetData { get; init; }

    /// <summary>Gets or sets the id of the live event the season belongs to.</summary>
    /// <value>The Farm Pass live event id, saved as <c>chronosEventId</c>.</value>
    [JsonPropertyName("chronosEventId")]
    public int ChronosEventId { get; init; }

    /// <summary>Gets or sets the season point marks copied from the event, which split the season into stages.</summary>
    /// <value>Rising season-point totals, one per stage boundary; empty by default.</value>
    [JsonPropertyName("farmPassThresholds")]
    public ImmutableArray<int> FarmPassThresholds { get; init; } = [];

    /// <summary>Gets or sets the season points the player earned so far.</summary>
    /// <value>A running season-point total, saved as <c>farmPoints</c>.</value>
    [JsonPropertyName("farmPoints")]
    public int FarmPoints { get; init; }

    /// <summary>Gets or sets the season's levels in order.</summary>
    /// <value>One saved level per reward tier of the event, first level at index 0; level claim commands address levels by this index.</value>
    [JsonPropertyName("levels")]
    public ImmutableArray<FarmPassLevelSnapshot> Levels { get; init; } = [];

    /// <summary>Gets or sets the looping rewards claimed so far.</summary>
    /// <value>The count saved as <c>LoopingRewardsClaimed</c>; a claim is refused once it reaches <see cref="LoopingRewardsEarned"/>.</value>
    [JsonPropertyName("LoopingRewardsClaimed")]
    public int LoopingRewardsClaimed { get; init; }

    /// <summary>Gets or sets the looping rewards earned with points past the last level.</summary>
    /// <value>The count saved as <c>LoopingRewardsEarned</c>; each one takes the next of the event's looping point requirements.</value>
    [JsonPropertyName("LoopingRewardsEarned")]
    public int LoopingRewardsEarned { get; init; }

    /// <summary>Gets or sets the season points the next looping reward is counted from.</summary>
    /// <value>The points saved as <c>LoopingRewardStartPoints</c>: the season total plus every requirement already met.</value>
    [JsonPropertyName("LoopingRewardStartPoints")]
    public int LoopingRewardStartPoints { get; init; }

    /// <summary>Gets or sets the looping rewards the next pick skips.</summary>
    /// <value>Names of farm_pass_loop_rewards rows saved as <c>LoopingRewardKnockoutNames</c>; the list empties once it would leave nothing
    /// to pick. Empty when the save omits it.</value>
    [JsonPropertyName("LoopingRewardKnockoutNames")]
    public ImmutableArray<string> LoopingRewardKnockoutNames { get; init; } = [];

    /// <summary>Gets or sets the looping rewards claimed this season, one entry per row.</summary>
    /// <value>Names of farm_pass_loop_rewards rows saved as <c>LoopingRewardSeasonClaimNames</c>, in the order of
    /// <see cref="LoopingRewardSeasonClaimCounts"/>; empty when the save omits it.</value>
    [JsonPropertyName("LoopingRewardSeasonClaimNames")]
    public ImmutableArray<string> LoopingRewardSeasonClaimNames { get; init; } = [];

    /// <summary>Gets or sets how often each row of <see cref="LoopingRewardSeasonClaimNames"/> was claimed this season.</summary>
    /// <value>Counts saved as <c>LoopingRewardSeasonClaimCounts</c>; a row stops being picked once its count reaches its SeasonMax. Empty when
    /// the save omits it.</value>
    [JsonPropertyName("LoopingRewardSeasonClaimCounts")]
    public ImmutableArray<int> LoopingRewardSeasonClaimCounts { get; init; } = [];

    /// <summary>Gets or sets how many pass tiers the player bought: the premium pass is the first tier (native load 0x10041ef8c sets tier k when the count exceeds k).</summary>
    /// <value>0 for a player who bought no pass; native saves the index of the last bought tier plus one.</value>
    [JsonPropertyName("purchasedTiers")]
    public int PurchasedTiers { get; init; }

    /// <summary>Gets or sets the global id of the season's Farm Pass road table entry.</summary>
    /// <value>A row of the Farm Pass road table, the one the event's <c>farmPassRoad</c> name refers to.</value>
    [JsonPropertyName("roadData")]
    public int RoadData { get; init; }

    /// <summary>Gets or sets the season points at the last time the player looked at the pass.</summary>
    /// <value>A copy of <see cref="FarmPoints"/> taken when the points are marked seen; the difference to the current total is what the player has not seen yet.</value>
    [JsonPropertyName("seenPoints")]
    public int SeenPoints { get; init; }

    /// <summary>Gets or sets whether the tier containing the last seen points was purchased.</summary>
    /// <value><see langword="true"/> if the stage holding <see cref="SeenPoints"/> was bought when the points were last marked seen; otherwise, <see langword="false"/>.</value>
    [JsonPropertyName("seenPurchased")]
    public bool SeenPurchased { get; init; }

    /// <summary>Gets or sets the decorations along the season's pass road.</summary>
    /// <value>Decoration data ids in road order, saved as <c>roadDecorations</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("roadDecorations")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<int>? RoadDecorations { get; init; }

    /// <summary>Gets or sets the chest of rewards the season left unclaimed.</summary>
    /// <value>The chest saved as <c>chest</c>; native saves it only when it holds something, so <see langword="null"/> otherwise.</value>
    [JsonPropertyName("chest")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FarmPassLeftoverChestSnapshot? LeftoverChest { get; init; }

    /// <summary>Gets or sets a value indicating whether the season's pass membership was taken back.</summary>
    /// <value><see langword="true"/> when revoked, saved as <c>MembershipRevoked</c>; native saves it only when set, so <see langword="null"/> means not revoked.</value>
    [JsonPropertyName("MembershipRevoked")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? MembershipRevoked { get; init; }

    /// <summary>Gets or sets when the player was last reminded about the Farm Pass.</summary>
    /// <value>Seconds saved as <c>lastFarmPassReminderTime</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("lastFarmPassReminderTime")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? LastReminderTime { get; init; }

    /// <summary>Gets or sets a value indicating whether the pass was bought, in older saves.</summary>
    /// <value><see langword="true"/> when bought, saved as <c>purchased</c>; native still reads it but saves <see cref="PurchasedTiers"/> instead, so <see langword="null"/> in newer saves.</value>
    [JsonPropertyName("purchased")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Purchased { get; init; }
}
