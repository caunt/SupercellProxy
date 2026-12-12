using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Neighborhoods.Streams.Entries;

/// <summary>Stream entry type 6: a derby event such as the derby ending.</summary>
/// <param name="Header">The fields every stream entry shares.</param>
/// <param name="DerbyEventId">"A number the server sends before the avatar id; the chat item never reads it (the kind of event is Kind).".</param>
/// <param name="AvatarId">The avatar the event is about.</param>
/// <param name="Kind">What happened in the derby: 1 the neighbourhood reached a points threshold, 2 the derby ended, 3 trash count, 4 bingo completed (points), 5 bingo completed (rewards), 6 the bunny appeared, 7 the bunny was caught, 8 the bunny time started; native shows the threshold text for any other value.</param>
/// <param name="Amount">The number the text shows: the trash count for kind 3 (next to the sender's name) and the number in the bingo texts for kinds 4 and 5; native ignores it for other kinds.</param>
public sealed record DerbyEventStreamEntry(StreamEntryHeader Header, int DerbyEventId, LongId AvatarId, int Kind, int Amount) : NeighborhoodStreamEntry(Header), ICodecProvider<DerbyEventStreamEntry>
{
    internal const int Type = 6;

    /// <inheritdoc />
    public static new ICodec<DerbyEventStreamEntry> Codec { get; } = Codecs.Composite(StreamEntryHeader.Codec,
        static entry => entry.Header,
        Codecs.VarInt,
        static entry => entry.DerbyEventId,
        Codecs.LongId,
        static entry => entry.AvatarId,
        Codecs.VarInt,
        static entry => entry.Kind,
        Codecs.VarInt,
        static entry => entry.Amount,
        static (header, derbyEventId, avatarId, kind, amount) => new DerbyEventStreamEntry(header,
            derbyEventId,
            avatarId,
            kind,
            amount));

    /// <inheritdoc/>
    public override int EntryType => Type;
}
