using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Decoration.Designs;

/// <summary>Records how many likes the decoration event screen has shown (native execute 0x1004c6780).</summary>
/// <param name="ShownLikes">The like count the screen showed.</param>
public sealed record SetDecorationEventShownLikesCommand(int ShownLikes) : CodecCommand<SetDecorationEventShownLikesCommand>, ICommandCodecProvider<SetDecorationEventShownLikesCommand>
{
    /// <inheritdoc />
    public static CommandCodec<SetDecorationEventShownLikesCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.ShownLikes,
            static shownLikes => new SetDecorationEventShownLikesCommand(shownLikes)),
        CommandLayout.MetadataFirst);
}
