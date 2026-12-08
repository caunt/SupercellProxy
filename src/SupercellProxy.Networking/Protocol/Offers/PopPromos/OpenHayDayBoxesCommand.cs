using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Offers.PopPromos;

/// <summary>Opens every unopened Hay Day box, rolling each one's reward from the pop reward set (native execute 0x10049ffe8; own farm only).</summary>
/// <param name="PromoId">A value the client sends with the command; native's execute never reads it.</param>
public sealed record OpenHayDayBoxesCommand(int PromoId) : CodecCommand<OpenHayDayBoxesCommand>, ICommandCodecProvider<OpenHayDayBoxesCommand>
{
    /// <inheritdoc />
    public static CommandCodec<OpenHayDayBoxesCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.PromoId,
        static promoId => new OpenHayDayBoxesCommand(promoId)));
}
