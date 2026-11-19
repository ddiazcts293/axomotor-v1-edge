namespace AxoMotor.Edge.Data;

public class Position
{
    public long PositionId { get; set; }

    public Guid? TripUId { get; set; }

    public decimal Latitude { get; set; }

    public decimal Longitude { get; set; }

    public decimal Speed { get; set; }

    public bool WasCopied { get; set; }

    public DateTimeOffset RegisteredAt { get; set; }

    public Trip? Trip { get; set; }

    public ICollection<DeviceEvent> Events { get; set; } = [];
}
