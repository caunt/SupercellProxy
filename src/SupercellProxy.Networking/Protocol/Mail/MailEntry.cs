using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Mail;

/// <summary>
/// One letter in the player's mailbox: who sent it, its text, and the reward it holds, if any.
/// </summary>
public sealed record MailEntry : ICodecProvider<MailEntry>
{
    internal const int MinimumEncodedSize = 60;

    /// <inheritdoc />
    public static ICodec<MailEntry> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static entry => entry.RewardState,
        Codecs.VarInt,
        static entry => entry.Category,
        Codecs.BigEndianInt64,
        static entry => entry.Id,
        Sender.Codec,
        static entry => new Sender(entry.SenderAvatarName, entry.SenderAvatarIdHigh, entry.SenderAvatarIdLow),
        Recipient.Codec,
        static entry => new Recipient(entry.RecipientAvatarIdHigh, entry.RecipientAvatarIdLow),
        Codecs.VarInt,
        static entry => entry.Unknown7,
        Text.Codec,
        static entry => new Text(entry.Subject, entry.Body),
        Codecs.VarInt,
        static entry => entry.GameObjectId,
        LinkedAccounts.Codec,
        static entry => new LinkedAccounts(entry.FacebookId, entry.GameCenterId),
        UnknownValues.Codec,
        static entry => new UnknownValues(entry.RewardCoins,
            entry.RewardDiamonds,
            entry.RewardVoucher1Count,
            entry.RewardVoucher2Count,
            entry.RewardVoucher3Count,
            entry.RewardVoucher4Count),
        CustomText.Codec,
        static entry => new CustomText(entry.CustomSubject, entry.CustomBody),
        Reward.Codec,
        static entry => new Reward(entry.RewardGlobalId, entry.RewardCount),
        Codecs.OptionalUtf8String,
        static entry => entry.CustomImageAddress,
        Codecs.OptionalUtf8String,
        static entry => entry.CustomMobileImageAddress,
        static (rewardState,
            category,
            id,
            sender,
            recipient,
            unknown7,
            text,
            gameObjectId,
            linkedAccounts,
            unknownValues,
            customText,
            reward,
            customImageAddress,
            customMobileImageAddress) => new MailEntry
            {
                RewardState = rewardState,
                Category = category,
                Id = id,
                SenderAvatarName = sender.SenderAvatarName,
                SenderAvatarIdHigh = sender.SenderAvatarIdHigh,
                SenderAvatarIdLow = sender.SenderAvatarIdLow,
                RecipientAvatarIdHigh = recipient.RecipientAvatarIdHigh,
                RecipientAvatarIdLow = recipient.RecipientAvatarIdLow,
                Unknown7 = unknown7,
                Subject = text.Subject,
                Body = text.Body,
                GameObjectId = gameObjectId,
                FacebookId = linkedAccounts.FacebookId,
                GameCenterId = linkedAccounts.GameCenterId,
                RewardCoins = unknownValues.RewardCoins,
                RewardDiamonds = unknownValues.RewardDiamonds,
                RewardVoucher1Count = unknownValues.RewardVoucher1Count,
                RewardVoucher2Count = unknownValues.RewardVoucher2Count,
                RewardVoucher3Count = unknownValues.RewardVoucher3Count,
                RewardVoucher4Count = unknownValues.RewardVoucher4Count,
                CustomSubject = customText.CustomSubject,
                CustomBody = customText.CustomBody,
                RewardGlobalId = reward.RewardGlobalId,
                RewardCount = reward.RewardCount,
                CustomImageAddress = customImageAddress,
                CustomMobileImageAddress = customMobileImageAddress,
            });

    /// <summary>
    /// Gets or sets the letter's main text as the server wrote it; <see langword="null"/> when the letter uses only its custom text.
    /// </summary>
    /// <value>An optional string sent right after <see cref="Subject"/>, closing the letter's text block.</value>
    public string? Body { get; init; }

    /// <summary>
    /// Gets or sets the letter category.
    /// </summary>
    /// <value>The kind of letter, the second field on the wire; 6 marks the gift letters the postman delivers, and other categories are not modelled.</value>
    public int Category { get; init; }

    /// <summary>
    /// Gets or sets the alternative body text, sent after the six unidentified numbers; <see langword="null"/> when absent.
    /// </summary>
    /// <value>An optional string that follows <see cref="CustomSubject"/> on the wire and comes just before the reward fields.</value>
    public string? CustomBody { get; init; }

    /// <summary>
    /// Gets or sets the title that goes with <see cref="CustomBody"/>; <see langword="null"/> when absent.
    /// </summary>
    /// <value>An optional string sent right after <see cref="RewardVoucher4Count"/>, opening the custom text block.</value>
    public string? CustomSubject { get; init; }

    /// <summary>
    /// Gets or sets the Facebook id linked to the letter's sender; <see langword="null"/> when none.
    /// </summary>
    /// <value>The sender's Facebook account id as text, sent after <see cref="GameObjectId"/>; it is personal data and should not be logged.</value>
    [JsonPropertyName("FacebookId")]
    public string? FacebookId { get; init; }

    /// <summary>
    /// Gets or sets the Game Center id of the sender; <see langword="null"/> when none.
    /// </summary>
    /// <value>The sender's Game Center player id as text, sent after <see cref="FacebookId"/>; it is personal data and should not be logged.</value>
    [JsonPropertyName("GameCenterId")]
    public string? GameCenterId { get; init; }

    /// <summary>
    /// Gets or sets the id used to remove the letter from the avatar's mail list.
    /// </summary>
    /// <value>A 64-bit id sent as a fixed eight-byte integer, unique within the mailbox.</value>
    public long Id { get; init; }

    /// <summary>
    /// Gets or sets the high word of the avatar id the letter was delivered to.
    /// </summary>
    /// <value>The shard word of the recipient's id, sent as a variable-length integer; together with <see cref="RecipientAvatarIdLow"/> it normally names the player who owns the mailbox.</value>
    public int RecipientAvatarIdHigh { get; init; }

    /// <summary>
    /// Gets or sets the low word of the avatar id the letter was delivered to.
    /// </summary>
    /// <value>The row word of the recipient's id, sent right after <see cref="RecipientAvatarIdHigh"/>.</value>
    public int RecipientAvatarIdLow { get; init; }

    /// <summary>
    /// Gets or sets the amount of the mass-gift reward.
    /// </summary>
    /// <value>How many of <see cref="RewardGlobalId"/> the letter grants, sent right after it; 0 when the letter carries no reward.</value>
    public int RewardCount { get; init; }

    /// <summary>
    /// Gets or sets the reward a mass-gift letter grants, such as a puzzle piece or decoration.
    /// </summary>
    /// <value>The global id of the rewarded table row, sent after <see cref="CustomBody"/>; 0 when the letter carries no reward.</value>
    public int RewardGlobalId { get; init; }

    /// <summary>
    /// Gets or sets the letter's collection and reward state.
    /// </summary>
    /// <value>The first field on the wire. For gift letters, 1 waits for the postman to deliver it, 2 is delivered and collectable without a reward, and 3 is delivered with a gift card that collecting grants.</value>
    public int RewardState { get; init; }

    /// <summary>
    /// Gets or sets the high word of the sender avatar id; native letters show this avatar's portrait and name.
    /// </summary>
    /// <value>The shard word of the sender's id, sent as a variable-length integer right after <see cref="SenderAvatarName"/>.</value>
    public int SenderAvatarIdHigh { get; init; }

    /// <summary>
    /// Gets or sets the low word of the sender avatar id.
    /// </summary>
    /// <value>The row word of the sender's id, sent right after <see cref="SenderAvatarIdHigh"/>.</value>
    public int SenderAvatarIdLow { get; init; }

    /// <summary>
    /// Gets or sets the display name of the sender, shown on the letter.
    /// </summary>
    /// <value>An optional string that starts the sender block, after <see cref="Id"/>; <see langword="null"/> when the server sends none.</value>
    public string? SenderAvatarName { get; init; }

    /// <summary>
    /// Gets or sets the letter's title as the server wrote it.
    /// </summary>
    /// <value>An optional string sent after <see cref="Unknown7"/>, opening the letter's text block; <see langword="null"/> when absent.</value>
    public string? Subject { get; init; }

    /// <summary>Gets or sets the diamonds the gift letter grants; checked before any other reward.</summary>
    /// <value>A variable-length integer read right after <see cref="RewardCoins"/>, kept so the letter re-encodes unchanged.</value>
    public int RewardDiamonds { get; init; }

    /// <summary>Gets or sets how many first-tier vouchers the gift letter grants.</summary>
    /// <value>A variable-length integer read right after <see cref="RewardDiamonds"/>, kept as received.</value>
    public int RewardVoucher1Count { get; init; }

    /// <summary>Gets or sets how many second-tier vouchers the gift letter grants.</summary>
    /// <value>A variable-length integer read right after <see cref="RewardVoucher1Count"/>, kept as received.</value>
    public int RewardVoucher2Count { get; init; }

    /// <summary>Gets or sets how many third-tier vouchers the gift letter grants.</summary>
    /// <value>A variable-length integer read right after <see cref="RewardVoucher2Count"/>, kept as received.</value>
    public int RewardVoucher3Count { get; init; }

    /// <summary>Gets or sets how many fourth-tier vouchers the gift letter grants.</summary>
    /// <value>A variable-length integer read right after <see cref="RewardVoucher3Count"/> and just before <see cref="CustomSubject"/>, kept as received.</value>
    public int RewardVoucher4Count { get; init; }

    /// <summary>
    /// Gets or sets the number sent between the recipient and the letter's text; its meaning is not identified.
    /// </summary>
    /// <value>A variable-length integer read after <see cref="RecipientAvatarIdLow"/>, kept so the letter re-encodes unchanged.</value>
    public int Unknown7 { get; init; }

    /// <summary>Gets or sets the game object the letter is about, such as the building of a helper letter. The client removes the letter when that object's letter is handled.</summary>
    /// <value>A variable-length integer read after <see cref="Body"/> and before <see cref="FacebookId"/>, kept as received.</value>
    public int GameObjectId { get; init; }

    /// <summary>Gets or sets the coins the gift letter grants.</summary>
    /// <value>A variable-length integer read right after <see cref="GameCenterId"/>, kept as received.</value>
    public int RewardCoins { get; init; }

    /// <summary>Gets or sets the address of the picture a gift letter shows.</summary>
    /// <value>An optional string read after <see cref="RewardCount"/>, kept so the letter re-encodes unchanged; <see langword="null"/> when absent.</value>
    public string? CustomImageAddress { get; init; }

    /// <summary>Gets or sets the address of the picture a gift letter shows on phones.</summary>
    /// <value>An optional string, the last field of the letter, read after <see cref="CustomImageAddress"/>; <see langword="null"/> when absent.</value>
    public string? CustomMobileImageAddress { get; init; }

    // The custom subject and body.
    private readonly record struct CustomText(string? CustomSubject, string? CustomBody)
    {
        public static ICodec<CustomText> Codec { get; } = Codecs.Composite(Codecs.OptionalUtf8String,
            static segment => segment.CustomSubject,
            Codecs.OptionalUtf8String,
            static segment => segment.CustomBody,
            static (customSubject, customBody) => new CustomText(customSubject, customBody));
    }

    // The sender linked account ids.
    private readonly record struct LinkedAccounts(string? FacebookId, string? GameCenterId)
    {
        public static ICodec<LinkedAccounts> Codec { get; } = Codecs.Composite(Codecs.OptionalUtf8String,
            static segment => segment.FacebookId,
            Codecs.OptionalUtf8String,
            static segment => segment.GameCenterId,
            static (facebookId, gameCenterId) => new LinkedAccounts(facebookId, gameCenterId));
    }

    // The recipient avatar id.
    private readonly record struct Recipient(int RecipientAvatarIdHigh, int RecipientAvatarIdLow)
    {
        public static ICodec<Recipient> Codec { get; } = Codecs.Composite(Codecs.VarInt,
            static segment => segment.RecipientAvatarIdHigh,
            Codecs.VarInt,
            static segment => segment.RecipientAvatarIdLow,
            static (recipientAvatarIdHigh, recipientAvatarIdLow) => new Recipient(recipientAvatarIdHigh, recipientAvatarIdLow));
    }

    // The attached reward.
    private readonly record struct Reward(int RewardGlobalId, int RewardCount)
    {
        public static ICodec<Reward> Codec { get; } = Codecs.Composite(Codecs.VarInt,
            static segment => segment.RewardGlobalId,
            Codecs.VarInt,
            static segment => segment.RewardCount,
            static (rewardGlobalId, rewardCount) => new Reward(rewardGlobalId, rewardCount));
    }

    // The sender name and avatar id.
    private readonly record struct Sender(string? SenderAvatarName, int SenderAvatarIdHigh, int SenderAvatarIdLow)
    {
        public static ICodec<Sender> Codec { get; } = Codecs.Composite(Codecs.OptionalUtf8String,
            static segment => segment.SenderAvatarName,
            Codecs.VarInt,
            static segment => segment.SenderAvatarIdHigh,
            Codecs.VarInt,
            static segment => segment.SenderAvatarIdLow,
            static (senderAvatarName, senderAvatarIdHigh, senderAvatarIdLow) => new Sender(senderAvatarName,
                senderAvatarIdHigh,
                senderAvatarIdLow));
    }

    // The letter subject and body.
    private readonly record struct Text(string? Subject, string? Body)
    {
        public static ICodec<Text> Codec { get; } = Codecs.Composite(Codecs.OptionalUtf8String,
            static segment => segment.Subject,
            Codecs.OptionalUtf8String,
            static segment => segment.Body,
            static (subject, body) => new Text(subject, body));
    }

    // The six unnamed values native reads after the linked ids.
    private readonly record struct UnknownValues(int RewardCoins,
        int RewardDiamonds,
        int RewardVoucher1Count,
        int RewardVoucher2Count,
        int RewardVoucher3Count,
        int RewardVoucher4Count)
    {
        public static ICodec<UnknownValues> Codec { get; } = Codecs.Composite(Codecs.VarInt,
            static segment => segment.RewardCoins,
            Codecs.VarInt,
            static segment => segment.RewardDiamonds,
            Codecs.VarInt,
            static segment => segment.RewardVoucher1Count,
            Codecs.VarInt,
            static segment => segment.RewardVoucher2Count,
            Codecs.VarInt,
            static segment => segment.RewardVoucher3Count,
            Codecs.VarInt,
            static segment => segment.RewardVoucher4Count,
            static (rewardCoins, rewardDiamonds, rewardVoucher1Count, rewardVoucher2Count, rewardVoucher3Count, rewardVoucher4Count) => new UnknownValues(rewardCoins,
                rewardDiamonds,
                rewardVoucher1Count,
                rewardVoucher2Count,
                rewardVoucher3Count,
                rewardVoucher4Count));
    }
}
