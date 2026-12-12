using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Telemetry.Graphics;

/// <summary>The JSON of the <c>gpu_device_info</c> analytics event: the graphics chip and the features of the graphics backend the game runs on.</summary>
public sealed record GraphicsDeviceDocument
{
    /// <summary>The <see cref="AnalyticEventMessage.Type"/> whose JSON has this layout.</summary>
    public const string EventType = "gpu_device_info";

    /// <summary>Gets or sets the graphics backend the game runs on.</summary>
    /// <value>The <c>backend</c>, such as <c>OpenGLES3</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("backend")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Backend { get; init; }

    /// <summary>Gets or sets the graphics chip family.</summary>
    /// <value>The <c>device_family</c>, such as <c>Xclipse_RDNA2</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("device_family")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DeviceFamily { get; init; }

    /// <summary>Gets or sets the graphics chip model.</summary>
    /// <value>The <c>device_model</c>, such as <c>Xclipse_920</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("device_model")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DeviceModel { get; init; }

    /// <summary>Gets or sets the graphics chip name.</summary>
    /// <value>The <c>device_name</c>, such as <c>Samsung Xclipse 920</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("device_name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DeviceName { get; init; }

    /// <summary>Gets or sets the graphics chip maker.</summary>
    /// <value>The <c>device_vendor</c>, such as <c>Samsung</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("device_vendor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DeviceVendor { get; init; }

    /// <summary>Gets or sets the graphics chip family, under the key schema version 5 used.</summary>
    /// <value>The <c>deviceFamily</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("deviceFamily")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? LegacyDeviceFamily { get; init; }

    /// <summary>Gets or sets the graphics chip model, under the key schema version 5 used.</summary>
    /// <value>The <c>deviceModel</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("deviceModel")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? LegacyDeviceModel { get; init; }

    /// <summary>Gets or sets the graphics chip name, under the key schema version 5 used.</summary>
    /// <value>The <c>deviceName</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("deviceName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? LegacyDeviceName { get; init; }

    /// <summary>Gets or sets the graphics chip maker, under the key schema version 5 used.</summary>
    /// <value>The <c>deviceVendor</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("deviceVendor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? LegacyDeviceVendor { get; init; }

    /// <summary>Gets or sets the OpenGL ES features of the device.</summary>
    /// <value>The <c>opengl</c> object; <see langword="null"/> when the game runs on another backend.</value>
    [JsonPropertyName("opengl")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public OpenGlCapabilities? OpenGl { get; init; }

    /// <summary>Gets or sets the layout version of the document.</summary>
    /// <value>The <c>schema_version</c>, such as 6 or 8; <see langword="null"/> in the older layout.</value>
    [JsonPropertyName("schema_version")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? SchemaVersion { get; init; }

    /// <summary>Gets or sets the layout version of the document, under the key version 5 used.</summary>
    /// <value>The <c>schemaVersion</c>, 5 in captures; <see langword="null"/> in the newer layouts.</value>
    [JsonPropertyName("schemaVersion")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? LegacySchemaVersion { get; init; }

    /// <summary>Gets or sets the Vulkan features of the device.</summary>
    /// <value>The <c>vulkan</c> object; <see langword="null"/> when the game runs on another backend.</value>
    [JsonPropertyName("vulkan")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public VulkanCapabilities? Vulkan { get; init; }
}
