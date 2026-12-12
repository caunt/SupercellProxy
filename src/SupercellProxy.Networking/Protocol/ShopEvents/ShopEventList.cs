using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.ShopEvents;

/// <summary>
/// <para>Shop-event list carried by server command 355.</para>
/// </summary>
public sealed record ShopEventList : ICodecProvider<ShopEventList>
{
    /// <summary>
    /// Largest number of events a list may carry; the decoder rejects more as corrupt data.
    /// </summary>
    public const int MaximumEventCount = 1024;

    /// <inheritdoc />
    public static ICodec<ShopEventList> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static list => list.ResultCode,
        Codecs.Memory(ShopEvent.Codec, CollectionCount.AtMost(MaximumEventCount)),
        static list => list.Events,
        static (resultCode, events) => new ShopEventList
        {
            ResultCode = resultCode,
            Events = events,
        });

    /// <summary>
    /// Gets or sets the live event definitions the server delivers: shop offers, seasonal events and similar, at most <see cref="MaximumEventCount"/>.
    /// </summary>
    /// <value>The events in wire order, sent after <see cref="ResultCode"/> behind a var-int count; empty by default.</value>
    public ReadOnlyMemory<ShopEvent> Events { get; init; }

    /// <summary>Gets or sets 0 for a usable list. Native ignores the whole list when it is anything else. A list built locally starts at -1.</summary>
    /// <value>The leading var-int of the list, read and written unchanged; nothing in the code interprets it.</value>
    public int ResultCode { get; init; } = -1;
}
