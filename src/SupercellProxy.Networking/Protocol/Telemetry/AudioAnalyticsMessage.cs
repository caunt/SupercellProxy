using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Telemetry;

/// <summary>Reports an audio analytics event such as an interrupted music track.</summary>
/// <param name="TimestampMilliseconds">Unix time in milliseconds when the report was made.</param>
/// <param name="Platform">Platform of the game: 0 on iOS, 1 on Android.</param>
/// <param name="EventKind">Kind of audio-session change that triggered the report: 0 a route change, 7 an interruption; 8 is also seen.</param>
/// <param name="OutputVolume">System output volume from 0 to 1, rounded to three decimals; −1 when unknown.</param>
/// <param name="IsMuted">Whether the device's sound is muted.</param>
/// <param name="IsMuteKnown">Whether the game could read the mute state; <see cref="IsMuted"/> means nothing when clear.</param>
/// <param name="OutputRoutes">Route type code of each audio output in use.</param>
/// <param name="MusicVolume">Game music volume from 0 to 1.</param>
/// <param name="SoundEffectsVolume">Game sound-effect volume from 0 to 1.</param>
/// <param name="ThirdGroupVolume">Volume of a third sound group; Hay Day has none, so always −1.</param>
/// <param name="FourthGroupVolume">Volume of a fourth sound group; Hay Day has none, so always −1.</param>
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
    int Platform,
    int EventKind,
    float OutputVolume,
    bool IsMuted,
    bool IsMuteKnown,
    ReadOnlyMemory<int> OutputRoutes,
    float MusicVolume,
    float SoundEffectsVolume,
    float ThirdGroupVolume,
    float FourthGroupVolume,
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
        static message => message.Platform,
        Codecs.BigEndianInt32,
        static message => message.EventKind,
        Codecs.BigEndianFloat,
        static message => message.OutputVolume,
        Codecs.Boolean,
        static message => message.IsMuted,
        Codecs.Boolean,
        static message => message.IsMuteKnown,
        Codecs.Memory(Codecs.BigEndianInt32),
        static message => message.OutputRoutes,
        FloatValues.Codec,
        static message => new FloatValues(message.MusicVolume,
            message.SoundEffectsVolume,
            message.ThirdGroupVolume,
            message.FourthGroupVolume),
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
            platform,
            eventKind,
            outputVolume,
            isMuted,
            isMuteKnown,
            outputRoutes,
            floatValues,
            deviceId,
            outputDeviceNames,
            routeChangeReason,
            outputChannelCounts,
            tailValues,
            interruptionState,
            properties) => new AudioAnalyticsMessage(timestampMilliseconds,
                platform,
                eventKind,
                outputVolume,
                isMuted,
                isMuteKnown,
                outputRoutes,
                floatValues.MusicVolume,
                floatValues.SoundEffectsVolume,
                floatValues.ThirdGroupVolume,
                floatValues.FourthGroupVolume,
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
    private readonly record struct FloatValues(float MusicVolume, float SoundEffectsVolume, float ThirdGroupVolume, float FourthGroupVolume)
    {
        public static ICodec<FloatValues> Codec { get; } = Codecs.Composite(Codecs.BigEndianFloat,
            static segment => segment.MusicVolume,
            Codecs.BigEndianFloat,
            static segment => segment.SoundEffectsVolume,
            Codecs.BigEndianFloat,
            static segment => segment.ThirdGroupVolume,
            Codecs.BigEndianFloat,
            static segment => segment.FourthGroupVolume,
            static (musicVolume, soundEffectsVolume, thirdGroupVolume, fourthGroupVolume) => new FloatValues(musicVolume,
                soundEffectsVolume,
                thirdGroupVolume,
                fourthGroupVolume));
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
