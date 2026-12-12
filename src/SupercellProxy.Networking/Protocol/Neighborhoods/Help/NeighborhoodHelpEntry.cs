using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Neighborhoods.Help;

/// <summary>One helper in a farm's neighbourhood help entries.</summary>
/// <param name="HelpKind">Number sent before the helper; no client code is left to read it.</param>
/// <param name="AvatarId">Account of the helper.</param>
/// <param name="HelpCount">How many times the helper helped.</param>
public sealed record NeighborhoodHelpEntry(int HelpKind, LongId AvatarId, int HelpCount) : ICodecProvider<NeighborhoodHelpEntry>
{
    /// <inheritdoc />
    public static ICodec<NeighborhoodHelpEntry> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static value => value.HelpKind,
        Codecs.LongId,
        static value => value.AvatarId,
        Codecs.VarInt,
        static value => value.HelpCount,
        static (@value, avatarId, amount) => new NeighborhoodHelpEntry(value, avatarId, amount));
}
