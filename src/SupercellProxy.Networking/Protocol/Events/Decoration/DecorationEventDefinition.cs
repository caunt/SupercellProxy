using System.Collections.Immutable;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.Events.Decoration.Challenges;
using SupercellProxy.Networking.Protocol.Events.Decoration.Settings;

namespace SupercellProxy.Networking.Protocol.Events.Decoration;

/// <summary>Represents the decoded DecorationEventDefinition JSON contract.</summary>
public sealed record DecorationEventDefinition
{
    /// <summary>Gets or sets the length of the phase in which players build and submit their designs; <see langword="null"/> when the event defines none.</summary>
    /// <value>Seconds from the event's start time until the decoration phase ends and voting begins.</value>
    [JsonPropertyName("decorationPhaseDuration")]
    public int? DecorationPhaseDuration { get; init; }

    /// <summary>Gets or sets the number of votes in one voting batch.</summary>
    /// <value>The vote quota of one batch, read from <c>voteBatchSize</c>, or <see langword="null"/> when the definition omits it.</value>
    [JsonPropertyName("voteBatchSize")]
    public int? VoteBatchSize { get; init; }

    /// <summary>Gets or sets the diamond price of skipping a whole voting cooldown.</summary>
    /// <value>The price saved as <c>skipCoolDownFullPrice</c>; a refill pays its share for the time left, or <see langword="null"/> when omitted.</value>
    [JsonPropertyName("skipCoolDownFullPrice")]
    public int? SkipCooldownFullPrice { get; init; }

    /// <summary>Gets or sets the cooldown in seconds after exhausting a voting batch.</summary>
    /// <value>A duration in seconds (saved as <c>votingCoolDown</c>), or <see langword="null"/> when omitted.</value>
    [JsonPropertyName("votingCoolDown")]
    public int? VotingCooldownSeconds { get; init; }

    /// <summary>Gets or sets the challenges a design must complete before it can be submitted.</summary>
    /// <value>The challenges saved as <c>requiredChallenges</c>; empty when omitted.</value>
    [JsonPropertyName("requiredChallenges")]
    public ImmutableArray<DecorationChallengeSnapshot> RequiredChallenges { get; init; } = [];

    /// <summary>Gets or sets the optional challenge chains as flat rows.</summary>
    /// <value>The rows saved as <c>optionalChallengesTable</c>: a row with a challenge type starts a chain, a row without one adds a step;
    /// empty when omitted.</value>
    [JsonPropertyName("optionalChallengesTable")]
    public ImmutableArray<DecorationChallengeSnapshot> OptionalChallengesTable { get; init; } = [];

    /// <summary>Gets or sets the optional challenge chains in the older nested form.</summary>
    /// <value>The chains saved as <c>optionalChallenges</c>; empty when omitted. An event never sets both forms.</value>
    [JsonPropertyName("optionalChallenges")]
    public ImmutableArray<DecorationChallengeChainSnapshot> OptionalChallenges { get; init; } = [];

    /// <summary>Gets or sets the diamonds a second submission of a design costs.</summary>
    /// <value>The price saved as <c>resubmitDiamondPrice</c>, or <see langword="null"/> when omitted.</value>
    [JsonPropertyName("resubmitDiamondPrice")]
    public int? ResubmitDiamondPrice { get; init; }

    /// <summary>Gets or sets how many designs a player can report.</summary>
    /// <value>The count saved as <c>maxReportsPerPlayer</c>, or <see langword="null"/> when omitted.</value>
    [JsonPropertyName("maxReportsPerPlayer")]
    public int? ReportLimit { get; init; }

    /// <summary>Gets or sets the width of the area the player decorates.</summary>
    /// <value>The <c>decoratableAreaSizeX</c> in tiles; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("decoratableAreaSizeX")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? DecoratableAreaWidth { get; init; }

    /// <summary>Gets or sets the height of the area the player decorates.</summary>
    /// <value>The <c>decoratableAreaSizeY</c> in tiles; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("decoratableAreaSizeY")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? DecoratableAreaHeight { get; init; }

    /// <summary>Gets or sets the left edge of the area the player decorates.</summary>
    /// <value>The <c>decoratableAreaTopX</c> tile; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("decoratableAreaTopX")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? DecoratableAreaX { get; init; }

    /// <summary>Gets or sets the top edge of the area the player decorates.</summary>
    /// <value>The <c>decoratableAreaTopY</c> tile; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("decoratableAreaTopY")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? DecoratableAreaY { get; init; }

    /// <summary>Gets or sets the canvas the player decorates.</summary>
    /// <value>The <c>decorationCanvas</c> name, such as <c>Canvas2</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("decorationCanvas")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Canvas { get; init; }

    /// <summary>Gets or sets the event's display name.</summary>
    /// <value>The <c>displayName</c> text; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("displayName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DisplayName { get; init; }

