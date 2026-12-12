using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Neighborhoods.Streams.Entries;

/// <summary>Stream entry type 3: a player asked to join the neighborhood.</summary>
/// <param name="Header">The fields every stream entry shares.</param>
/// <param name="Message">The request message.</param>
/// <param name="ResponderName">The member who answered the request.</param>
/// <param name="State">The request state.</param>
/// <param name="SourceId">"Text the server sends with the join request, which native's decoder labels the source id. The client stores it and never reads it.".</param>
public sealed record JoinRequestNeighborhoodStreamEntry(StreamEntryHeader Header, string? Message, string? ResponderName, int State, string? SourceId) : NeighborhoodStreamEntry(Header), ICodecProvider<JoinRequestNeighborhoodStreamEntry>
{
    internal const int Type = 3;

    /// <inheritdoc />
    public static new ICodec<JoinRequestNeighborhoodStreamEntry> Codec { get; } = Codecs.Composite(StreamEntryHeader.Codec,
        static entry => entry.Header,
        Codecs.OptionalUtf8String,
        static entry => entry.Message,
        Codecs.OptionalUtf8String,
        static entry => entry.ResponderName,
        Codecs.VarInt,
        static entry => entry.State,
        Codecs.OptionalUtf8String,
        static entry => entry.SourceId,
        static (header, message, responderName, state, sourceId) => new JoinRequestNeighborhoodStreamEntry(header,
            message,
            responderName,
            state,
            sourceId));

    /// <inheritdoc/>
    public override int EntryType => Type;
}
