using AxoMotor.Edge.Data;
using AxoMotor.Edge.Schemas.Payloads;
using Microsoft.EntityFrameworkCore;

namespace AxoMotor.Edge.Services;

public class DeviceService(AxoMotorContext context)
{
    public async Task<Device[]> GetDevicesAsync(
        CancellationToken cancellationToken = default
    ) =>
        await context.Devices.ToArrayAsync(cancellationToken);

    public async Task AddDeviceAsync(
        CreateDevice deviceData,
        CancellationToken cancellationToken = default
    )
    {
        bool exists = await context.Devices.AnyAsync(
            x => x.SerialNumber == deviceData.SerialNumber,
            cancellationToken
        );

        if (exists) throw new Exception("Device already registered");

        var device = new Device()
        {
            SerialNumber = deviceData.SerialNumber,
            Tag = deviceData.Tag,
            Type = deviceData.Type,
            RegisteredAt = deviceData.RegisteredAt,
        };

        await context.Devices.AddAsync(device, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateDeviceAsync(
        UpdateDevice deviceData,
        CancellationToken cancellationToken = default
    )
    {
        var device = await context.Devices
            .FirstOrDefaultAsync(
                x => x.SerialNumber == deviceData.SerialNumber,
                cancellationToken
            );

        if (device is null) return;
        if (deviceData.Tag is not null) device.Tag = deviceData.Tag;
        if (deviceData.IsEnabled.HasValue) device.IsEnabled = deviceData.IsEnabled.Value;

        await context.SaveChangesAsync(cancellationToken);
    }
}
