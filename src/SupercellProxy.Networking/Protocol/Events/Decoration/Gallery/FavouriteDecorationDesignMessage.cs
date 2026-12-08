using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;
using SupercellProxy.Networking.Protocol.Versions;

namespace SupercellProxy.Networking.Protocol.Events.Decoration.Gallery;

/// <summary>Adds a decoration design to the photo album favourites.</summary>
/// <param name="EventId">Decoration event the design was made for.</param>
/// <param name="DesignId">Designer of the design, which identifies it within the event.</param>
/// <param name="VariantId">Variant of that event the design belongs to.</param>
public sealed record FavouriteDecorationDesignMessage(int EventId, DesignAvatarId? DesignId, int VariantId) : CodecMessage<FavouriteDecorationDesignMessage>, ICodecProvider<FavouriteDecorationDesignMessage>
{
    /// <inheritdoc />
    /// <remarks>Release 1.74.99 sends <see cref="VariantId"/> and <see cref="EventId"/> first and the design last.</remarks>
    public static ICodec<FavouriteDecorationDesignMessage> Codec { get; } = Codecs.Versioned(Codecs.Composite(Codecs.VarInt,
            static message => message.EventId,
            Codecs.Optional(DesignAvatarId.Codec),
            static message => message.DesignId,
            Codecs.VarInt,
            static message => message.VariantId,
            static (eventId, designId, variantId) => new FavouriteDecorationDesignMessage(eventId, designId, variantId)),
        new ReleaseLayout<FavouriteDecorationDesignMessage>(Release17499.Version,
            Codecs.Composite(Codecs.VarInt,
                static message => message.VariantId,
                Codecs.VarInt,
                static message => message.EventId,
                Codecs.Optional(DesignAvatarId.Codec),
                static message => message.DesignId,
                static (variantId, eventId, designId) => new FavouriteDecorationDesignMessage(eventId, designId, variantId))));
}
