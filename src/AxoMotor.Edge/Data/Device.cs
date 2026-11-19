using AxoMotor.Edge.Data.Enums;

namespace AxoMotor.Edge.Data;

public class Device
{
    public long DeviceId { get; set; }

    public required string SerialNumber { get; set; }

    public required string Tag { get; set; }

    public DeviceType Type { get; set; }

    public int? BatteryLevel { get; set; }

    public bool IsActive { get; set; }

    public bool IsEnabled { get; set; }

    public DateTimeOffset RegisteredAt { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }

    public ICollection<DeviceEvent> Events { get; set; } = [];

    public ICollection<SensorTelemetry> SensorTelemetries { get; set; } = [];

    public ICollection<VideoRecording> VideoRecordings { get; set; } = [];
}
