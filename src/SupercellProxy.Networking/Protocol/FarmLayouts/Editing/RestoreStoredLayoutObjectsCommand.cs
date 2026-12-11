using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmLayouts.Editing;

/// <summary>Puts every object stored during the current layout edit back at its edited position (native validator 0x1004a17a0).</summary>
public sealed record RestoreStoredLayoutObjectsCommand : CodecCommand<RestoreStoredLayoutObjectsCommand>, ICommandCodecProvider<RestoreStoredLayoutObjectsCommand>
{
    /// <inheritdoc />
    public static CommandCodec<RestoreStoredLayoutObjectsCommand> Codec { get; } = Codecs.Command(Codecs.Unit(static () => new RestoreStoredLayoutObjectsCommand()));
}
