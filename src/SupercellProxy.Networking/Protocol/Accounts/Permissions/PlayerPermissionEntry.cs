using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Accounts.Permissions;

/// <summary>A player feature permission and its accompanying native restriction value.</summary>
/// <param name="IsAvailable">Whether the feature is available to the player.</param>
/// <param name="Requirement">What the player must do before the feature becomes available; 0 when nothing is needed.</param>
public sealed record PlayerPermissionEntry(bool IsAvailable, int Requirement) : ICodecProvider<PlayerPermissionEntry>
{
    /// <inheritdoc />
    public static ICodec<PlayerPermissionEntry> Codec { get; } = Codecs.Composite(Codecs.Boolean,
        static value => value.IsAvailable,
        Codecs.VarInt,
        static value => value.Requirement,
        static (isAvailable, requirement) => new PlayerPermissionEntry(isAvailable, requirement));
}
