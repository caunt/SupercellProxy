using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Telemetry.Analytics;

/// <summary>The JSON of an advertisement, economy or user interface analytics event: flat texts, all optional, that differ by event.</summary>
public sealed record AnalyticEventDocument
{
    /// <summary>Gets or sets the state of the downloaded expansion files.</summary>
    /// <value>The <c>APK_Expansion_State</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("APK_Expansion_State")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ExpansionFileState { get; init; }

    /// <summary>Gets or sets whether the account is linked to Amazon.</summary>
    /// <value>The <c>AmazonConnect</c>, such as <see langword="false"/>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("AmazonConnect")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AmazonConnected { get; init; }

    /// <summary>Gets or sets a count the event reports.</summary>
    /// <value>The <c>Count</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("Count")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Count { get; init; }

    /// <summary>Gets or sets the error code of a failed action.</summary>
    /// <value>The <c>Error_code</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("Error_code")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ErrorCode { get; init; }

    /// <summary>Gets or sets whether the account is linked to Facebook.</summary>
    /// <value>The <c>FacebookConnect</c>, such as <see langword="false"/>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("FacebookConnect")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FacebookConnected { get; init; }

    /// <summary>Gets or sets how many of the player's coins were earned rather than bought.</summary>
    /// <value>The <c>Free_GC_Balance</c>, such as <c>14803</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("Free_GC_Balance")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FreeCoinBalance { get; init; }

    /// <summary>Gets or sets the change of the free coin balance.</summary>
    /// <value>The <c>Free_GC_Change</c>, such as <c>0</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("Free_GC_Change")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FreeCoinChange { get; init; }

    /// <summary>Gets or sets how many of the player's diamonds were earned rather than bought.</summary>
    /// <value>The <c>Free_PC_Balance</c>, such as <c>21</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("Free_PC_Balance")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FreeDiamondBalance { get; init; }

    /// <summary>Gets or sets the change of the free diamond balance.</summary>
    /// <value>The <c>Free_PC_Change</c>, such as <c>0</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("Free_PC_Change")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FreeDiamondChange { get; init; }

    /// <summary>Gets or sets how many coins the player holds.</summary>
    /// <value>The <c>GC_Balance</c>, such as <c>14803</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("GC_Balance")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CoinBalance { get; init; }

    /// <summary>Gets or sets the change of the coin balance.</summary>
    /// <value>The <c>GC_Change</c>, such as <c>0</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("GC_Change")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CoinChange { get; init; }

    /// <summary>Gets or sets whether the account is linked to Game Center.</summary>
    /// <value>The <c>GamecenterConnect</c>, such as <see langword="false"/>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("GamecenterConnect")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? GameCenterConnected { get; init; }

    /// <summary>Gets or sets whether the account is linked to Google Play services.</summary>
    /// <value>The <c>GoogleServicesConnect</c>, such as <see langword="false"/>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("GoogleServicesConnect")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? GoogleServicesConnected { get; init; }

    /// <summary>Gets or sets the diamond change under its older key.</summary>
    /// <value>The <c>PCChange</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("PCChange")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? LegacyDiamondChange { get; init; }

    /// <summary>Gets or sets how many diamonds the player holds.</summary>
    /// <value>The <c>PC_Balance</c>, such as <c>21</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("PC_Balance")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DiamondBalance { get; init; }

    /// <summary>Gets or sets the change of the diamond balance.</summary>
    /// <value>The <c>PC_Change</c>, such as <c>0</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("PC_Change")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DiamondChange { get; init; }

    /// <summary>Gets or sets the revenue of a purchase.</summary>
    /// <value>The <c>Revenue</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("Revenue")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Revenue { get; init; }

    /// <summary>Gets or sets how many sessions the player has played.</summary>
    /// <value>The <c>Session_Count</c>, such as <c>22065</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("Session_Count")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SessionCount { get; init; }

    /// <summary>Gets or sets how full the silo is.</summary>
    /// <value>The <c>SiloResources</c>, such as <c>548</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("SiloResources")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SiloResources { get; init; }

    /// <summary>Gets or sets the country of the store account.</summary>
    /// <value>The <c>Store_country</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("Store_country")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? StoreCountry { get; init; }

    /// <summary>Gets or sets how many minutes the player has played in total.</summary>
    /// <value>The <c>Total_Minutes_Played</c>, such as <c>25372</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("Total_Minutes_Played")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TotalMinutesPlayed { get; init; }

    /// <summary>Gets or sets the id of a purchase transaction.</summary>
    /// <value>The <c>Transaction_id</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("Transaction_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TransactionId { get; init; }

    /// <summary>Gets or sets how full the barn is.</summary>
    /// <value>The <c>WarehouseResources</c>, such as <c>1329</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("WarehouseResources")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? BarnResources { get; init; }

