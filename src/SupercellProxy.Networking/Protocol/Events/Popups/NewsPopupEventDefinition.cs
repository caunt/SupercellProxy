using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Popups;

/// <summary>The news pop-up a live event of type 23 shows when the game starts.</summary>
public sealed record NewsPopupEventDefinition
{
    /// <summary>The live event type of a news pop-up.</summary>
    public const int EventType = 23;

    /// <summary>Gets or sets the pop-up's background image.</summary>
    /// <value>The <c>background</c> asset; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("background")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public EventAssetDefinition? Background { get; init; }

    /// <summary>Gets or sets the address the pop-up's button opens.</summary>
    /// <value>The <c>buttonLink</c> web address; <see langword="null"/> when the button opens no page.</value>
    [JsonPropertyName("buttonLink")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ButtonLink { get; init; }

    /// <summary>Gets or sets the button's text.</summary>
    /// <value>The <c>buttonText</c> text; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("buttonText")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ButtonText { get; init; }

    /// <summary>Gets or sets the in-game screen the button opens.</summary>
    /// <value>The <c>deepLink</c>, such as <c>OpenEventBoard</c>; <see langword="null"/> when the button opens no screen.</value>
    [JsonPropertyName("deepLink")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DeepLink { get; init; }

    /// <summary>Gets or sets the pop-up's main text.</summary>
    /// <value>The <c>mainText</c> text; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("mainText")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? MainText { get; init; }

    /// <summary>Gets or sets the pop-up's layout.</summary>
    /// <value>The <c>newsLayout</c> layout name, such as <c>Layout 1: Title + Main Text</c>; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("newsLayout")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Layout { get; init; }

    /// <summary>Gets or sets whether the pop-up is shown at every start rather than once.</summary>
    /// <value>The <c>showOnEachStartup</c> flag; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("showOnEachStartup")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ShowOnEachStartup { get; init; }

    /// <summary>Gets or sets the pop-up's title.</summary>
    /// <value>The <c>title</c> text; <see langword="null"/> when omitted.</value>
    [JsonPropertyName("title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Title { get; init; }
}
