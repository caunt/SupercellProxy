using System.Collections.Immutable;

using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Avatars;

/// <summary>
/// The settings block that closes the avatar's progression section: a numbered list of switches, each with a value. Which entry
/// controls what is not identified; the block is decoded so it can be re-encoded exactly.
/// </summary>
/// <param name="AgeAssurance">Revision number of the block's layout (0 in captures).</param>
/// <param name="Permissions">The switches in native order.</param>
/// <param name="IsYoungPlayer">Flag that ends the block; its meaning is not identified.</param>
public sealed record AvatarSettings(int AgeAssurance, ImmutableArray<AvatarSetting> Permissions, bool IsYoungPlayer) : ICodecProvider<AvatarSettings>
{
    /// <inheritdoc />
    public static ICodec<AvatarSettings> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static settings => settings.AgeAssurance,
        Codecs.Array(AvatarSetting.Codec, CollectionCount.Bounded),
        static settings => settings.Permissions,
        Codecs.Boolean,
        static settings => settings.IsYoungPlayer,
        static (ageAssurance, permissions, isYoungPlayer) => new AvatarSettings(ageAssurance, permissions, isYoungPlayer));
}
