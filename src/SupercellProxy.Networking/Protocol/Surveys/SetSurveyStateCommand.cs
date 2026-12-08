using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Surveys;

/// <summary>Moves a survey to a new state, paying its reward when the survey is completed (native execute 0x1004a9c7c).</summary>
/// <param name="State">The new survey state, 1 to 4; state 3 completes the survey and pays its reward.</param>
/// <param name="EventId">The survey live event id.</param>
public sealed record SetSurveyStateCommand(int State, int EventId) : CodecCommand<SetSurveyStateCommand>, ICommandCodecProvider<SetSurveyStateCommand>
{
    /// <inheritdoc />
    public static CommandCodec<SetSurveyStateCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
            static command => command.State,
            Codecs.VarInt,
            static command => command.EventId,
            static (state, eventId) => new SetSurveyStateCommand(state, eventId)),
        CommandLayout.MetadataFirst);
}
