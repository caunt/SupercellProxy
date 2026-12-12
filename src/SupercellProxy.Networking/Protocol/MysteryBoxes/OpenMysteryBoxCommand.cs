using System.Text.Json.Serialization;

using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.MysteryBoxes;

/// <summary>
/// Serverbound command that opens a mystery box found on the farm, revealing its reward.
/// </summary>
/// <param name="BoxGlobalId">Game object id of the mystery box.</param>
/// <param name="IsLegacyOpen">Switch kept from an older protocol; the client always writes <see langword="false"/> and the open command never reads it.</param>
public sealed record OpenMysteryBoxCommand([property: JsonPropertyName("BoxGlobalId")] int BoxGlobalId, bool IsLegacyOpen) : CodecCommand<OpenMysteryBoxCommand>, ICommandCodecProvider<OpenMysteryBoxCommand>
{
    /// <inheritdoc />
    public static CommandCodec<OpenMysteryBoxCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.BoxGlobalId,
        Codecs.Boolean,
        static command => command.IsLegacyOpen,
        static (box, flag) => new OpenMysteryBoxCommand(box, flag)));
}
