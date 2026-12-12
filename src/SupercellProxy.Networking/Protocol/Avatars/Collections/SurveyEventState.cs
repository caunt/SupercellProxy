namespace SupercellProxy.Networking.Protocol.Avatars.Collections;

/// <summary>A survey event's impression and state, saved natively as <c>survey_event_states_v2</c>.</summary>
/// <param name="EventId">The live event id of the survey event, matching <see cref="LiveEvent.EventId"/>; written as a VarInt.</param>
/// <param name="ImpressionId">The impression id of the survey showing this state belongs to, matching <see cref="LiveEvent.ImpressionId"/> of a targeted event; written as a VarInt.</param>
/// <param name="State">The survey's progress: 0 not shown, 1 shown, 2 opened, 3 completed (reward paid), 4 closed without completing. Command 602 moves it forward one step at a time and refuses changes from 4.</param>
public readonly record struct SurveyEventState(int EventId, int ImpressionId, int State);
