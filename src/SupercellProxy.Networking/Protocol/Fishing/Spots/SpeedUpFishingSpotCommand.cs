using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Fishing.Spots;

/// <summary>Pays diamonds to finish a fishing spot's placed net or its cooldown after a catch (native execute 0x100497334).</summary>
/// <param name="SpotObjectGlobalId">The fishing spot object id.</param>
/// <param name="Net"><see langword="true"/> to finish a placed net or trap; <see langword="false"/> to end the cooldown after a kept catch.</param>
public sealed record SpeedUpFishingSpotCommand(int SpotObjectGlobalId, bool Net) : CodecCommand<SpeedUpFishingSpotCommand>, ICommandCodecProvider<SpeedUpFishingSpotCommand>
{
    /// <inheritdoc />
    public static CommandCodec<SpeedUpFishingSpotCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.SpotObjectGlobalId,
        Codecs.Boolean,
        static command => command.Net,
        static (spotObjectGlobalId, net) => new SpeedUpFishingSpotCommand(spotObjectGlobalId, net)));
}
