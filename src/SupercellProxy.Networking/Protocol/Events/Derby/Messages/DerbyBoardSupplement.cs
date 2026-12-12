using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Derby.Messages;

/// <summary>The bunny-derby progress block that ends the derby board reply and the league member list: state, when it expires, and how many bunny tasks are done.</summary>
/// <param name="State">The bunny-derby state of the neighborhood.</param>
/// <param name="ExpireTimeSeconds">When the current bunny state ends, in Unix seconds; the derby screen counts down to it.</param>
/// <param name="CompletedTaskCount">How many bunny tasks have been done.</param>
/// <param name="RequiredTaskCount">How many bunny tasks are needed.</param>
/// <param name="CaughtBunnyCount">How many bunnies the neighbourhood has caught in this derby; the bunny tooltip shows it as the first number of "Total x/y bunnies caught".</param>
/// <param name="MaximumBunnyCount">How many bunnies can be caught in this derby; the second number of "Total x/y bunnies caught".</param>
public sealed record DerbyBoardSupplement(int State, int ExpireTimeSeconds, int CompletedTaskCount, int RequiredTaskCount, int CaughtBunnyCount, int MaximumBunnyCount) : ICodecProvider<DerbyBoardSupplement>
{
    /// <inheritdoc />
    public static ICodec<DerbyBoardSupplement> Codec { get; } = Codecs.Composite(Codecs.VarInt,
        static value => value.State,
        Codecs.VarInt,
        static value => value.ExpireTimeSeconds,
        Codecs.VarInt,
        static value => value.CompletedTaskCount,
        Codecs.VarInt,
        static value => value.RequiredTaskCount,
        Codecs.VarInt,
        static value => value.CaughtBunnyCount,
        Codecs.VarInt,
        static value => value.MaximumBunnyCount,
        static (state, expireTimeSeconds, completedTaskCount, requiredTaskCount, caughtBunnyCount, maximumBunnyCount) => new DerbyBoardSupplement(state,
            expireTimeSeconds,
            completedTaskCount,
            requiredTaskCount,
            caughtBunnyCount,
            maximumBunnyCount));
}
