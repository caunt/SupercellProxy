using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Boosters.FreshBeats;

/// <summary>Buys a Fresh Beats booster.</summary>
/// <param name="BoosterType">The Fresh Beats booster type (21 to 23) whose offer is bought.</param>
public sealed record BuyFreshBeatCommand(int BoosterType) : CodecCommand<BuyFreshBeatCommand>, ICommandCodecProvider<BuyFreshBeatCommand>
{
    /// <inheritdoc />
    public static CommandCodec<BuyFreshBeatCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.BoosterType,
            static boosterType => new BuyFreshBeatCommand(boosterType)),
        CommandLayout.MetadataFirst);
}
