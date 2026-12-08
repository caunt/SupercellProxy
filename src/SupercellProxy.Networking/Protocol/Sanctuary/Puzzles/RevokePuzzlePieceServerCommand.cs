using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Sanctuary.Puzzles;

/// <summary>Takes back puzzle pieces the server revoked: the newest piece of the first unfinished puzzle, once per piece (native execute 0x1004e7dc8).</summary>
/// <param name="Count">How many pieces to take back; native drops the command when it is not positive.</param>
public sealed record RevokePuzzlePieceServerCommand(int Count) : CodecServerCommand<RevokePuzzlePieceServerCommand>, ICommandCodecProvider<RevokePuzzlePieceServerCommand>
{
    /// <inheritdoc />
    public static CommandCodec<RevokePuzzlePieceServerCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.Count,
        static count => new RevokePuzzlePieceServerCommand(count)));
}
