using AxoMotor.Edge.Configurations;
using AxoMotor.Edge.Data;
using Microsoft.Extensions.Options;

namespace AxoMotor.Edge.Types;

public class AxoMotorState(IOptions<AxoMotorSettings> options)
{
    private Position? _lastPosition;

    public Guid VehicleUId { get; } = options.Value.VehicleId;

    public Guid? TripUId { get; set; }

    public Position? LastPosition
    {
        set => _lastPosition = value;
        get
        {
            if (_lastPosition is not null)
            {
                var interval = DateTimeOffset.UtcNow - _lastPosition.RegisteredAt;
                if (interval.TotalMinutes > 1)
                {
                    _lastPosition = null;
                }
            }

            return _lastPosition;
        }
    }
}
