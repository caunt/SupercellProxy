using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Recipients;

/// <summary>Status of one player the social manager tracks as a recipient; the two numbers are not identified.</summary>
/// <param name="HelpFlags">First number of the entry.</param>
/// <param name="TownVisitorCount">"The second number of the shared friend-status entry. For friend statuses native shows it as the town visitor count; the recipient list never reads it.".</param>
/// <param name="AvatarId">The player the status belongs to.</param>
public sealed record RecipientStatus(int HelpFlags, int TownVisitorCount, LongId AvatarId) : ICodecProvider<RecipientStatus>
{
    /// <inheritdoc />
    public static ICodec<RecipientStatus> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static value => value.HelpFlags,
        Codecs.VarInt,
        static value => value.TownVisitorCount,
        Codecs.LongId,
        static value => value.AvatarId,
        static (helpFlags, townVisitorCount, avatarId) => new RecipientStatus(helpFlags, townVisitorCount, avatarId));
}
