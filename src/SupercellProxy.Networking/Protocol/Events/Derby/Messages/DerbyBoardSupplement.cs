using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Derby.Messages;

/// <summary>The bunny-derby progress block that ends the derby board reply and the league member list: state, when it expires, and how many bunny tasks are done.</summary>
/// <param name="State">The bunny-derby state of the neighborhood.</param>
/// <param name="ExpireTimeSeconds">When the current bunny state ends, in Unix seconds; the derby screen counts down to it.</param>
/// <param name="CompletedTaskCount">How many bunny tasks have been done.</param>
/// <param name="RequiredTaskCount">How many bunny tasks are needed.</param>
/// <param name="Value4">A value native decodes and no client code reads.</param>
/// <param name="Value5">The value that ends the board reply; native decodes it and no client code reads it.</param>
public sealed record DerbyBoardSupplement(int State, int ExpireTimeSeconds, int CompletedTaskCount, int RequiredTaskCount, int Value4, int Value5) : ICodecProvider<DerbyBoardSupplement>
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
        static value => value.Value4,
        Codecs.VarInt,
        static value => value.Value5,
        static (state, expireTimeSeconds, completedTaskCount, requiredTaskCount, value4, value5) => new DerbyBoardSupplement(state,
            expireTimeSeconds,
            completedTaskCount,
            requiredTaskCount,
            value4,
            value5));
}
