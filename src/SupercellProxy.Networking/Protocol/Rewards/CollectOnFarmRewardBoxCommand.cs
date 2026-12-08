using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Rewards;

/// <summary>Opens a reward box placed on the farm, grants its reward and removes the box; native refuses it outside the farm, for a box already handled or without storage room.</summary>
/// <param name="ObjectGlobalId">Game object id of the placed reward box (on_farm_reward_boxes.csv object).</param>
public sealed record CollectOnFarmRewardBoxCommand(int ObjectGlobalId) : CodecCommand<CollectOnFarmRewardBoxCommand>, ICommandCodecProvider<CollectOnFarmRewardBoxCommand>
{
    /// <inheritdoc />
    public static CommandCodec<CollectOnFarmRewardBoxCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.ObjectGlobalId,
            static objectGlobalId => new CollectOnFarmRewardBoxCommand(objectGlobalId)),
        CommandLayout.MetadataFirst);
}
