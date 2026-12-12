using System.Text.Json.Serialization;

namespace SupercellProxy.Networking.Protocol.Telemetry.Graphics;

/// <summary>The Vulkan features a device reports in its graphics device analytics event.</summary>
public sealed record VulkanCapabilities
{
    /// <summary>Gets or sets the Vulkan API version the driver implements, as its packed number.</summary>
    /// <value>The <c>api_version</c>, such as <c>4206871</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("api_version")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ApiVersion { get; init; }

    /// <summary>Gets or sets whether ASTC textures can be decoded at a lower precision.</summary>
    /// <value>The <c>astc_decode_mode</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("astc_decode_mode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? AstcDecodeMode { get; init; }

    /// <summary>Gets or sets whether ASTC textures can be decoded into the shared-exponent format.</summary>
    /// <value>The <c>astc_decode_mode_shared_exponent</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("astc_decode_mode_shared_exponent")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? AstcDecodeModeSharedExponent { get; init; }

    /// <summary>Gets or sets the PCI device id of the graphics chip.</summary>
    /// <value>The <c>device_id</c>, such as <c>29600</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("device_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DeviceId { get; init; }

    /// <summary>Gets or sets how much memory sits on the graphics chip.</summary>
    /// <value>The <c>device_local_memory_byte_count</c> in bytes; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("device_local_memory_byte_count")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? DeviceLocalMemoryBytes { get; init; }

    /// <summary>Gets or sets the driver build description.</summary>
    /// <value>The <c>driver_info</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("driver_info")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DriverDescription { get; init; }

    /// <summary>Gets or sets the name the graphics driver gives itself.</summary>
    /// <value>The <c>driver_name</c>, such as <c>Samsung Proprietary driver</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("driver_name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DriverName { get; init; }

    /// <summary>Gets or sets the driver version, as its packed number.</summary>
    /// <value>The <c>driver_version</c>, such as <c>100663841</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("driver_version")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DriverVersion { get; init; }

    /// <summary>Gets or sets whether Android hardware buffers can be imported as memory.</summary>
    /// <value>The <c>external_memory_android_hardware_buffer</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("external_memory_android_hardware_buffer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ExternalMemoryAndroidHardwareBuffer { get; init; }

    /// <summary>Gets or sets whether semaphores can be shared through file descriptors.</summary>
    /// <value>The <c>external_semaphore_fd</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("external_semaphore_fd")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ExternalSemaphoreFileDescriptor { get; init; }

    /// <summary>Gets or sets whether fragment shaders can store to buffers and use atomics.</summary>
    /// <value>The <c>fragment_stores_and_atomics</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("fragment_stores_and_atomics")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? FragmentStoresAndAtomics { get; init; }

    /// <summary>Gets or sets whether present timing can be queried from the display.</summary>
    /// <value>The <c>google_display_timing</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("google_display_timing")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? GoogleDisplayTiming { get; init; }

    /// <summary>Gets or sets how much on-chip memory the processor can also see.</summary>
    /// <value>The <c>host_visible_device_local_memory_byte_count</c> in bytes; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("host_visible_device_local_memory_byte_count")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? HostVisibleDeviceLocalMemoryBytes { get; init; }

    /// <summary>Gets or sets whether memory can be both on the chip and visible to the processor.</summary>
    /// <value>The <c>host_visible_device_local_memory_supported</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("host_visible_device_local_memory_supported")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? HostVisibleDeviceLocalMemorySupported { get; init; }

    /// <summary>Gets or sets whether image compression can be controlled.</summary>
    /// <value>The <c>image_compression_control</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("image_compression_control")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ImageCompressionControl { get; init; }

    /// <summary>Gets or sets whether swapchain image compression can be controlled.</summary>
    /// <value>The <c>image_compression_control_swapchain</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("image_compression_control_swapchain")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ImageCompressionControlSwapchain { get; init; }

    /// <summary>Gets or sets whether lazily allocated memory, which needs no backing store, is available.</summary>
    /// <value>The <c>memoryless_storage_supported</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("memoryless_storage_supported")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? MemorylessStorageSupported { get; init; }

    /// <summary>Gets or sets whether resources can be handed to a foreign queue family.</summary>
    /// <value>The <c>queue_family_foreign</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("queue_family_foreign")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? QueueFamilyForeign { get; init; }

    /// <summary>Gets or sets whether YCbCr images can be converted while sampling.</summary>
    /// <value>The <c>sampler_ycbcr_conversion</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("sampler_ycbcr_conversion")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? SamplerYcbcrConversion { get; init; }

