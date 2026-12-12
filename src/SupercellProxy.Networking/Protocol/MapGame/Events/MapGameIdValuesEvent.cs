using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.MapGame.Events;

/// <summary>Event type 5: an objectId followed by two values.</summary>
/// <param name="ObjectId">Id the event names; the client decodes it and does nothing else with it.</param>
/// <param name="Amount">First number of the event; decoded and never used.</param>
/// <param name="Total">Second number; decoded and never used.</param>
public sealed record MapGameIdValuesEvent(LongId ObjectId, int Amount, int Total) : MapGameEvent(MapGameEvent.IdValuesType), ICodecProvider<MapGameIdValuesEvent>
{
    /// <inheritdoc />
    public static new ICodec<MapGameIdValuesEvent> Codec { get; } = Codecs.Composite(Codecs.LongId,
        static mapGameEvent => mapGameEvent.ObjectId,
        Codecs.VarInt,
        static mapGameEvent => mapGameEvent.Amount,
        Codecs.VarInt,
        static mapGameEvent => mapGameEvent.Total,
        static (objectId, amount, total) => new MapGameIdValuesEvent(objectId, amount, total));
}
