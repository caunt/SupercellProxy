using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;
using SupercellProxy.Networking.Protocol.Versions;

namespace SupercellProxy.Networking.Protocol.Neighborhoods.Chat.Reactions;

/// <summary>Adds a reaction to a stream entry in the neighborhood chat and the game log; the client plays the reaction sound when the reactor is the player.</summary>
/// <param name="EntryId">Stream entry that got the reaction.</param>
/// <param name="Reaction">Global id of the emote (emotes.csv) a member reacted with.</param>
/// <param name="AvatarId">The reacting avatar.</param>
public sealed record StreamEntryReactionAddedMessage(StreamEntryId? EntryId, int Reaction, LongId? AvatarId) : CodecMessage<StreamEntryReactionAddedMessage>, ICodecProvider<StreamEntryReactionAddedMessage>
{
    /// <inheritdoc />
    /// <remarks>Release 1.74.99 moved <see cref="Reaction"/> in front of <see cref="EntryId"/>.</remarks>
    public static ICodec<StreamEntryReactionAddedMessage> Codec { get; } = Codecs.Versioned(Codecs.Composite(Codecs.Optional(StreamEntryId.Codec),
            static message => message.EntryId,
            Codecs.VarInt,
            static message => message.Reaction,
            Codecs.OptionalLongId,
            static message => message.AvatarId,
            static (entryId, reaction, avatarId) => new StreamEntryReactionAddedMessage(entryId, reaction, avatarId)),
        new ReleaseLayout<StreamEntryReactionAddedMessage>(Release17499.Version,
            Codecs.Composite(Codecs.VarInt,
                static message => message.Reaction,
                Codecs.Optional(StreamEntryId.Codec),
                static message => message.EntryId,
                Codecs.OptionalLongId,
                static message => message.AvatarId,
                static (reaction, entryId, avatarId) => new StreamEntryReactionAddedMessage(entryId, reaction, avatarId))));
}
