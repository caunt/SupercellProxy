using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Boosters;

/// <summary>
/// Selects the filter tab of the booster screen, which the booster manager saves as <c>boosterUIFilter</c>; native refuses the filter already
/// selected and a negative one.
/// </summary>
/// <param name="Filter">Index of the selected filter tab, 0 or more.</param>
public sealed record SetBoosterScreenFilterCommand(int Filter) : CodecCommand<SetBoosterScreenFilterCommand>, ICommandCodecProvider<SetBoosterScreenFilterCommand>
{
    /// <inheritdoc />
    public static CommandCodec<SetBoosterScreenFilterCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.Filter,
        static filter => new SetBoosterScreenFilterCommand(filter)));
}
