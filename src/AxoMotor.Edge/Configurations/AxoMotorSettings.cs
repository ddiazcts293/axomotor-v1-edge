namespace AxoMotor.Edge.Configurations;

public class AxoMotorSettings
{
    public required MqttConnectionSettings InternalClient { get; set; }

    public required MqttConnectionSettings GlobalClient { get; set; }

    public Guid VehicleId { get; set; }
}
