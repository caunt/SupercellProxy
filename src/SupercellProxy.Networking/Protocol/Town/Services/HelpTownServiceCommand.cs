using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Town.Services;

/// <summary>Helps a service in a visited town (native execute 0x1004b9980); the client only validates it and the server applies the help.</summary>
/// <param name="ServiceIndex">The service's place as the client's building view numbers it; native never reads it.</param>
/// <param name="HelpId">The help id of the service being helped.</param>
/// <param name="ServiceBuildingGlobalId">The service building's game object id.</param>
public sealed record HelpTownServiceCommand(int ServiceIndex, int HelpId, int ServiceBuildingGlobalId) : CodecCommand<HelpTownServiceCommand>, ICommandCodecProvider<HelpTownServiceCommand>
{
    /// <inheritdoc />
    public static CommandCodec<HelpTownServiceCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.ServiceIndex,
        Codecs.VarInt,
        static command => command.HelpId,
        Codecs.VarInt,
        static command => command.ServiceBuildingGlobalId,
        static (serviceIndex, helpId, serviceBuildingGlobalId) => new HelpTownServiceCommand(serviceIndex,
            helpId,
            serviceBuildingGlobalId)));
}
