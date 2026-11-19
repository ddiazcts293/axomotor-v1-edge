namespace AxoMotor.Edge.Data;

public class SensorTelemetry
{
    public long RecordId { get; set; }

    public long DeviceId { get; set; }

    public decimal AccelX { get; set; }

    public decimal AccelY { get; set; }

    public decimal AccelZ { get; set; }

    public decimal AccelTotal { get; set; }

    public decimal AccelLong { get; set; }

    public decimal AccelLat { get; set; }

    public decimal YawRate { get; set; }

    public decimal Jerk { get; set; }

    public DateTimeOffset RegisteredAt { get; set; } = DateTimeOffset.UtcNow;

    public Device Device { get; set; } = null!;
}
