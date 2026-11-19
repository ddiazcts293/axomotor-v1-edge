using System;
using System.Text.Json.Serialization;
using AxoMotor.Edge.Data;

namespace AxoMotor.Edge.Schemas.Messages;

public class PositionMessage(Position position) : IOutgoingMessage<Position>
{
    [JsonIgnore]
    public Position Model { get; } = position;

    public Guid? TripId => Model.TripUId;

    public decimal Latitude => Model.Latitude;

    public decimal Longitude => Model.Longitude;

    public decimal Speed => Model.Speed;

    public DateTimeOffset RegisteredAt => Model.RegisteredAt;
}
