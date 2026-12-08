using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.MapGame.Seen;

/// <summary>Collects the Valley daily-quest chicken, whose chicken coins go to the current game's wallet (native execute 0x1004ca7e8).</summary>
public sealed record CollectMapGameDailyQuestChickenCommand : CodecCommand<CollectMapGameDailyQuestChickenCommand>, ICommandCodecProvider<CollectMapGameDailyQuestChickenCommand>
{
    /// <inheritdoc />
    public static CommandCodec<CollectMapGameDailyQuestChickenCommand> Codec { get; } = Codecs.Command(Codecs.Unit(static () => new CollectMapGameDailyQuestChickenCommand()));
}
