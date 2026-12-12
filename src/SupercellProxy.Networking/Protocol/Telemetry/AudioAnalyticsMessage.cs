using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Telemetry;

/// <summary>Reports an audio analytics event such as an interrupted music track.</summary>
/// <param name="TimestampMilliseconds">Unix time in milliseconds when the report was made.</param>
/// <param name="Value0">Number that is 1 in every capture; its meaning is not identified.</param>
/// <param name="EventKind">Kind of audio-session change that triggered the report: 0 a route change, 7 an interruption; 8 is also seen.</param>
/// <param name="OutputVolume">System output volume from 0 to 1, rounded to three decimals; −1 when unknown.</param>
/// <param name="Flag0">First flag of the audio state; clear in every capture, and its meaning is not identified.</param>
/// <param name="Flag1">Second flag of the audio state; set in every 1.74.99 capture, and its meaning is not identified.</param>
/// <param name="OutputRoutes">Route type code of each audio output in use.</param>
/// <param name="MusicVolume">Game music volume from 0 to 1.</param>
/// <param name="SoundEffectsVolume">Game sound-effect volume from 0 to 1.</param>
/// <param name="Value5">Third audio level; −1 in every capture, and its meaning is not identified.</param>
/// <param name="Value6">Fourth audio level; −1 in every capture, and its meaning is not identified.</param>
/// <param name="DeviceId">The device's 16-digit hexadecimal identifier.</param>
/// <param name="OutputDeviceNames">Name of each audio output in use.</param>
/// <param name="RouteChangeReason">Platform reason code for the last audio route change; −1 unless the report is for a route change.</param>
/// <param name="OutputChannelCounts">Number of channels of each audio output in use.</param>
/// <param name="SampleRate">Output sample rate in hertz.</param>
/// <param name="BufferSize">Output buffer size in frames.</param>
/// <param name="IsOtherMediaPlaying">Whether another app was playing audio.</param>
/// <param name="InterruptionState">Audio interruption state that triggered the report, such as interrupted or active; empty otherwise.</param>
/// <param name="Properties">Named details of the event, such as music_track_file.</param>
public sealed record AudioAnalyticsMessage(long TimestampMilliseconds,
    int Value0,
    int EventKind,
    float OutputVolume,
    bool Flag0,
    bool Flag1,
    ReadOnlyMemory<int> OutputRoutes,
    float MusicVolume,
    float SoundEffectsVolume,
    float Value5,
    float Value6,
    string? DeviceId,
    ReadOnlyMemory<string?> OutputDeviceNames,
    int RouteChangeReason,
    ReadOnlyMemory<int> OutputChannelCounts,
    int SampleRate,
    int BufferSize,
    bool IsOtherMediaPlaying,
    string? InterruptionState,
    ReadOnlyMemory<AudioAnalyticsProperty> Properties) : CodecMessage<AudioAnalyticsMessage>, ICodecProvider<AudioAnalyticsMessage>
{
    /// <inheritdoc />
    public static ICodec<AudioAnalyticsMessage> Codec { get; } = Codecs.Composite(Codecs.BigEndianInt64,
        static message => message.TimestampMilliseconds,
        Codecs.BigEndianInt32,
        static message => message.Value0,
        Codecs.BigEndianInt32,
        static message => message.EventKind,
        Codecs.BigEndianFloat,
        static message => message.OutputVolume,
        Codecs.Boolean,
        static message => message.Flag0,
        Codecs.Boolean,
        static message => message.Flag1,
        Codecs.Memory(Codecs.BigEndianInt32),
        static message => message.OutputRoutes,
        FloatValues.Codec,
        static message => new FloatValues(message.MusicVolume, message.SoundEffectsVolume, message.Value5, message.Value6),
        Codecs.OptionalUtf8String,
        static message => message.DeviceId,
        Codecs.Memory(Codecs.OptionalUtf8String),
        static message => message.OutputDeviceNames,
        Codecs.BigEndianInt32,
        static message => message.RouteChangeReason,
        Codecs.Memory(Codecs.BigEndianInt32),
        static message => message.OutputChannelCounts,
        TailValues.Codec,
        static message => new TailValues(message.SampleRate, message.BufferSize, message.IsOtherMediaPlaying),
        Codecs.OptionalUtf8String,
        static message => message.InterruptionState,
        Codecs.Memory(AudioAnalyticsProperty.Codec),
        static message => message.Properties,
        static (timestampMilliseconds,
            value0,
            eventKind,
            outputVolume,
            flag0,
            flag1,
            outputRoutes,
            floatValues,
            deviceId,
            outputDeviceNames,
            routeChangeReason,
            outputChannelCounts,
            tailValues,
            interruptionState,
            properties) => new AudioAnalyticsMessage(timestampMilliseconds,
                value0,
                eventKind,
                outputVolume,
                flag0,
                flag1,
                outputRoutes,
                floatValues.MusicVolume,
                floatValues.SoundEffectsVolume,
                floatValues.Value5,
                floatValues.Value6,
                deviceId,
                outputDeviceNames,
                routeChangeReason,
                outputChannelCounts,
                tailValues.SampleRate,
                tailValues.BufferSize,
                tailValues.IsOtherMediaPlaying,
                interruptionState,
                properties));

    // The four float values native reads after the first list.
    private readonly record struct FloatValues(float MusicVolume, float SoundEffectsVolume, float Value5, float Value6)
    {
        public static ICodec<FloatValues> Codec { get; } = Codecs.Composite(Codecs.BigEndianFloat,
            static segment => segment.MusicVolume,
            Codecs.BigEndianFloat,
            static segment => segment.SoundEffectsVolume,
            Codecs.BigEndianFloat,
            static segment => segment.Value5,
            Codecs.BigEndianFloat,
            static segment => segment.Value6,
            static (musicVolume, soundEffectsVolume, value5, value6) => new FloatValues(musicVolume,
                soundEffectsVolume,
                value5,
                value6));
    }

    // The values native reads after the second list.
    private readonly record struct TailValues(int SampleRate, int BufferSize, bool IsOtherMediaPlaying)
    {
        public static ICodec<TailValues> Codec { get; } = Codecs.Composite(Codecs.BigEndianInt32,
            static segment => segment.SampleRate,
            Codecs.BigEndianInt32,
            static segment => segment.BufferSize,
            Codecs.Boolean,
            static segment => segment.IsOtherMediaPlaying,
            static (sampleRate, bufferSize, isOtherMediaPlaying) => new TailValues(sampleRate, bufferSize, isOtherMediaPlaying));
    }
}
