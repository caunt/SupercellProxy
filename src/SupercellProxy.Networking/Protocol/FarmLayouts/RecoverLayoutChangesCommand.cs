using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmLayouts;

/// <summary>Restores or drops edit-mode changes left from an interrupted session.</summary>
/// <param name="Cancel">Whether the interrupted changes are dropped; otherwise the edit they belong to starts again.</param>
public sealed record RecoverLayoutChangesCommand(bool Cancel) : CodecCommand<RecoverLayoutChangesCommand>, ICommandCodecProvider<RecoverLayoutChangesCommand>
{
    /// <inheritdoc />
    public static CommandCodec<RecoverLayoutChangesCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.Boolean,
        static command => command.Cancel,
        static cancel => new RecoverLayoutChangesCommand(cancel)));
}
