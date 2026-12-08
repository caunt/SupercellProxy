using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Neighborhoods.Membership;

/// <summary>Dismisses the inactive-neighbourhood notice, recording the time (native execute 0x1004966c8).</summary>
public sealed record DismissInactiveNeighborhoodNoticeCommand : CodecCommand<DismissInactiveNeighborhoodNoticeCommand>, ICommandCodecProvider<DismissInactiveNeighborhoodNoticeCommand>
{
    /// <inheritdoc />
    public static CommandCodec<DismissInactiveNeighborhoodNoticeCommand> Codec { get; } = Codecs.Command(Codecs.Unit(static () => new DismissInactiveNeighborhoodNoticeCommand()));
}
