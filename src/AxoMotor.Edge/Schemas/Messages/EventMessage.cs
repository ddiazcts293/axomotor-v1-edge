using System.Text.Json;
using System.Text.Json.Serialization;
using AxoMotor.Edge.Data;
using AxoMotor.Edge.Data.Enums;

namespace AxoMotor.Edge.Schemas.Messages;

public class EventMessage(
    DeviceEvent deviceEvent,
    JsonElement? additionalData
) : IOutgoingMessage<DeviceEvent>
{
    [JsonIgnore]
    public DeviceEvent Model { get; } = deviceEvent;
    public Guid? TripId => Model.TripUId;

    public EventCode Code => Model.Code;

    public decimal? Latitude => Model.Position?.Latitude;

    public decimal? Longitude => Model.Position?.Longitude;

    public decimal? Speed => Model.Position?.Speed;

    public JsonElement? AdditionalData { get; set; } = additionalData;

    public DateTimeOffset RegisteredAt => Model.RegisteredAt;
}
