using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;
using SupercellProxy.Networking.Protocol.Versions;

namespace SupercellProxy.Networking.Protocol.FarmLayouts.Names;

/// <summary>Saves an edit mode layout.</summary>
/// <param name="Name">Name to store the layout under.</param>
/// <param name="Layout">The layout as the client serialised it (object positions and the like).</param>
/// <param name="SlotIndex">Layout slot to save into.</param>
public sealed record SaveEditModeLayoutMessage(string? Name, string? Layout, int SlotIndex) : CodecMessage<SaveEditModeLayoutMessage>, ICodecProvider<SaveEditModeLayoutMessage>
{
    /// <inheritdoc />
    public static ICodec<SaveEditModeLayoutMessage> Codec { get; } = Codecs.Versioned(Codecs.Composite(Codecs.OptionalUtf8String,
            static message => message.Name,
            Codecs.OptionalUtf8String,
            static message => message.Layout,
            Codecs.VarInt,
            static message => message.SlotIndex,
            static (name, layout, slotIndex) => new SaveEditModeLayoutMessage(name, layout, slotIndex)),
        new ReleaseLayout<SaveEditModeLayoutMessage>(Release17499.Version,
            Codecs.Composite(Codecs.OptionalUtf8String,
                static message => message.Layout,
                Codecs.VarInt,
                static message => message.SlotIndex,
                Codecs.OptionalUtf8String,
                static message => message.Name,
                static (layout, slotIndex, name) => new SaveEditModeLayoutMessage(name, layout, slotIndex))));
}
