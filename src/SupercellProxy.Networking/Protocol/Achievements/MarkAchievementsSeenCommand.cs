using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Achievements;

/// <summary>Marks the achievements as seen, which clears the achievements notification on the house; the achievements popup sends it each time it opens, and native refuses it outside the home or when the achievements are already marked seen.</summary>
public sealed record MarkAchievementsSeenCommand : CodecCommand<MarkAchievementsSeenCommand>, ICommandCodecProvider<MarkAchievementsSeenCommand>
{
    /// <inheritdoc />
    public static CommandCodec<MarkAchievementsSeenCommand> Codec { get; } = Codecs.Command(Codecs.Unit(static () => new MarkAchievementsSeenCommand()), CommandLayout.MetadataFirst);
}
