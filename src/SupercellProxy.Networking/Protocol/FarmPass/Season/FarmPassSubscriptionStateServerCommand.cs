using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.FarmPass.Season;

/// <summary>Moves the Farm Pass subscription to a new state (native execute 0x1004ec6fc); native ignores a transition older than the last one it took.</summary>
/// <param name="State">The new subscription state; 1 makes the subscription active from the effective time.</param>
/// <param name="EffectiveTime">When the new state takes effect, in Unix seconds.</param>
/// <param name="ProductType">The subscription product; native stores a negative value as 5, which it reads back as none.</param>
/// <param name="TransitionTime">When the server made the transition, in Unix seconds; native keeps only transitions newer than the last.</param>
public sealed record FarmPassSubscriptionStateServerCommand(int State, int EffectiveTime, int ProductType, int TransitionTime) : CodecServerCommand<FarmPassSubscriptionStateServerCommand>, ICommandCodecProvider<FarmPassSubscriptionStateServerCommand>
{
    /// <inheritdoc />
    public static CommandCodec<FarmPassSubscriptionStateServerCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.VarInt,
        static command => command.State,
        Codecs.VarInt,
        static command => command.EffectiveTime,
        Codecs.VarInt,
        static command => command.ProductType,
        Codecs.VarInt,
        static command => command.TransitionTime,
        static (state, effectiveTime, productType, transitionTime) => new FarmPassSubscriptionStateServerCommand(state,
            effectiveTime,
            productType,
            transitionTime)));
}
