using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Inventory.Revocations;

/// <summary>
/// A notice that the server took goods back from the player (native record 0x10043f218, kept by the avatar's RevokeNotificationManager under
/// Records until the player acknowledges it).
/// </summary>
/// <param name="Goods">The goods taken back, one entry per kind.</param>
/// <param name="DateSeconds">When the goods were taken back, in Unix seconds.</param>
public sealed record RevokeNotice(ReadOnlyMemory<RevokedGood> Goods, int DateSeconds) : ICodecProvider<RevokeNotice>
{
    /// <inheritdoc />
    public static ICodec<RevokeNotice> Codec { get; } = Codecs.Composite(Codecs.Memory(RevokedGood.Codec),
        static value => value.Goods,
        Codecs.VarInt,
        static value => value.DateSeconds,
        static (goods, dateSeconds) => new RevokeNotice(goods, dateSeconds));
}
