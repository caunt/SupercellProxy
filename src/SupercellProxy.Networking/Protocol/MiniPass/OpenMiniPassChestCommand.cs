using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.MiniPass;

/// <summary>Claims every claimable reward of a Tiny Trail pass, free then premium for each step (native execute 0x1004d2bc8).</summary>
/// <param name="UnclaimedPass"><see langword="true"/> for the finished pass kept for its leftover rewards; <see langword="false"/> for the current pass.</param>
public sealed record OpenMiniPassChestCommand(bool UnclaimedPass) : CodecCommand<OpenMiniPassChestCommand>, ICommandCodecProvider<OpenMiniPassChestCommand>
{
    /// <inheritdoc />
    public static CommandCodec<OpenMiniPassChestCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.Boolean,
            static command => command.UnclaimedPass,
            static unclaimedPass => new OpenMiniPassChestCommand(unclaimedPass)),
        CommandLayout.MetadataFirst);
}
