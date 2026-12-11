using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Gatherers;

/// <summary>Completes the gatherer habitat's current mastery level for diamonds; a level that adds a nest builds it at the next load.</summary>
/// <param name="HabitatGlobalId">The gatherer habitat game object id.</param>
public sealed record SpeedUpGathererHabitatCommand(int HabitatGlobalId) : CodecCommand<SpeedUpGathererHabitatCommand>, ICommandCodecProvider<SpeedUpGathererHabitatCommand>
{
    /// <inheritdoc />
    public static CommandCodec<SpeedUpGathererHabitatCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.HabitatGlobalId,
        static habitatGlobalId => new SpeedUpGathererHabitatCommand(habitatGlobalId)));
}
