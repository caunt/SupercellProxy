using System.Collections.Immutable;

using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Avatars.Collections;

/// <summary>
/// Represents a native <c language="csharp">LogicLiveEvents</c>: the scheduled live events.
/// </summary>
/// <param name="ErrorCode">Status of the event list: 0 means the list is valid; with any other value the client throws the whole list away (a shop-events update is then ignored). The constructor default is -1; 0 in every capture.</param>
/// <param name="Entries">The scheduled live events in wire order, each with its JSON definition and its start, end and visibility times; empty when no event is scheduled.</param>
public sealed record LiveEvents(int ErrorCode, ImmutableArray<LiveEvent> Entries) : ICodecProvider<LiveEvents>
{
    /// <inheritdoc />
    public static ICodec<LiveEvents> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static events => events.ErrorCode,
        Codecs.Array(LiveEvent.Codec, CollectionCount.Bounded),
        static events => events.Entries,
        static (errorCode, entries) => new LiveEvents(errorCode, entries));
}