    /// <summary>Gets or sets the share of featured designs taken from the first group.</summary>
    /// <value>The <c>featuringGroup1Percentage</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("featuringGroup1Percentage")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? FeaturingGroup1Percentage { get; init; }

    /// <summary>Gets or sets how long a design waits before it can join the first featured group.</summary>
    /// <value>The <c>featuringGroup1PromotionDelay</c> in seconds; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("featuringGroup1PromotionDelay")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? FeaturingGroup1PromotionDelay { get; init; }

    /// <summary>Gets or sets the share of featured designs taken from the second group.</summary>
    /// <value>The <c>featuringGroup2Percentage</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("featuringGroup2Percentage")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? FeaturingGroup2Percentage { get; init; }

    /// <summary>Gets or sets how long a design waits before it can join the second featured group.</summary>
    /// <value>The <c>featuringGroup2PromotionDelay</c> in seconds; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("featuringGroup2PromotionDelay")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? FeaturingGroup2PromotionDelay { get; init; }

    /// <summary>Gets or sets the share of featured designs taken from the third group.</summary>
    /// <value>The <c>featuringGroup3Percentage</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("featuringGroup3Percentage")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? FeaturingGroup3Percentage { get; init; }

    /// <summary>Gets or sets how long a design waits before it can join the third featured group.</summary>
    /// <value>The <c>featuringGroup3PromotionDelay</c> in seconds; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("featuringGroup3PromotionDelay")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? FeaturingGroup3PromotionDelay { get; init; }

    /// <summary>Gets or sets the experience levels that split players into leagues.</summary>
    /// <value>The <c>leagueXpLevelUpperBounds</c>, the highest level of each league; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("leagueXpLevelUpperBounds")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<int>? LeagueLevelUpperBounds { get; init; }

    /// <summary>Gets or sets the steps of the new-likes banner.</summary>
    /// <value>The <c>likeBannerNotifications</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("likeBannerNotifications")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<DecorationEventLikeBannerDefinition>? LikeBanners { get; init; }

    /// <summary>Gets or sets the like counts that send a push notification.</summary>
    /// <value>The <c>likePushNotificationThresholds</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("likePushNotificationThresholds")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<int>? LikePushNotificationThresholds { get; init; }

    /// <summary>Gets or sets the most likes the event adds to a design on its own.</summary>
    /// <value>The <c>maximumFakeLikes</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("maximumFakeLikes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? MaximumFakeLikes { get; init; }

    /// <summary>Gets or sets how often a design must be shown before it can be featured.</summary>
    /// <value>The <c>minimumExposure</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("minimumExposure")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? MinimumExposure { get; init; }

    /// <summary>Gets or sets the fewest likes the event adds to a design on its own.</summary>
    /// <value>The <c>minimumFakeLikes</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("minimumFakeLikes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? MinimumFakeLikes { get; init; }

    /// <summary>Gets or sets the obstacles placed on the canvas.</summary>
    /// <value>The <c>obstacles</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("obstacles")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<DecorationEventObstacleDefinition>? Obstacles { get; init; }

    /// <summary>Gets or sets the share of voting pairs matched at random.</summary>
    /// <value>The <c>randomMatchmakingPercentage</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("randomMatchmakingPercentage")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? RandomMatchmakingPercentage { get; init; }

    /// <summary>Gets or sets the canvas's seasonal theme.</summary>
    /// <value>The <c>seasonalTheme</c>, such as <c>Autumn</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("seasonalTheme")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SeasonalTheme { get; init; }

    /// <summary>Gets or sets the banners that warn before the submission deadline.</summary>
    /// <value>The <c>submissionDeadlineBannerNotifications</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("submissionDeadlineBannerNotifications")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<DecorationEventDeadlineBannerDefinition>? SubmissionDeadlineBanners { get; init; }

    /// <summary>Gets or sets how long before the deadline the final warning shows.</summary>
    /// <value>The <c>submissionFinalWarningDuration</c> in seconds; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("submissionFinalWarningDuration")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? SubmissionFinalWarningSeconds { get; init; }

    /// <summary>Gets or sets the theme's banner image.</summary>
    /// <value>The <c>themeImage</c> asset; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("themeImage")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public EventAssetDefinition? ThemeImage { get; init; }

    /// <summary>Gets or sets the theme's title.</summary>
    /// <value>The <c>themeText</c> text; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("themeText")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ThemeText { get; init; }

    /// <summary>Gets or sets the theme's tooltip.</summary>
    /// <value>The <c>themeTooltip</c> text; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("themeTooltip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ThemeTooltip { get; init; }

    /// <summary>Gets or sets the share of votes on designs from neighbouring leagues.</summary>
    /// <value>The <c>voteOnDesignsFromNeighboringLeaguesPercentage</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("voteOnDesignsFromNeighboringLeaguesPercentage")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? NeighboringLeagueVotePercentage { get; init; }
}
