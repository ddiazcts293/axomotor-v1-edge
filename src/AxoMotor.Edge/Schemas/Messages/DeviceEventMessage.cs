using System.Text.Json;
using AxoMotor.Edge.Data;
using AxoMotor.Edge.Data.Enums;
using AxoMotor.Edge.Helpers;

namespace AxoMotor.Edge.Schemas.Messages;

public class DeviceEventMessage : IDeviceMessage<DeviceEvent>
{
    public EventCode Code { get; set; }

    public JsonElement? AdditionalData { get; set; }

    public DateTimeOffset RegisteredAt { get; set; } = DateTimeOffset.UtcNow;

    public DeviceEvent ToModel() => new()
    {
        Code = Code,
        AdditionalData = AdditionalData.HasValue ?
            AdditionalData.Value.ToJsonString() : null,
        RegisteredAt = RegisteredAt,
    };

    public DeviceEvent ToModel(JsonSerializerOptions options) => new()
    {
        Code = Code,
        AdditionalData = AdditionalData.HasValue ?
            AdditionalData.Value.ToJsonString(options) : null,
        RegisteredAt = DateTimeOffset.UtcNow,
    };
}
