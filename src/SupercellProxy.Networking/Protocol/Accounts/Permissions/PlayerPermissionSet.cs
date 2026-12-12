using System.Collections.Immutable;

using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Accounts.Permissions;

/// <summary>A player permission set as LoginOkMessage carries it, the same fields PlayerPermissionsMessage sends without its token.</summary>
/// <param name="AgeAssurance">Age-assurance requirement: 0 when no age check is needed; any other value makes the client run the age gate.</param>
/// <param name="Permissions">One entry per game feature the server can restrict, each with whether it is enabled and its restriction value.</param>
/// <param name="IsYoungPlayer">Whether the player is a minor; the age gate then goes to parental consent.</param>
public sealed record PlayerPermissionSet(int AgeAssurance, ImmutableArray<PlayerPermissionEntry> Permissions, bool IsYoungPlayer) : ICodecProvider<PlayerPermissionSet>
{
    /// <inheritdoc />
    public static ICodec<PlayerPermissionSet> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static value => value.AgeAssurance,
        Codecs.Array(PlayerPermissionEntry.Codec, CollectionCount.Bounded),
        static value => value.Permissions,
        Codecs.Boolean,
        static value => value.IsYoungPlayer,
        static (state, permissions, flag) => new PlayerPermissionSet(state, permissions, flag));
}
