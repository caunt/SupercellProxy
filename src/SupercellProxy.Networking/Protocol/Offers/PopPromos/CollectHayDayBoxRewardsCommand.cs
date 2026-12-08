using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Offers.PopPromos;

/// <summary>Collects the rewards of every opened Hay Day box (native execute 0x10049fb44; own farm only, after the boxes are opened).</summary>
/// <param name="PromoId">A value the client sends with the command; native's execute never reads it.</param>
public sealed record CollectHayDayBoxRewardsCommand(int PromoId) : CodecCommand<CollectHayDayBoxRewardsCommand>, ICommandCodecProvider<CollectHayDayBoxRewardsCommand>
{
    /// <inheritdoc />
    public static CommandCodec<CollectHayDayBoxRewardsCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.PromoId,
        static promoId => new CollectHayDayBoxRewardsCommand(promoId)));
}
