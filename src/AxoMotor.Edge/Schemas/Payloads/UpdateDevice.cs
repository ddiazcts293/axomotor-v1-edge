namespace AxoMotor.Edge.Schemas.Payloads;

public class UpdateDevice
{
    public required string SerialNumber { get; set; }

    public string? Tag { get; set; }

    public bool? IsEnabled { get; set; }
}
