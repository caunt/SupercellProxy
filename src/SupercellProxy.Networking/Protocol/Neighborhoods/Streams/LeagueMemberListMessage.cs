using System.Collections.Immutable;

using SupercellProxy.Networking.Protocol.Events.Derby.Messages;
using SupercellProxy.Networking.Protocol.Events.Derby.Race;
using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Neighborhoods.Streams;

/// <summary>Clientbound league-member list with two native selection values.</summary>
public sealed record LeagueMemberListMessage : CodecMessage<LeagueMemberListMessage>, ICodecProvider<LeagueMemberListMessage>
{
    /// <inheritdoc />
    public static ICodec<LeagueMemberListMessage> Codec { get; } = Codecs.Complete(Codecs.Composite(Codecs.VarInt,
            static message => message.TimestampSeconds,
            Codecs.VarInt,
            static message => message.LeagueIndex,
            Codecs.VarInt,
            static message => message.RaceState,
            Codecs.NullableArray(DerbyRaceEntry.Codec, CollectionCount.VarInt.WithStrictAbsence()),
            static message => message.Entries,
            Codecs.Optional(DerbyBoardSupplement.Codec),
            static message => message.Supplement,
            static (timestampSeconds, leagueIndex, raceState, entries, supplement) => new LeagueMemberListMessage
            {
                TimestampSeconds = timestampSeconds,
                LeagueIndex = leagueIndex,
                RaceState = raceState,
                Entries = entries,
                Supplement = supplement,
            }),
        trailingDataMessage: "The avatar-stream page has trailing data.");

    /// <summary>Gets or sets the optional neighborhood race entries.</summary>
    /// <value>
    /// One entry per neighbourhood in the derby race the request named, in the order the server sent them, or <see langword="null"/> when
    /// the server writes the list as absent.
    /// </value>
    public ImmutableArray<DerbyRaceEntry>? Entries { get; init; }

    /// <summary>Gets the optional entry count, including existing empty-page callers.</summary>
    /// <value>The length of <see cref="Entries"/>, or <see langword="null"/> when the list is absent.</value>
    public int? EntryCount => Entries?.Length;

    /// <summary>Gets or sets the first number after the timestamp.</summary>
    /// <value>The client only hands it to its listeners, which ignore it; 0 in both captures.</value>
    public int LeagueIndex { get; init; }

    /// <summary>Gets or sets the number before the race list.</summary>
    /// <value>The client never uses it. It was 1 when the list was empty and 2 when it held a 15-neighbourhood race.</value>
    public int RaceState { get; init; }

    /// <summary>Gets or sets the optional native derby race supplement.</summary>
    /// <value>The optional block that ends the message, or <see langword="null"/> when the server leaves it out.</value>
    public DerbyBoardSupplement? Supplement { get; init; }

    /// <summary>Gets or sets the seconds timestamp carried by this stream page.</summary>
    /// <value>The first VarInt of the message, a Unix time in seconds.</value>
    public int TimestampSeconds { get; init; }

    /// <summary>Omits stream contents from diagnostic text.</summary>
    /// <returns>Always <c>LeagueMemberListMessage</c>, so logs never show neighbourhood names or scores.</returns>
    public override string ToString()
    {
        return nameof(LeagueMemberListMessage);
    }
}
