using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.GameObjects;

public sealed partial record GameObjectSnapshot
{
    /// <summary>Gets or sets the live event that sent the gift.</summary>
    /// <value>The event's id, saved as <c>ChronosEventId</c>; -1 when no event sent it, <see langword="null"/> for objects other than a gift.</value>
    [JsonPropertyName("ChronosEventId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? GiftEventId { get; init; }

    /// <summary>Gets or sets the variant of the live event that sent the gift.</summary>
    /// <value>The variant's id, saved as <c>ChronosVariantId</c>; -1 when no event sent it, <see langword="null"/> for objects other than a gift.</value>
    [JsonPropertyName("ChronosVariantId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? GiftEventVariantId { get; init; }

    /// <summary>Gets or sets the localization key of the gift letter's subject.</summary>
    /// <value>The key saved as <c>SubjectTID</c>; <see langword="null"/> when the letter has none.</value>
    [JsonPropertyName("SubjectTID")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? GiftSubjectTextKey { get; init; }

    /// <summary>Gets or sets the localization key of the gift letter's body.</summary>
    /// <value>The key saved as <c>BodyTID</c>; <see langword="null"/> when the letter has none.</value>
    [JsonPropertyName("BodyTID")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? GiftBodyTextKey { get; init; }

    /// <summary>Gets or sets the gift letter's subject, written out by the server.</summary>
    /// <value>The subject text saved as <c>CustomSubject</c>; <see langword="null"/> when the letter has none.</value>
    [JsonPropertyName("CustomSubject")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? GiftSubject { get; init; }

    /// <summary>Gets or sets the gift letter's body, written out by the server.</summary>
    /// <value>The body text saved as <c>CustomBody</c>; <see langword="null"/> when the letter has none.</value>
    [JsonPropertyName("CustomBody")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? GiftBody { get; init; }

    /// <summary>Gets or sets the address of the picture the gift letter shows.</summary>
    /// <value>The URL saved as <c>CustomImageUrl</c>; <see langword="null"/> when the letter has none.</value>
    [JsonPropertyName("CustomImageUrl")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Uri? GiftImageUrl { get; init; }

    /// <summary>Gets or sets the address of the picture the gift letter shows on phones.</summary>
    /// <value>The URL saved as <c>CustomMobileImageUrl</c>; <see langword="null"/> when the letter has none.</value>
    [JsonPropertyName("CustomMobileImageUrl")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Uri? GiftMobileImageUrl { get; init; }

    /// <summary>Gets or sets a value indicating whether the gift is a reward from a global event.</summary>
    /// <value><see langword="true"/> for a global event reward, saved as <c>GlobalEventReward</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("GlobalEventReward")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? GlobalEventReward { get; init; }

    /// <summary>Gets or sets a value indicating whether the gift arrives as a mystery package.</summary>
    /// <value><see langword="true"/> when the gift hides its contents until opened, saved as <c>MysteryPackage</c>; <see langword="null"/> when not saved.</value>
    [JsonPropertyName("MysteryPackage")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? MysteryPackage { get; init; }
}
