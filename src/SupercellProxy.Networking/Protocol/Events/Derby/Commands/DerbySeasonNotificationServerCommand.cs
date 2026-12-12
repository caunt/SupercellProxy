using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Derby.Commands;

/// <summary>Reports a derby season result whose native effects are presentation callbacks.</summary>
/// <param name="BunnyEvent">What happened in the bunny derby: 1 a bunny appeared, 2 a bunny was caught, 3 bunny time started, 4 bunny time ended; values below 1 are refused.</param>
/// <param name="NeighborhoodId">The neighbourhood the season result is about.</param>
/// <param name="InstanceId">The derby instance the result is about, or <see langword="null"/> when the server sends none.</param>
/// <param name="Value">The last field; native decodes it and never reads it.</param>
public sealed record DerbySeasonNotificationServerCommand(int BunnyEvent, LongId NeighborhoodId, LongId? InstanceId, int Value) : CodecServerCommand<DerbySeasonNotificationServerCommand>, ICommandCodecProvider<DerbySeasonNotificationServerCommand>
{
    /// <inheritdoc />
    public static CommandCodec<DerbySeasonNotificationServerCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.BunnyEvent,
        Codecs.LongId,
        static command => command.NeighborhoodId,
        Codecs.OptionalLongId,
        static command => command.InstanceId,
        Codecs.VarInt,
        static command => command.Value,
        static (bunnyEvent, neighborhoodId, instanceId, @value) => new DerbySeasonNotificationServerCommand(bunnyEvent,
            neighborhoodId,
            instanceId,
            value)));
}
