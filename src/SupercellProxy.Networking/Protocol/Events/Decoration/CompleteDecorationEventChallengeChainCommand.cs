using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Decoration;

/// <summary>Claims the reward of a completed step of an optional decoration event challenge chain.</summary>
/// <param name="ChainIndex">The optional chain, in the event's chain order.</param>
/// <param name="StepIndex">The step of the chain whose reward is claimed.</param>
public sealed record CompleteDecorationEventChallengeChainCommand(int ChainIndex, int StepIndex) : CodecCommand<CompleteDecorationEventChallengeChainCommand>, ICommandCodecProvider<CompleteDecorationEventChallengeChainCommand>
{
    /// <inheritdoc />
    public static CommandCodec<CompleteDecorationEventChallengeChainCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.BigEndianInt32,
            static command => command.ChainIndex,
            Codecs.BigEndianInt32,
            static command => command.StepIndex,
            static (chainIndex, stepIndex) => new CompleteDecorationEventChallengeChainCommand(chainIndex, stepIndex)),
        CommandLayout.MetadataFirst);
}
