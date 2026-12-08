using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Inventory.Revocations;

/// <summary>One good a revoke notice tells the player was taken back.</summary>
/// <param name="GoodGlobalId">Global id of the goods.</param>
/// <param name="Amount">How many of those goods.</param>
public sealed record RevokedGood(int GoodGlobalId, int Amount) : ICodecProvider<RevokedGood>
{
    /// <inheritdoc />
    public static ICodec<RevokedGood> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static value => value.GoodGlobalId,
        Codecs.VarInt,
        static value => value.Amount,
        static (goodGlobalId, amount) => new RevokedGood(goodGlobalId, amount));
}
