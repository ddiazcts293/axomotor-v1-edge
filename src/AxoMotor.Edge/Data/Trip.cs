using AxoMotor.Edge.Data.Enums;

namespace AxoMotor.Edge.Data;

public class Trip
{
    public Guid TripUId { get; set; }

    public required Guid DriverUId { get; set; }

    public TripStatus Status { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? StartedAt { get; set; }

    public DateTimeOffset? FinishedAt { get; set; }

    public ICollection<VideoRecording> VideoRecordings { get; set; } = [];

    public ICollection<Position> Positions { get; set; } = [];

    public ICollection<DeviceEvent> Events { get; set; } = [];
}
