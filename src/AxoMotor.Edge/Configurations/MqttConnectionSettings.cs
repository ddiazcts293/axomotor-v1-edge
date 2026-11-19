namespace AxoMotor.Edge.Configurations;

public class MqttConnectionSettings
{
    public string? Host { get; set; }

    public int? Port { get; set; }

    public string? User { get; set; }

    public string? Password { get; set; }

    public string? ClientId { get; set; }
}
