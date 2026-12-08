using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.DecorationEvents;

/// <summary>
/// Pays diamonds to skip the decoration vote cooldown and refill the vote quota (native execute 0x1004c65e0). The price is the event's
/// skipCoolDownFullPrice for the whole cooldown, by the time left.
/// </summary>
public sealed record RefillDecorationVotesCommand : CodecCommand<RefillDecorationVotesCommand>, ICommandCodecProvider<RefillDecorationVotesCommand>
{
    /// <inheritdoc />
    public static CommandCodec<RefillDecorationVotesCommand> Codec { get; } = Codecs.Command(Codecs.Unit(static () => new RefillDecorationVotesCommand()));
}
