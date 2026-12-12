using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Homes;

/// <summary>
/// <para>Requests the player's own home data.</para>
/// </summary>
public sealed record RequestOwnHomeMessage : CodecMessage<RequestOwnHomeMessage>, ICodecProvider<RequestOwnHomeMessage>
{
    /// <inheritdoc />
    public static ICodec<RequestOwnHomeMessage> Codec { get; } = Codecs.Complete(Codecs.Composite(Codecs.VarInt,
            static message => message.LaunchValue,
            Codecs.Utf8String,
            static message => message.LaunchText,
            static (launchValue, launchText) => new RequestOwnHomeMessage
            {
                LaunchValue = launchValue,
                LaunchText = launchText,
            }),
        trailingDataMessage: "Unexpected trailing RequestOwnHomeMessage data.");

    /// <summary>Gets or sets the text copied from the same game-mode state; empty in every sent message.</summary>
    /// <value>A length-prefixed string at wire position 1; empty by default, matching what the game client sends.</value>
    public string LaunchText { get; init; } = string.Empty;

    /// <summary>Gets or sets the number the client copies from its game-mode state when returning home; -1 in every sent message, since nothing ever changes it.</summary>
    /// <value>A variable-length integer at wire position 0; -1 by default, matching what the game client sends.</value>
    public int LaunchValue { get; init; } = -1;
}
