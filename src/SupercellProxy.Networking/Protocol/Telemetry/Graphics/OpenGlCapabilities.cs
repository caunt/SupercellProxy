using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Telemetry.Graphics;

/// <summary>The OpenGL ES features a device reports in its graphics device analytics event.</summary>
public sealed record OpenGlCapabilities
{
    /// <summary>Gets or sets whether OpenGL ES runs through the ANGLE translation layer.</summary>
    /// <value>The <c>angle_renderer</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("angle_renderer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? AngleRenderer { get; init; }

    /// <summary>Gets or sets whether ASTC textures can be decoded at a lower precision.</summary>
    /// <value>The <c>astc_decode_mode</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("astc_decode_mode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? AstcDecodeMode { get; init; }

    /// <summary>Gets or sets whether ASTC textures can be decoded into the shared-exponent format.</summary>
    /// <value>The <c>astc_decode_mode_rgb9e5</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("astc_decode_mode_rgb9e5")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? AstcDecodeModeSharedExponent { get; init; }

    /// <summary>Gets or sets whether blending can be set per draw buffer.</summary>
    /// <value>The <c>draw_buffers_indexed</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("draw_buffers_indexed")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? DrawBuffersIndexed { get; init; }

    /// <summary>Gets or sets whether external images can be sampled from ES 3 shaders.</summary>
    /// <value>The <c>egl_image_external_essl3</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("egl_image_external_essl3")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? EglImageExternalEssl3 { get; init; }

    /// <summary>Gets or sets whether native fence sync objects are available.</summary>
    /// <value>The <c>egl_native_fence_sync</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("egl_native_fence_sync")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? EglNativeFenceSync { get; init; }

    /// <summary>Gets or sets the EGL version string of the driver.</summary>
    /// <value>The <c>egl_version</c>, such as <c>1.5 Android META-EGL</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("egl_version")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? EglVersion { get; init; }

    /// <summary>Gets or sets the highest OpenGL ES major version the device supports.</summary>
    /// <value>The <c>max_gles_major_version</c>; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("max_gles_major_version")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? MaximumMajorVersion { get; init; }

    /// <summary>Gets or sets the highest OpenGL ES minor version the device supports.</summary>
    /// <value>The <c>max_gles_minor_version</c>; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("max_gles_minor_version")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? MaximumMinorVersion { get; init; }

    /// <summary>Gets or sets whether multisampled rendering straight into a texture is available.</summary>
    /// <value>The <c>multisampled_render_to_texture</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("multisampled_render_to_texture")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? MultisampledRenderToTexture { get; init; }

    /// <summary>Gets or sets whether the second multisampled render-to-texture extension is available.</summary>
    /// <value>The <c>multisampled_render_to_texture2</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("multisampled_render_to_texture2")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? MultisampledRenderToTexture2 { get; init; }

    /// <summary>Gets or sets the renderer string of the driver.</summary>
    /// <value>The <c>renderer</c>, such as <c>ANGLE ((Samsung Xclipse 920) on Vulkan 1.3.279)</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("renderer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Renderer { get; init; }

    /// <summary>Gets or sets whether low-dynamic-range ASTC textures are supported.</summary>
    /// <value>The <c>texture_compression_astc_ldr</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("texture_compression_astc_ldr")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? TextureCompressionAstcLdr { get; init; }

    /// <summary>Gets or sets whether low-dynamic-range ASTC textures are supported, under the key schema version 5 used.</summary>
    /// <value>The <c>textureCompressionASTC_LDR</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("textureCompressionASTC_LDR")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? LegacyTextureCompressionAstcLdr { get; init; }
}