    /// <summary>Gets or sets the change of the experience points.</summary>
    /// <value>The <c>XP_Change</c>, such as <c>0</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("XP_Change")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ExperienceChange { get; init; }

    /// <summary>Gets or sets when the account was created.</summary>
    /// <value>The <c>accountCreatedDate</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("accountCreatedDate")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AccountCreatedDate { get; init; }

    /// <summary>Gets or sets the account id as the analytics service knows it.</summary>
    /// <value>The <c>accountId</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("accountId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AccountId { get; init; }

    /// <summary>Gets or sets what the player did, such as opening a screen.</summary>
    /// <value>The <c>action</c>, such as <c>open</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("action")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Action { get; init; }

    /// <summary>Gets or sets whether the action was advertised.</summary>
    /// <value>The <c>advertised</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("advertised")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Advertised { get; init; }

    /// <summary>Gets or sets the Android id of the device.</summary>
    /// <value>The <c>androidid</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("androidid")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AndroidId { get; init; }

    /// <summary>Gets or sets the game version.</summary>
    /// <value>The <c>appv</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("appv")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AppVersion { get; init; }

    /// <summary>Gets or sets the id of a fishing catch.</summary>
    /// <value>The <c>catchId</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("catchId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CatchId { get; init; }

    /// <summary>Gets or sets whether chat is enabled.</summary>
    /// <value>The <c>chatEnabled</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("chatEnabled")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ChatEnabled { get; init; }

    /// <summary>Gets or sets the device name.</summary>
    /// <value>The <c>device</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("device")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Device { get; init; }

    /// <summary>Gets or sets whether diamond spending asks for confirmation.</summary>
    /// <value>The <c>diamondConfirmationButton</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("diamondConfirmationButton")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DiamondConfirmationButton { get; init; }

    /// <summary>Gets or sets the experience level of the player.</summary>
    /// <value>The <c>expLevel</c>, such as <c>44</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("expLevel")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ExperienceLevel { get; init; }

    /// <summary>Gets or sets the fishing area the event happened in.</summary>
    /// <value>The <c>fishingArea</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("fishingArea")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FishingArea { get; init; }

    /// <summary>Gets or sets the language the game shows its texts in.</summary>
    /// <value>The <c>gamelang</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("gamelang")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? GameLanguage { get; init; }

    /// <summary>Gets or sets the Google account id of the player.</summary>
    /// <value>The <c>googleId</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("googleId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? GoogleId { get; init; }

    /// <summary>Gets or sets the IMEI of the device.</summary>
    /// <value>The <c>imei</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("imei")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Imei { get; init; }

    /// <summary>Gets or sets how long loading took.</summary>
    /// <value>The <c>loadTime</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("loadTime")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? LoadTime { get; init; }

    /// <summary>Gets or sets when the player logged in.</summary>
    /// <value>The <c>loginTime</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("loginTime")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? LoginTime { get; init; }

    /// <summary>Gets or sets the language the phone system is set to.</summary>
    /// <value>The <c>oslang</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("oslang")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DeviceLanguage { get; init; }

    /// <summary>Gets or sets the older unique device id.</summary>
    /// <value>The <c>oudid</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("oudid")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? OldUniqueDeviceId { get; init; }

    /// <summary>Gets or sets whether the player visited another farm.</summary>
    /// <value>The <c>playerVisited</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("playerVisited")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PlayerVisited { get; init; }

    /// <summary>Gets or sets what the event is about, such as a played or started reward video.</summary>
    /// <value>The <c>product</c>, such as <c>Started-Movie_Ticket</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("product")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Product { get; init; }

    /// <summary>Gets or sets more detail about what the event is about.</summary>
    /// <value>The <c>productDetails</c>, such as <c>none</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("productDetails")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ProductDetails { get; init; }

    /// <summary>Gets or sets the game server clock at the time of the event.</summary>
    /// <value>The <c>serverTime</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("serverTime")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ServerTime { get; init; }

    /// <summary>Gets or sets the stage an advertisement reached.</summary>
    /// <value>The <c>status</c>, such as <c>AdBegin</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("status")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Status { get; init; }

    /// <summary>Gets or sets the kind of event, such as a reward video or a user interface event.</summary>
    /// <value>The <c>subtype</c>, such as <c>RewardVideo</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("subtype")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Subtype { get; init; }

    /// <summary>Gets or sets the threshold count the event reports.</summary>
    /// <value>The <c>thresholdCount</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("thresholdCount")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ThresholdCount { get; init; }

    /// <summary>Gets or sets the identifier that tells the phone apart from other phones.</summary>
    /// <value>The <c>udid</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("udid")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? UniqueDeviceId { get; init; }
}