    /// <summary>Gets or sets whether sync file descriptors can be exported from semaphores.</summary>
    /// <value>The <c>semaphore_sync_fd_exportable</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("semaphore_sync_fd_exportable")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? SemaphoreSyncFileExportable { get; init; }

    /// <summary>Gets or sets whether sync file descriptors can be imported into semaphores.</summary>
    /// <value>The <c>semaphore_sync_fd_importable</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("semaphore_sync_fd_importable")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? SemaphoreSyncFileImportable { get; init; }

    /// <summary>Gets or sets whether shaders can use 16-bit floats.</summary>
    /// <value>The <c>shader_float16</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("shader_float16")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ShaderFloat16 { get; init; }

    /// <summary>Gets or sets whether shaders can use 64-bit floats.</summary>
    /// <value>The <c>shader_float64</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("shader_float64")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ShaderFloat64 { get; init; }

    /// <summary>Gets or sets whether shaders can use 16-bit integers.</summary>
    /// <value>The <c>shader_int16</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("shader_int16")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ShaderInt16 { get; init; }

    /// <summary>Gets or sets whether shaders can use 64-bit integers.</summary>
    /// <value>The <c>shader_int64</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("shader_int64")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ShaderInt64 { get; init; }

    /// <summary>Gets or sets whether shaders can use 8-bit integers.</summary>
    /// <value>The <c>shader_int8</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("shader_int8")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ShaderInt8 { get; init; }

    /// <summary>Gets or sets whether storage buffers can hold 16-bit values.</summary>
    /// <value>The <c>storage_buffer_16_bit_access</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("storage_buffer_16_bit_access")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? StorageBuffer16BitAccess { get; init; }

    /// <summary>Gets or sets whether storage buffers can hold 8-bit values.</summary>
    /// <value>The <c>storage_buffer_8_bit_access</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("storage_buffer_8_bit_access")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? StorageBuffer8BitAccess { get; init; }

    /// <summary>Gets or sets whether shader inputs and outputs can be 16-bit.</summary>
    /// <value>The <c>storage_input_output_16</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("storage_input_output_16")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? StorageInputOutput16 { get; init; }

    /// <summary>Gets or sets whether push constants can hold 16-bit values.</summary>
    /// <value>The <c>storage_push_constant_16</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("storage_push_constant_16")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? StoragePushConstant16 { get; init; }

    /// <summary>Gets or sets whether push constants can hold 8-bit values.</summary>
    /// <value>The <c>storage_push_constant_8</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("storage_push_constant_8")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? StoragePushConstant8 { get; init; }

    /// <summary>Gets or sets whether high-dynamic-range ASTC textures are supported.</summary>
    /// <value>The <c>texture_compression_astc_hdr</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("texture_compression_astc_hdr")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? TextureCompressionAstcHdr { get; init; }

    /// <summary>Gets or sets whether low-dynamic-range ASTC textures are supported.</summary>
    /// <value>The <c>texture_compression_astc_ldr</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("texture_compression_astc_ldr")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? TextureCompressionAstcLdr { get; init; }

    /// <summary>Gets or sets whether uniform and storage buffers can hold 16-bit values.</summary>
    /// <value>The <c>uniform_and_storage_buffer_16_bit_access</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("uniform_and_storage_buffer_16_bit_access")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? UniformAndStorageBuffer16BitAccess { get; init; }

    /// <summary>Gets or sets whether uniform and storage buffers can hold 8-bit values.</summary>
    /// <value>The <c>uniform_and_storage_buffer_8_bit_access</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("uniform_and_storage_buffer_8_bit_access")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? UniformAndStorageBuffer8BitAccess { get; init; }

    /// <summary>Gets or sets the PCI vendor id of the graphics chip.</summary>
    /// <value>The <c>vendor_id</c>, such as <c>5197</c>; <see langword="null"/> when the event leaves it out.</value>
    [JsonPropertyName("vendor_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? VendorId { get; init; }

    /// <summary>Gets or sets whether vertex, tessellation and geometry shaders can store to buffers and use atomics.</summary>
    /// <value>The <c>vertex_pipeline_stores_and_atomics</c> flag; <see langword="null"/> when the device does not report it.</value>
    [JsonPropertyName("vertex_pipeline_stores_and_atomics")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? VertexPipelineStoresAndAtomics { get; init; }
}
