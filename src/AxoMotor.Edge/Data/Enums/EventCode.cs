namespace AxoMotor.Edge.Data.Enums;

public enum EventCode
{
    DeviceReset,
    DeviceDisconnected,
    VideoRecordingStopped,
    VideoRecordingStarted,
    CameraFailure,
    BatteryLevelUpdated,
    CriticalBatteryLevel,

    StorageFull,
    StorageFailure,

    ImpactDetected,
    MinorShockDetected,
    HarshAcceleration,
    HarshBraking,
    HarshCornering,

    GpsSignalLost,
    GpsSignalRestored,
    MobileDataLost,
    MobileDataRestored,
    TamperingDetected,
    AdminAccessRegistered,
    DriverAccessRegistered,
}
