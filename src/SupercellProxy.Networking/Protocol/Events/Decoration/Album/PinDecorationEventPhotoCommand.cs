using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Decoration.Album;

/// <summary>Pins or unpins a photo in the decoration event photo album (native execute 0x1004c6a38).</summary>
/// <param name="Pinned"><see langword="true"/> to pin the photo; <see langword="false"/> to unpin it.</param>
/// <param name="PhotoId">The album photo's id.</param>
public sealed record PinDecorationEventPhotoCommand(bool Pinned, int PhotoId) : CodecCommand<PinDecorationEventPhotoCommand>, ICommandCodecProvider<PinDecorationEventPhotoCommand>
{
    /// <inheritdoc />
    public static CommandCodec<PinDecorationEventPhotoCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.Boolean,
            static command => command.Pinned,
            Codecs.VarInt,
            static command => command.PhotoId,
            static (pinned, photoId) => new PinDecorationEventPhotoCommand(pinned, photoId)),
        CommandLayout.MetadataFirst);
}
