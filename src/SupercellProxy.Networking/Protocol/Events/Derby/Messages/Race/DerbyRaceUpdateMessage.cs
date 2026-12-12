using SupercellProxy.Networking.Protocol.Events.Derby.Race;
using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Derby.Messages.Race;

/// <summary>Updates one neighborhood race entry using the native signed presence discriminator.</summary>
/// <param name="FirstSelector">First of the two numbers the client passes, with the updated race list, to every derby race listener; the same pair LeagueMemberListMessage sends. The client stores neither.</param>
/// <param name="SecondSelector">Second of the two numbers passed to the derby race listeners; see FirstSelector.</param>
/// <param name="EntryDiscriminator">The signed var-int that precedes the entry: any non-negative value means <paramref name="Entry"/> follows, and a negative value means the update carries no entry. Its exact value is kept as received.</param>
/// <param name="Entry">The updated race entry, or <see langword="null"/> when <paramref name="EntryDiscriminator"/> is negative; writing a message whose entry presence disagrees with the marker throws <see cref="InvalidDataException"/>.</param>
public sealed record DerbyRaceUpdateMessage(int FirstSelector, int SecondSelector, int EntryDiscriminator, DerbyRaceEntry? Entry) : CodecMessage<DerbyRaceUpdateMessage>, ICodecProvider<DerbyRaceUpdateMessage>
{
    /// <inheritdoc />
    public static ICodec<DerbyRaceUpdateMessage> Codec { get; } = Codecs.Complete(Codecs.Composite(Codecs.VarInt,
            static message => message.FirstSelector,
            Codecs.VarInt,
            static message => message.SecondSelector,
            RaceEntry.Codec,
            static message => new RaceEntry(message.EntryDiscriminator, message.Entry),
            static (firstSelector, secondSelector, raceEntry) => new DerbyRaceUpdateMessage(firstSelector,
                secondSelector,
                raceEntry.EntryDiscriminator,
                raceEntry.Entry)),
        trailingDataMessage: "The derby message has trailing data.");

    /// <summary>Omits neighborhood details from diagnostic text.</summary>
    /// <returns>The type name <c>DerbyRaceUpdateMessage</c> alone, so the neighborhood name and identifiers in the entry never reach logs.</returns>
    public override string ToString()
    {
        return nameof(DerbyRaceUpdateMessage);
    }

    // A non-negative marker precedes the entry; a negative one means no entry.
    private readonly record struct RaceEntry(int EntryDiscriminator, DerbyRaceEntry? Entry)
    {
        public static ICodec<RaceEntry> Codec { get; } = Codecs.Create(static stream =>
        {
            int entryDiscriminator = stream.ReadVarInt();

            return new RaceEntry(entryDiscriminator, entryDiscriminator < 0 ? null : DerbyRaceEntry.Codec.Read(stream));
        },
            static (stream, segment) =>
            {
                if ((segment.EntryDiscriminator >= 0) != (segment.Entry is not null))
                    throw new InvalidDataException(message: "The derby race update marker does not match its entry.");

                stream.WriteVarInt(segment.EntryDiscriminator);

                if (segment.Entry is not null)
                    DerbyRaceEntry.Codec.Write(stream, segment.Entry);
            });
    }
}
