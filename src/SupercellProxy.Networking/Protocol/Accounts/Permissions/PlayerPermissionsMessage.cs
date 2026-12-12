using System.Collections.Immutable;

using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Accounts.Permissions;

/// <summary>Provides player feature permissions and the optional signed player token used by onboarding services.</summary>
/// <param name="AgeAssurance">Age-assurance requirement: 0 when no age check is needed; any other value asks the client to run the age gate.</param>
/// <param name="Permissions">One entry per game feature the server can restrict, in the server's order, each with whether it is enabled and its restriction value.</param>
/// <param name="IsYoungPlayer">Whether the player is a minor; the client then routes the age gate to parental consent.</param>
/// <param name="CompressedPlayerToken">The compressed signed player token as raw bytes, or <see langword="null"/> when the server sends no token.</param>
public sealed record PlayerPermissionsMessage(int AgeAssurance,
    ImmutableArray<PlayerPermissionEntry> Permissions,
    bool IsYoungPlayer,
    ReadOnlyMemory<byte>? CompressedPlayerToken) : CodecMessage<PlayerPermissionsMessage>, ICodecProvider<PlayerPermissionsMessage>
{
    /// <inheritdoc />
    public static ICodec<PlayerPermissionsMessage> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static message => message.AgeAssurance,
        Codecs.Array(PlayerPermissionEntry.Codec, CollectionCount.Bounded),
        static message => message.Permissions,
        Codecs.Boolean,
        static message => message.IsYoungPlayer,
        Codecs.OptionalByteArray,
        static message => message.CompressedPlayerToken,
        static (state, permissions, isYoungPlayer, compressedPlayerToken) => new PlayerPermissionsMessage(state,
            permissions,
            isYoungPlayer,
            compressedPlayerToken));

    /// <summary>Keeps the signed player token out of diagnostic text.</summary>
    /// <returns>Always the text <c>PlayerPermissionsMessage</c>, without any of the message's fields.</returns>
    public override string ToString()
    {
        return nameof(PlayerPermissionsMessage);
    }
}
