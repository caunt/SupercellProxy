using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.MapGame;

/// <summary>The Valley task rewards a Valley event scales.</summary>
public sealed record MapGameBonusRewardPercentages
{
    /// <summary>Gets or sets the percentage of the coins a Valley task pays.</summary>
    /// <value>The <c>TaskCoins</c> percentage; <see langword="null"/> when the event leaves task coins unchanged.</value>
    [JsonPropertyName("TaskCoins")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? TaskCoins { get; init; }

    /// <summary>Gets or sets the percentage of the piggy bank coins a Valley task adds.</summary>
    /// <value>The <c>TaskPiggyBank</c> percentage; <see langword="null"/> when the event leaves them unchanged.</value>
    [JsonPropertyName("TaskPiggyBank")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? TaskPiggyBank { get; init; }
}
