using SupercellProxy.Networking.Protocol.Commands;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Offers.PopPromos;

/// <summary>The server's adjustment of the pop promotion counters: boxes added or removed and the weekly counts and reset (native execute 0x1004e6468).</summary>
/// <param name="HomeId">Farm the update is for; native applies it only to the player's own avatar.</param>
/// <param name="PopBoxesAdded">How many pop boxes to add, each within the stand's caps.</param>
/// <param name="PopBoxesRemoved">How many stored pop boxes to remove.</param>
/// <param name="WeeklyPopBoxCount">The weekly pop box count to set; -1 keeps both weekly counts.</param>
/// <param name="HayDayBoxesAdded">How many unopened Hay Day boxes to add, each within the box caps.</param>
/// <param name="HayDayBoxesRemoved">How many Hay Day boxes to remove, the oldest first.</param>
/// <param name="WeeklyHayDayBoxCount">The weekly Hay Day box count to set, applied only with a weekly pop box count.</param>
/// <param name="WeeklyResetSeconds">Seconds until the weekly reset; a negative value keeps the timer.</param>
public sealed record PopPromoUpdateServerCommand(LongId HomeId,
    int PopBoxesAdded,
    int PopBoxesRemoved,
    int WeeklyPopBoxCount,
    int HayDayBoxesAdded,
    int HayDayBoxesRemoved,
    int WeeklyHayDayBoxCount,
    int WeeklyResetSeconds) : CodecServerCommand<PopPromoUpdateServerCommand>, ICommandCodecProvider<PopPromoUpdateServerCommand>
{
    /// <inheritdoc />
    public static CommandCodec<PopPromoUpdateServerCommand> Codec { get; } = Codecs.Command(Codecs.Composite(Codecs.LongId,
        static command => command.HomeId,
        Codecs.VarInt,
        static command => command.PopBoxesAdded,
        Codecs.VarInt,
        static command => command.PopBoxesRemoved,
        Codecs.VarInt,
        static command => command.WeeklyPopBoxCount,
        Codecs.VarInt,
        static command => command.HayDayBoxesAdded,
        Codecs.VarInt,
        static command => command.HayDayBoxesRemoved,
        Codecs.VarInt,
        static command => command.WeeklyHayDayBoxCount,
        Codecs.VarInt,
        static command => command.WeeklyResetSeconds,
        static (homeId,
            popBoxesAdded,
            popBoxesRemoved,
            weeklyPopBoxCount,
            hayDayBoxesAdded,
            hayDayBoxesRemoved,
            weeklyHayDayBoxCount,
            weeklyResetSeconds) => new PopPromoUpdateServerCommand(homeId,
                popBoxesAdded,
                popBoxesRemoved,
                weeklyPopBoxCount,
                hayDayBoxesAdded,
                hayDayBoxesRemoved,
                weeklyHayDayBoxCount,
                weeklyResetSeconds)));
}
