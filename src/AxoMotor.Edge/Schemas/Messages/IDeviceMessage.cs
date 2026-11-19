namespace AxoMotor.Edge.Schemas.Messages;

public interface IDeviceMessage<TModel>
{
    TModel ToModel();
}
