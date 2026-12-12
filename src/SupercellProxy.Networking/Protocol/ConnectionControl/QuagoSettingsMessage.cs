using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;
using SupercellProxy.Networking.Protocol.Versions;

namespace SupercellProxy.Networking.Protocol.ConnectionControl;

/// <summary>Configures the Quago anti-cheat SDK: whether it runs, its flavor and how its JSON reports are delivered.</summary>
/// <param name="UseDefaultJsonCallback">When <see langword="false"/>, the client installs its own callback for the SDK's JSON reports.</param>
/// <param name="Flavor">Quago SDK flavor index (0–3), which native maps to the SDK's own flavor values; the iOS client ignores it and always uses 0.</param>
/// <param name="Enabled">Whether the SDK should run.</param>
public sealed record QuagoSettingsMessage(bool UseDefaultJsonCallback, int Flavor, bool Enabled)
    : CodecMessage<QuagoSettingsMessage>, ICodecProvider<QuagoSettingsMessage>
{
    /// <inheritdoc />
    public static ICodec<QuagoSettingsMessage> Codec { get; } = Codecs.Versioned(Release17381.Version,
        Codecs.Composite(Codecs.Boolean,
            static message => message.UseDefaultJsonCallback,
            Codecs.VarInt,
            static message => message.Flavor,
            Codecs.Boolean,
            static message => message.Enabled,
            static (useDefaultJsonCallback, flavor, enabled) => new QuagoSettingsMessage(useDefaultJsonCallback,
                flavor,
                enabled)),
        Codecs.Composite(Codecs.VarInt,
            static message => message.Flavor,
            Codecs.Boolean,
            static message => message.Enabled,
            Codecs.Boolean,
            static message => message.UseDefaultJsonCallback,
            static (flavor, enabled, useDefaultJsonCallback) => new QuagoSettingsMessage(useDefaultJsonCallback,
                flavor,
                enabled)));
}
