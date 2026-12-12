using System.Collections.Immutable;

using SupercellProxy.Networking.Protocol.MessageEncoding;
using SupercellProxy.Networking.Protocol.Serialization;

namespace SupercellProxy.Networking.Protocol.Events.Derby.Messages;

/// <summary>Contains the complete native derby task-board response.</summary>
public sealed record DerbyBoardMessage : CodecMessage<DerbyBoardMessage>, ICodecProvider<DerbyBoardMessage>
{
    /// <inheritdoc />
    public static ICodec<DerbyBoardMessage> Codec { get; } = Codecs.Complete(Codecs.Composite(BoardCounters.Codec,
            static message => new BoardCounters(message.TaskLimit,
                message.RemainingTasks,
                message.DailyTasksRefillTime,
                message.NextDerbyStartTime,
                message.CurrentDerbyEndTime,
                message.ExtraTaskOfferValue),
            Codecs.OptionalLongId,
            static message => message.CurrentInstanceId,
            Codecs.Boolean,
            static message => message.IsDerbyRunning,
            Codecs.Boolean,
            static message => message.IsParticipating,
            Codecs.Boolean,
            static message => message.CanParticipate,
            Codecs.OptionalLongId,
            static message => message.PreviousInstanceId,
            Codecs.NullableArray(DerbyTaskEntry.Codec, CollectionCount.VarInt.WithStrictAbsence()),
            static message => message.Tasks,
            Codecs.NullableArray(DerbyBingoTile.Codec, CollectionCount.VarInt.WithStrictAbsence()),
            static message => message.BingoTiles,
            Codecs.VarInt,
            static message => message.BingoBonusPoints,
            Codecs.VarInt,
            static message => message.BingoLine1Points,
            Codecs.VarInt,
            static message => message.BingoLine2Points,
            Codecs.VarInt,
            static message => message.BingoLine3Points,
            Codecs.Boolean,
            static message => message.IsBingoOver,
            Codecs.VarInt,
            static message => message.BingoExtraRewardCount,
            Codecs.Array(DerbyBoardGroupEntry.Codec, CollectionCount.Bounded),
            static message => message.Groups,
            Codecs.Optional(DerbyBoardSupplement.Codec),
            static message => message.Supplement,
            static (boardCounters,
                currentInstanceId,
                isDerbyRunning,
                isParticipating,
                canParticipate,
                previousInstanceId,
                tasks,
                bingoTiles,
                bingoBonusPoints,
                bingoLine1Points,
                bingoLine2Points,
                bingoLine3Points,
                isBingoOver,
                bingoExtraRewardCount,
                groups,
                supplement) => new DerbyBoardMessage
                {
                    TaskLimit = boardCounters.TaskLimit,
                    RemainingTasks = boardCounters.RemainingTasks,
                    DailyTasksRefillTime = boardCounters.DailyTasksRefillTime,
                    NextDerbyStartTime = boardCounters.NextDerbyStartTime,
                    CurrentDerbyEndTime = boardCounters.CurrentDerbyEndTime,
                    ExtraTaskOfferValue = boardCounters.ExtraTaskOfferValue,
                    CurrentInstanceId = currentInstanceId,
                    IsDerbyRunning = isDerbyRunning,
                    IsParticipating = isParticipating,
                    CanParticipate = canParticipate,
                    PreviousInstanceId = previousInstanceId,
                    Tasks = tasks,
                    BingoTiles = bingoTiles,
                    BingoBonusPoints = bingoBonusPoints,
                    BingoLine1Points = bingoLine1Points,
                    BingoLine2Points = bingoLine2Points,
                    BingoLine3Points = bingoLine3Points,
                    IsBingoOver = isBingoOver,
                    BingoExtraRewardCount = bingoExtraRewardCount,
                    Groups = groups,
                    Supplement = supplement,
                }),
        trailingDataMessage: "The derby message has trailing data.");

    /// <summary>Gets or sets the extra points the neighborhood earned from bingo.</summary>
    /// <value>The var-int written right after <see cref="BingoTiles"/>.</value>
    public int BingoBonusPoints { get; init; }

    /// <summary>Gets or sets how many extra bingo rewards the player got.</summary>
    /// <value>The var-int written between <see cref="IsBingoOver"/> and <see cref="Groups"/>.</value>
    public int BingoExtraRewardCount { get; init; }

    /// <summary>Gets or sets the points for completing one bingo line.</summary>
    /// <value>The var-int written after <see cref="BingoBonusPoints"/>.</value>
    public int BingoLine1Points { get; init; }

    /// <summary>Gets or sets the points for completing two bingo lines.</summary>
    /// <value>The var-int written after <see cref="BingoLine1Points"/>.</value>
    public int BingoLine2Points { get; init; }

    /// <summary>Gets or sets the points for completing three bingo lines.</summary>
    /// <value>The var-int written just before <see cref="IsBingoOver"/>.</value>
    public int BingoLine3Points { get; init; }

    /// <summary>Gets or sets the tiles of the bingo derby card.</summary>
    /// <value>The tiles in wire order, or <see langword="null"/> when native wrote the -1 absent count.</value>
    public ImmutableArray<DerbyBingoTile>? BingoTiles { get; init; }

    /// <summary>Gets or sets whether the player joined the neighborhood before the derby started and so can take part.</summary>
    /// <value><see langword="true"/> if native set the Boolean just before <see cref="PreviousInstanceId"/>; otherwise, <see langword="false"/>.</value>
    public bool CanParticipate { get; init; }

