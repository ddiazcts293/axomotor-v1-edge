using AxoMotor.Edge.Data.Enums;

namespace AxoMotor.Edge.Data;

public class VideoRecording
{
    public long RecordingId { get; set; }

    public long DeviceId { get; set; }

    public Guid? TripUId { get; set; }

    public required string FileUrl { get; set; }

    public VideoQuality Quality { get; set; }

    public TimeSpan TotalDuration { get; set; }

    public DateTimeOffset CapturedAt { get; set; }

    public Device Device { get; set; } = null!;

    public Trip? Trip { get; set; }
}
