using System;

namespace AxoMotor.Edge.Types;

public class InvalidMessagePayloadException(string message) : Exception(message)
{
}
