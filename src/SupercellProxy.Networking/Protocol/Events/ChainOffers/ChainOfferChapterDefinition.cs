using System.Collections.Immutable;
using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.Events.ChainOffers.Dialogues;

namespace SupercellProxy.Networking.Protocol.Events.ChainOffers;

/// <summary>Defines the availability window for a chain-offer chapter.</summary>
public sealed record ChainOfferChapterDefinition
{
    /// <summary>Gets or sets the chapter's duration in seconds.</summary>
    /// <value>The length of the chapter's window, which ends at the event start plus <see cref="StartOffset"/> plus this value.</value>
    public int Duration { get; init; }

    /// <summary>Gets or sets the chapter's offset from the event start, in seconds.</summary>
    /// <value>How long after the event's start time the chapter opens; 0 opens it with the event.</value>
    public int StartOffset { get; init; }

    /// <summary>Gets or sets how many of the offer's steps, following the earlier chapters' steps, belong to the chapter.</summary>
    /// <value>A step count; the chapter's first step is the sum of the earlier chapters' counts.</value>
    public int StepCount { get; init; }

    /// <summary>Gets or sets the chapter's description.</summary>
    /// <value>The <c>Description</c> text; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("Description")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Description { get; init; }

    /// <summary>Gets or sets the dialogue played before the chapter starts.</summary>
    /// <value>The <c>DialogueBeforeChapter</c> dialogue; <see langword="null"/> when none is played.</value>
    [JsonPropertyName("DialogueBeforeChapter")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ChainOfferDialogueDefinition? DialogueBeforeChapter { get; init; }

    /// <summary>Gets or sets the steps the chapter highlights.</summary>
    /// <value>The <c>HighlightedStepNumbers</c>, counted from 1; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("HighlightedStepNumbers")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImmutableArray<int>? HighlightedStepNumbers { get; init; }

    /// <summary>Gets or sets the hint shown while the chapter is locked.</summary>
    /// <value>The <c>Hint</c> text; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("Hint")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Hint { get; init; }

    /// <summary>Gets or sets the chapter's title.</summary>
    /// <value>The <c>Title</c> text; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("Title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Title { get; init; }

    /// <summary>Gets or sets the sound played when the chapter opens.</summary>
    /// <value>The <c>TransitionSound</c> sound name; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("TransitionSound")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TransitionSound { get; init; }
}