    /// <summary>Gets or sets when the current derby ends, in Unix seconds, or 0 when the player is not taking part.</summary>
    /// <value>The var-int written just before <see cref="ExtraTaskOfferValue"/>.</value>
    public int CurrentDerbyEndTime { get; init; }

    /// <summary>Gets or sets the cached current derby race instance.</summary>
    /// <value>The identifier of the derby race the neighborhood is in now, or <see langword="null"/> when the presence flag is clear because no race is running.</value>
    public LongId? CurrentInstanceId { get; init; }

    /// <summary>Gets or sets the Unix time in seconds at which the daily task allowance refills, or minus one when none is scheduled.</summary>
    /// <value>Seconds since the Unix epoch of the next allowance refill, or -1 when no refill is pending; it is the third board counter on the wire.</value>
    public int DailyTasksRefillTime { get; init; }

    /// <summary>Gets or sets the offer value echoed when purchasing an additional task.</summary>
    /// <value>The opaque offer value to send back unchanged in <see cref="BuyExtraDerbyTaskMessage.OfferValue"/>; it is the last of the six leading board counters.</value>
    public int ExtraTaskOfferValue { get; init; }

    /// <summary>Gets or sets the ordered board groups.</summary>
    /// <value>The group entries in wire order, each with its member identifiers; an empty array when the reply lists no groups, and at most 65536 entries.</value>
    public ImmutableArray<DerbyBoardGroupEntry> Groups { get; init; } = [];

    /// <summary>Gets or sets whether the bingo card is finished.</summary>
    /// <value><see langword="true"/> if native set the Boolean between <see cref="BingoLine3Points"/> and <see cref="BingoExtraRewardCount"/>; otherwise, <see langword="false"/>.</value>
    public bool IsBingoOver { get; init; }

    /// <summary>Gets or sets whether a derby is running for the neighborhood.</summary>
    /// <value><see langword="true"/> if native set the first Boolean after <see cref="CurrentInstanceId"/>; otherwise, <see langword="false"/>.</value>
    public bool IsDerbyRunning { get; init; }

    /// <summary>Gets or sets whether the player takes part in the current derby.</summary>
    /// <value><see langword="true"/> if native set the second Boolean after <see cref="CurrentInstanceId"/>; otherwise, <see langword="false"/>.</value>
    public bool IsParticipating { get; init; }

    /// <summary>Gets or sets when the next derby starts, in Unix seconds; the paused-derby screen counts down to it.</summary>
    /// <value>The var-int written right after <see cref="DailyTasksRefillTime"/>.</value>
    public int NextDerbyStartTime { get; init; }

    /// <summary>Gets or sets the cached previous derby race instance.</summary>
    /// <value>The identifier of the race the neighborhood took part in before the current one, or <see langword="null"/> when the presence flag is clear.</value>
    public LongId? PreviousInstanceId { get; init; }

    /// <summary>Gets or sets the remaining task allowance supplied by the server.</summary>
    /// <value>How many more tasks the player may still take before the allowance refills at <see cref="DailyTasksRefillTime"/>.</value>
    public int RemainingTasks { get; init; }

    /// <summary>Gets or sets the bunny-derby progress block that ends the reply.</summary>
    /// <value>The six-value block that closes the reply, or <see langword="null"/> when its presence flag is clear.</value>
    public DerbyBoardSupplement? Supplement { get; init; }

    /// <summary>Gets or sets the native task limit.</summary>
    /// <value>The total number of tasks the player may take in the allowance period, written as the first var-int of the reply.</value>
    public int TaskLimit { get; init; }

    /// <summary>Gets or sets the optional ordered task board.</summary>
    /// <value>The board's task slots in board order, or <see langword="null"/> when native wrote the -1 absent count; any other negative count is rejected as malformed.</value>
    public ImmutableArray<DerbyTaskEntry>? Tasks { get; init; }

    /// <summary>Omits identifiers and player details from diagnostic text.</summary>
    /// <returns>The type name <c>DerbyBoardMessage</c> alone, so instance identifiers, task holders and group members never reach logs.</returns>
    public override string ToString()
    {
        return nameof(DerbyBoardMessage);
    }

    // The leading board counters, read as one group to keep the field list within a composite.
    private readonly record struct BoardCounters(int TaskLimit,
        int RemainingTasks,
        int DailyTasksRefillTime,
        int NextDerbyStartTime,
        int CurrentDerbyEndTime,
        int ExtraTaskOfferValue)
    {
        public static ICodec<BoardCounters> Codec { get; } = Codecs.Composite(Codecs.VarInt,
            static segment => segment.TaskLimit,
            Codecs.VarInt,
            static segment => segment.RemainingTasks,
            Codecs.VarInt,
            static segment => segment.DailyTasksRefillTime,
            Codecs.VarInt,
            static segment => segment.NextDerbyStartTime,
            Codecs.VarInt,
            static segment => segment.CurrentDerbyEndTime,
            Codecs.VarInt,
            static segment => segment.ExtraTaskOfferValue,
            static (taskLimit, remainingTasks, dailyTasksRefillTime, nextDerbyStartTime, currentDerbyEndTime, extraTaskOfferValue) => new BoardCounters(taskLimit,
                remainingTasks,
                dailyTasksRefillTime,
                nextDerbyStartTime,
                currentDerbyEndTime,
                extraTaskOfferValue));
    }
}
