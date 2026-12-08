using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Surveys;

/// <summary>The live event document of a survey (event type 51; native parser 0x1005f4398).</summary>
public sealed record SurveyEventDefinition
{
    /// <summary>Gets or sets the survey's settings; <see langword="null"/> when the document has none, which native logs as an error.</summary>
    /// <value>The <c>gameEvent</c> object of the event document.</value>
    [JsonPropertyName("gameEvent")]
    public SurveyGameEvent? GameEvent { get; init; }
}
