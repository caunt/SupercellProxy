using System.Text.Json;

using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Telemetry;

/// <summary>Sends an analytics event with its JSON payload.</summary>
/// <param name="Type">Name of the event, such as gpu_device_info.</param>
/// <param name="Json">Details of the event as a JSON document.</param>
public sealed record AnalyticEventMessage(string? Type, string? Json) : CodecMessage<AnalyticEventMessage>, ICodecProvider<AnalyticEventMessage>
{
    /// <inheritdoc />
    public static ICodec<AnalyticEventMessage> Codec { get; } = Codecs.Composite(Codecs.OptionalUtf8String,
        static message => message.Type,
        Codecs.OptionalUtf8String,
        static message => message.Json,
        static (type, json) => new AnalyticEventMessage(type, json));

    /// <summary>Reads <see cref="Json"/> into the record that matches <see cref="Type"/>.</summary>
    /// <typeparam name="TValue">
    /// <see cref="Graphics.GraphicsDeviceDocument"/> for a <c>gpu_device_info</c> event, otherwise <see cref="Analytics.AnalyticEventDocument"/>.
    /// </typeparam>
    /// <returns>The event's details; <see langword="null"/> when no JSON was sent.</returns>
    /// <exception cref="InvalidDataException">The JSON holds <see langword="null"/>.</exception>
    public TValue? Decode<TValue>() where TValue : class
    {
        return Json is { Length: > 0 } text
            ? JsonSerializer.Deserialize<TValue>(text)
                ?? throw new InvalidDataException(message: "The analytics event JSON is null.")
            : null;
    }
}
