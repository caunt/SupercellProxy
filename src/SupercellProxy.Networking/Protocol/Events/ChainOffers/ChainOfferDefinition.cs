using System.Collections.Immutable;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.Events.ChainOffers.Dialogues;
using SupercellProxy.Networking.Protocol.ShopEvents.Offers;

namespace SupercellProxy.Networking.Protocol.Events.ChainOffers;

/// <summary>Defines an event's sequence of rewards and requirements.</summary>
public sealed record ChainOfferDefinition
{
    /// <summary>The native shop-event type used for chain offers.</summary>
    public const int EventType = 56;

    /// <summary>Gets or sets the timed chapters in native order.</summary>
    /// <value>The chapters that split <see cref="Steps"/> into consecutive timed windows; empty by default.</value>
    public ImmutableArray<ChainOfferChapterDefinition> Chapters { get; init; } = [];

    /// <summary>Gets or sets whether rewards must be claimed in order.</summary>
    /// <value>The claim mode name as the event document writes it; <c>StepByStep</c> by default.</value>
    public string ClaimType { get; init; } = "StepByStep";

    /// <summary>Gets or sets whether tasks progress together or one step at a time.</summary>
    /// <value>The progress mode name as the event document writes it; <c>Single</c> by default.</value>
    public string ProgressType { get; init; } = "Single";

    /// <summary>Gets or sets the steps in native order.</summary>
    /// <value>Each step's requirements, rewards and optional cost; a step's position is the index claim commands and saved progress use. Empty by default.</value>
    public ImmutableArray<ChainOfferStepDefinition> Steps { get; init; } = [];

    /// <summary>Gets or sets the dialogues steps refer to by id.</summary>
    /// <value>The <c>DialogueSequences</c>; <see langword="null"/> when the offer has no dialogue.</value>
    [JsonPropertyName("DialogueSequences")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<ChainOfferDialogueDefinition>? DialogueSequences { get; init; }

    /// <summary>Gets or sets the art of the offer's HUD button.</summary>
    /// <value>The <c>HUDButtonFile</c> asset; <see langword="null"/> when the button uses the default art.</value>
    [JsonPropertyName("HUDButtonFile")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public EventAssetDefinition? HudButtonFile { get; init; }

    /// <summary>Gets or sets the step whose reward the HUD button shows.</summary>
    /// <value>The <c>HUDButtonIconStepNumber</c>, counted from 1; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("HUDButtonIconStepNumber")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? HudButtonIconStepNumber { get; init; }

    /// <summary>Gets or sets the offer's place in the shop.</summary>
    /// <value>The <c>OrderOverride</c> position; <see langword="null"/> when the shop orders the offer itself.</value>
    [JsonPropertyName("OrderOverride")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? ShopOrder { get; init; }

    /// <summary>Gets or sets the shop section the offer is listed in.</summary>
    /// <value>The <c>shopSection</c>, such as <c>Global</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("shopSection")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ShopSection { get; init; }

    /// <summary>Gets or sets whether the offer shows its steps as calendar days.</summary>
    /// <value>The <c>ShowCalendarDaysUI</c> flag; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("ShowCalendarDaysUI")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ShowCalendarDays { get; init; }

    /// <summary>Gets or sets whether the offer has a HUD button.</summary>
    /// <value>The <c>ShowInHUD</c> flag; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("ShowInHUD")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ShowInHud { get; init; }

    /// <summary>Gets or sets whether the offer is listed in the shop.</summary>
    /// <value>The <c>ShowInShop</c> flag; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("ShowInShop")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ShowInShop { get; init; }

    /// <summary>Gets or sets the offer window's skin.</summary>
    /// <value>The <c>SkinFile</c> asset; <see langword="null"/> when the window uses the default skin.</value>
    [JsonPropertyName("SkinFile")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public EventAssetDefinition? SkinFile { get; init; }

    /// <summary>Gets or sets whether and how the offer is also listed in the Supercell Store.</summary>
    /// <value>The <c>SupercellStore</c> object; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("SupercellStore")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public SupercellStoreListingDefinition? SupercellStore { get; init; }

    /// <summary>Gets or sets the text describing the offer's tasks.</summary>
    /// <value>The <c>TaskDescription</c> text; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("TaskDescription")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TaskDescription { get; init; }
}
